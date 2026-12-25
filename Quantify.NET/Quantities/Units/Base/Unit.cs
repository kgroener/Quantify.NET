using Quantify.NET.Exceptions;
using Quantify.NET.Extensions;
using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Parsing;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Quantify.NET.Quantities.Units.Base
{
    /// <summary>
    /// Utility class for working with units of measurement.
    /// </summary>
    public static class Unit
    {
        /// <summary>
        /// Tries to parse a unit of any quantity from the given string representation.
        /// </summary>
        /// <param name="s">The string representation of the unit.</param>
        /// <param name="provider">An optional format provider.</param>
        /// <param name="unit">The parsed unit, if successful.</param>
        /// <returns>True if the unit was successfully parsed; otherwise, false.</returns>
        /// <remarks>The first unit, based on complexity and parse priority, that was successfully parsed will be returned when multiple units match the input.</remarks>
        public static bool TryParse(string s, IFormatProvider? provider, [NotNullWhen(true)] out IUnit? unit)
        {
            return TryParse(s, provider, ParsingOptions.Default, out unit);
        }

        /// <summary>
        /// Tries to parse a unit of any quantity from the given string representation.
        /// </summary>
        /// <param name="s">The string representation of the unit.</param>
        /// <param name="provider">An optional format provider.</param>
        /// <param name="throwWhenAmbiguous">Whether to throw an exception when the unit is ambiguous.</param>
        /// <param name="unit">The parsed unit, if successful.</param>
        /// <returns>True if the unit was successfully parsed; otherwise, false.</returns>
        /// <remarks>When <paramref name="throwWhenAmbiguous"/> is <see langword="false"/>, the method will return the first unit, based on complexity and parse priority, that was successfully parsed.</remarks>
        /// <exception cref="AmbiguousUnitException">The unit is ambiguous.</exception>
        [Obsolete("Use the overload with ParsingOptions instead, e.g. ParsingOptions.Strict to throw when the unit is ambiguous.")]
        public static bool TryParse(string s, IFormatProvider? provider, bool throwWhenAmbiguous, [NotNullWhen(true)] out IUnit? unit)
        {
            return TryParse(s, provider, throwWhenAmbiguous ? ParsingOptions.Strict : ParsingOptions.FirstMatch, out unit);
        }

        /// <summary>
        /// Tries to parse a unit of any quantity from the given string representation.
        /// </summary>
        /// <param name="s">The string representation of the unit.</param>
        /// <param name="provider">An optional format provider.</param>
        /// <param name="options">
        /// The parsing options, <see cref="ParsingOptions.Default"/> when <see langword="null"/>. When several quantities have a unit matching
        /// the input, the <see cref="ParsingOptions.AmbiguousUnitResolver"/> selects the unit.
        /// </param>
        /// <param name="unit">The parsed unit, if successful.</param>
        /// <returns>True if the unit was successfully parsed and, when ambiguous, resolved; otherwise, false.</returns>
        /// <exception cref="AmbiguousUnitException">The unit is ambiguous and the resolver does not accept that, e.g. <see cref="AmbiguousUnitResolver.Strict"/>.</exception>
        public static bool TryParse(string s, IFormatProvider? provider, ParsingOptions? options, [NotNullWhen(true)] out IUnit? unit)
        {
            if (TryParseAny(s, provider, options, out unit, out var unresolved))
            {
                return true;
            }

            if (unresolved is not null)
            {
                throw AmbiguousUnitResolver.CreateException(s.Trim(), unresolved);
            }

            return false;
        }

        /// <summary>
        /// Parses a unit of any quantity from the given string representation.
        /// </summary>
        /// <param name="s">The string representation of the unit.</param>
        /// <param name="provider">An optional format provider.</param>
        /// <param name="options">
        /// The parsing options, <see cref="ParsingOptions.Default"/> when <see langword="null"/>. When several quantities have a unit matching
        /// the input, the <see cref="ParsingOptions.AmbiguousUnitResolver"/> selects the unit.
        /// </param>
        /// <returns>The parsed unit.</returns>
        /// <exception cref="AmbiguousUnitException">The unit is ambiguous and the resolver does not resolve it.</exception>
        /// <exception cref="ArgumentException">The input is not a unit of any known quantity.</exception>
        public static IUnit Parse(string s, IFormatProvider? provider = null, ParsingOptions? options = null)
        {
            ArgumentNullException.ThrowIfNull(s);
            if (TryParseAny(s, provider, options, out var unit, out var unresolved))
            {
                return unit;
            }

            if (unresolved is not null)
            {
                throw AmbiguousUnitResolver.CreateException(s.Trim(), unresolved);
            }

            throw new ArgumentException($"Unit {s} is not recognized as a valid unit of any quantity", nameof(s));
        }

        /// <summary>
        /// Tries to parse a unit of any quantity. When the resolver leaves an ambiguity unresolved, <paramref name="unresolved"/> holds the candidates.
        /// </summary>
        private static bool TryParseAny(string s, IFormatProvider? provider, ParsingOptions? options, [NotNullWhen(true)] out IUnit? unit, out IReadOnlyList<IUnit>? unresolved)
        {
            unresolved = null;
            unit = null;
            if (string.IsNullOrWhiteSpace(s))
            {
                return false;
            }

            options ??= ParsingOptions.Default;
            var resolver = options.AmbiguousUnitResolver;
            var unitText = s.Trim();

            AmbiguousUnitResolver.Preference? preference = null;
            List<IUnit> evaluated = new();
            List<IUnit>? unresolvedCandidates = null;

            // Shares the failed sub-parses (e.g. of a length unit) between the quantities that are tried
            using var scope = UnitParseScope.Enter();
            foreach (var quantity in QuantityList.GetQuantities().OrderBy(q => q.GetDimensions()).ThenByDescending(q => q.ParsePriority))
            {
                try
                {
                    if (quantity.TryParseUnit(s, provider, options, out var match))
                    {
                        if (unresolvedCandidates is not null)
                        {
                            unresolvedCandidates.Add(match);
                            continue;
                        }

                        evaluated.Add(match);
                        IUnit? previous = preference?.Unit;
                        preference = resolver.GetPreferredUnit(unitText, previous, match);

                        if (preference is { Continue: false })
                        {
                            if (preference.Value.Unit is null)
                            {
                                unresolvedCandidates = evaluated;
                                continue;
                            }

                            unit = preference.Value.Unit;
                            return unit is not null;
                        }
                    }
                }
                catch (AmbiguousUnitException ex) when (ex.UnitText == unitText)
                {
                    unresolvedCandidates ??= evaluated;
                    unresolvedCandidates.AddRange(ex.Candidates);
                }
            }

            if (unresolvedCandidates is not null)
            {
                unresolved = unresolvedCandidates;
                return false;
            }

            unit = preference?.Unit;
            return unit is not null;
        }
    }


    /// <summary>
    ///    Represents a unit of measurement.
    /// </summary>
    /// <typeparam name="TUnit"></typeparam>
    public abstract record Unit<TUnit> : IUnit<TUnit>, ICompositeUnit<None, TUnit>, IDeltaUnit<TUnit, TUnit>
        where TUnit : Unit<TUnit>,
        IUnitMetadata<TUnit>,
        ICompositeUnit<None, TUnit>
    {
        // Static state is per TUnit. Registries are the source of truth; caches can be rebuilt from them.
        //
        // Registries:
        //   DeclaredAndPrefixedUnits - declared units plus every metric-prefixed variant, built once.
        //   CustomUnits              - units added at runtime by CreateCustomUnit (guarded by CustomUnitsLock).
        //   Compositions             - the ways TUnit can be composed from other units (used by parsing and enumeration).
        //   ExplicitConversions      - user-registered or non-linear conversions, keyed by (from, to) abbreviation.
        //
        // Caches (none are cleared except where noted):
        //   UnitsByAbbreviation      - interning table: one canonical instance per abbreviation, so aliases, prefixed,
        //                              composite and custom units are created once and can be compared by reference.
        //   CompositesByComponents   - fast path in front of UnitsByAbbreviation for CreateFrom(...), keyed by the component
        //                              instances so no abbreviation string has to be built on repeated arithmetic.

        //   _registeredUnits         - snapshot of DeclaredAndPrefixedUnits + CustomUnits behind Units/RegisteredUnits;
        //                              reset when a custom unit is added.
        //   LinearConversions        - precomputed (from, to) double-double factor/offset used by Convert(double, TUnit);
        //                              replaced by a new dictionary whenever an explicit conversion is registered.
        //   _lastConversion          - per-instance single-entry front of LinearConversions.
        //   ArithmeticHelper's simplification cache (outside this type) is cleared when units or conversions are added.

        private static readonly Lazy<TUnit[]> DeclaredAndPrefixedUnits;

        private static readonly HashSet<TUnit> CustomUnits = [];

        // ReSharper disable once StaticMemberInGenericType
        private static readonly Lock CustomUnitsLock = new();

        // ReSharper disable once StaticMemberInGenericType
        private static readonly ConcurrentDictionary<(string From, string To), Func<Rational128, Rational128>> ExplicitConversions;

        // ReSharper disable once StaticMemberInGenericType
        private static readonly ConcurrentDictionary<ReferenceKey, TUnit> CompositesByComponents = new();

        private static RegisteredUnitsSnapshot? _registeredUnits;

        // The dictionary instance doubles as the generation token that invalidates _lastConversion when it is replaced
        // ReSharper disable once StaticMemberInGenericType
        private static ConcurrentDictionary<ReferenceKey, LinearConversion> LinearConversions = new();

        // Most recently used conversion from this unit; validated by reference so record copies never reuse it
        private LinearConversion? _lastConversion;

        // How the name is built; set on creation for prefixed and composite units, otherwise derived lazily
        private UnitNameParts? _nameParts;

        // The unit this unit is an unnamed alias of
        private TUnit? _nameSource;

        /// <summary>
        ///     The registered units, as an immutable copy returned by <see cref="RegisteredUnits"/>.
        /// </summary>
        internal sealed class RegisteredUnitsSnapshot
        {
            public RegisteredUnitsSnapshot(TUnit[] units)
            {
                Units = units;
                ReadOnlyUnits = Array.AsReadOnly(units);
            }

            public TUnit[] Units { get; }
            public IReadOnlyList<TUnit> ReadOnlyUnits { get; }
        }

        /// <summary>
        ///     A key of up to four objects compared by reference identity rather than by (record) value equality.
        /// </summary>
        private readonly struct ReferenceKey : IEquatable<ReferenceKey>
        {
            private readonly object _u1;
            private readonly object _u2;
            private readonly object? _u3;
            private readonly object? _u4;

            private readonly int _dimensions;

            public ReferenceKey(object u1, object u2)
            {
                _u1 = u1;
                _u2 = u2;
                _u3 = null;
                _u4 = null;
                _dimensions = 2;
            }

            public ReferenceKey(object u1, object u2, object u3)
            {
                _u1 = u1;
                _u2 = u2;
                _u3 = u3;
                _u4 = null;
                _dimensions = 3;
            }

            public ReferenceKey(object u1, object u2, object u3, object u4)
            {
                _u1 = u1;
                _u2 = u2;
                _u3 = u3;
                _u4 = u4;
                _dimensions = 4;
            }

            public bool Equals(ReferenceKey other)
            {
                if (other._dimensions != _dimensions)
                {
                    return false;
                }

                return _dimensions switch
                {
                    2 => ReferenceEquals(_u1, other._u1) && ReferenceEquals(_u2, other._u2),
                    3 => ReferenceEquals(_u1, other._u1) && ReferenceEquals(_u2, other._u2) && ReferenceEquals(_u3, other._u3),
                    4 => ReferenceEquals(_u1, other._u1) && ReferenceEquals(_u2, other._u2) && ReferenceEquals(_u3, other._u3) && ReferenceEquals(_u4, other._u4),
                    _ => false
                };
            }

            public override bool Equals(object? obj) => obj is ReferenceKey other && Equals(other);

            public override int GetHashCode() => HashCode.Combine(RuntimeHelpers.GetHashCode(_u1), RuntimeHelpers.GetHashCode(_u2), RuntimeHelpers.GetHashCode(_u3), RuntimeHelpers.GetHashCode(_u4));
        }

        /// <summary>
        ///     A cached linear conversion (value * factor + offset), with factor and offset stored as unevaluated double-double pairs.
        ///     This keeps the result within rounding of the exact rational conversion, without rational arithmetic at runtime.
        /// </summary>
        private sealed class LinearConversion
        {
            private readonly double _factorHigh;
            private readonly double _factorLow;
            private readonly double _offsetHigh;
            private readonly double _offsetLow;
            private readonly bool _isSimpleScale;

            public LinearConversion(object from, object to, object generation)
            {
                From = from;
                To = to;
                Generation = generation;
                IsLinear = false;
            }

            public LinearConversion(object from, object to, object generation, double factorHigh, double factorLow, double offsetHigh, double offsetLow)
            {
                From = from;
                To = to;
                Generation = generation;
                IsLinear = true;
                _factorHigh = factorHigh;
                _factorLow = factorLow;
                _offsetHigh = offsetHigh;
                _offsetLow = offsetLow;
                _isSimpleScale = factorLow == 0d && offsetHigh == 0d && offsetLow == 0d;
            }

            public object From { get; }
            public object To { get; }

            // The LinearConversions dictionary this entry was created for
            public object Generation { get; }
            public bool IsLinear { get; }

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public double Apply(double value)
            {
                // A single multiplication by an exactly representable factor is correctly rounded
                if (_isSimpleScale)
                {
                    return value * _factorHigh;
                }

                var product = value * _factorHigh;
                if (!double.IsFinite(product))
                {
                    return product + _offsetHigh;
                }

                // Error-free product plus the contribution of the low part of the factor
                var productError = Math.FusedMultiplyAdd(value, _factorHigh, -product) + (value * _factorLow);
                if (_offsetHigh == 0d && _offsetLow == 0d)
                {
                    return product + productError;
                }

                // Error-free sum of the product and the high part of the offset
                var sum = product + _offsetHigh;
                var virtualOffset = sum - product;
                var sumError = (product - (sum - virtualOffset)) + (_offsetHigh - virtualOffset);

                return sum + (sumError + productError + _offsetLow);
            }
        }

        static Unit()
        {
            ExplicitConversions = new ConcurrentDictionary<(string, string), Func<Rational128, Rational128>>();

            DeclaredAndPrefixedUnits = new Lazy<TUnit[]>(GenerateUnits);
        }

        /// <summary>
        /// Creates a new unit.
        /// </summary>
        /// <param name="abbreviation"></param>
        /// <param name="name"></param>
        /// <param name="factorToBase"></param>
        /// <param name="isPrefixAllowed"></param>
        /// <param name="source"></param>
        /// <param name="prefixPower"></param>
        protected Unit(string abbreviation, string name, Rational128 factorToBase, bool isPrefixAllowed, TUnit? source = default, int prefixPower = 0) : this(abbreviation, name, factorToBase, Rational128.Zero, isPrefixAllowed, source, prefixPower)
        { }

        /// <summary>
        /// Creates a new unit.
        /// </summary>
        /// <param name="abbreviation"></param>
        /// <param name="name"></param>
        /// <param name="factorToBase"></param>
        /// <param name="offsetToBase"></param>
        /// <param name="isPrefixAllowed"></param>
        /// <param name="source"></param>
        /// <param name="prefixPower"></param>
        protected Unit(string abbreviation, string name, Rational128 factorToBase, Rational128 offsetToBase, bool isPrefixAllowed, TUnit? source = default, int prefixPower = 0)
        {
            Abbreviation = abbreviation;
            Name = name;
            IsMetricPrefixAllowed = isPrefixAllowed;
            PrefixPower = prefixPower;
            PrefixSource = source ?? (TUnit)this;
            FactorToBase = factorToBase;
            OffsetToBase = offsetToBase;
        }

        /// <summary>
        /// Creates a new unit.
        /// </summary>
        /// <param name="abbreviation"></param>
        /// <param name="name"></param>
        /// <param name="conversionToSI"></param>
        /// <param name="conversionFromSI"></param>
        protected Unit(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI)
        {
            Abbreviation = abbreviation;
            Name = name;
            IsMetricPrefixAllowed = false;
            PrefixSource = (TUnit)this;

            AddConversion((abbreviation, TUnit.SIBaseUnit.Abbreviation), conversionToSI);
            AddConversion((TUnit.SIBaseUnit.Abbreviation, abbreviation), conversionFromSI);
            TryAddConversion((abbreviation, TUnit.BaseUnit.Abbreviation), conversionToSI);
            TryAddConversion((TUnit.BaseUnit.Abbreviation, abbreviation), conversionFromSI);
        }

        /// <summary>
        /// Gets a view of all currently registered units.
        /// </summary>
        [Obsolete("Use the immutable RegisteredUnits property instead.")]
        public static TUnit[] Units => [.. RegisteredUnits];

        /// <summary>
        /// Gets an immutable view of all currently registered units.
        /// </summary>
        public static IReadOnlyList<TUnit> RegisteredUnits => GetRegisteredUnits().ReadOnlyUnits;

        /// <summary>
        /// Enumerates all currently registered units.
        /// </summary>
        public static IEnumerable<TUnit> EnumerateUnits()
        {
            TUnit[] baseUnits;
            lock (CustomUnitsLock)
            {
                baseUnits = [.. TUnit.GetDeclaredUnits().Concat(CustomUnits).DistinctBy(u => u.Name)];
            }

            foreach (var unit in baseUnits)
            {
                yield return unit;
            }

            foreach (var unit in baseUnits.Where(u => u.IsMetricPrefixAllowed))
            {
                foreach (var prefix in MetricUnitPrefix.Prefixes.OrderBy(p => Math.Abs(p.Power)))
                {
                    if (unit.TryGetPrefixedUnit(prefix, out TUnit? prefixedUnit))
                    {
                        yield return prefixedUnit;
                    }
                }
            }

            foreach (var composite in TUnit.GetCompositions().OrderBy(c => c.Components.Length))
            {
                foreach (var args in GetArguments(composite.Components))
                {
                    yield return composite.Create(args);
                }
            }
        }

        private static IEnumerable<IUnit[]> GetArguments(UnitCompositionComponent[] components)
        {
            var enumerators = new IEnumerator<IUnit>?[components.Length];
            var cachedUnits = new List<IUnit>[components.Length];
            var exhausted = new bool[components.Length];
            var arguments = new IUnit[components.Length];

            try
            {
                for (var i = 0; i < components.Length; i++)
                {
                    var enumerator = components[i].EnumerateUnits().GetEnumerator();
                    enumerators[i] = enumerator;
                    if (!enumerator.MoveNext())
                    {
                        yield break;
                    }

                    cachedUnits[i] = [enumerator.Current];
                }

                // The last component is the outermost loop so the first component varies fastest, e.g. b·s⁻¹, B·s⁻¹, kb·s⁻¹, ... before b·m⁻¹.
                foreach (var permutation in Expand(components.Length - 1))
                {
                    yield return permutation;
                }
            }
            finally
            {
                foreach (var enumerator in enumerators)
                {
                    enumerator?.Dispose();
                }
            }

            IEnumerable<IUnit[]> Expand(int dimension)
            {
                if (dimension < 0)
                {
                    yield return (IUnit[])arguments.Clone();
                    yield break;
                }

                var cache = cachedUnits[dimension];
                var enumerator = enumerators[dimension]!;
                for (var i = 0; ; i++)
                {
                    if (i == cache.Count)
                    {
                        if (exhausted[dimension])
                        {
                            yield break;
                        }

                        if (!enumerator.MoveNext())
                        {
                            exhausted[dimension] = true;
                            yield break;
                        }

                        cache.Add(enumerator.Current);
                    }

                    arguments[dimension] = cache[i];
                    foreach (var permutation in Expand(dimension - 1))
                    {
                        yield return permutation;
                    }
                }
            }
        }

        internal static RegisteredUnitsSnapshot GetRegisteredUnits()
        {
            var snapshot = Volatile.Read(ref _registeredUnits);
            if (snapshot is not null)
            {
                return snapshot;
            }

            lock (CustomUnitsLock)
            {
                if (_registeredUnits is not null)
                {
                    return _registeredUnits;
                }

                var units = new TUnit[DeclaredAndPrefixedUnits.Value.Length + CustomUnits.Count];
                DeclaredAndPrefixedUnits.Value.CopyTo(units, 0);
                CustomUnits.CopyTo(units, DeclaredAndPrefixedUnits.Value.Length);
                snapshot = new RegisteredUnitsSnapshot(units);
                Volatile.Write(ref _registeredUnits, snapshot);
                return snapshot;
            }
        }

        private static void AddConversion((string, string) key, Func<Rational128, Rational128> conversion)
        {
            if (!TryAddConversion(key, conversion))
            {
                throw new ArgumentException($"A conversion from {key.Item1} to {key.Item2} is already registered.");
            }
        }

        private static bool TryAddConversion((string, string) key, Func<Rational128, Rational128> conversion)
        {
            if (!ExplicitConversions.TryAdd(key, conversion))
            {
                return false;
            }

            // In-flight lookups may still populate the old dictionary, but cannot populate the new generation.
            Interlocked.Exchange(ref LinearConversions, new ConcurrentDictionary<ReferenceKey, LinearConversion>());
            return true;
        }

        internal bool IsMetricPrefixAllowed { get; }
        internal Rational128 FactorToBase { get; }
        internal Rational128 OffsetToBase { get; }
        internal int PrefixPower { get; }
        internal TUnit PrefixSource { get; }

        Rational128 IUnit.FactorToBase => FactorToBase;

        Rational128 IUnit.OffsetToBase => OffsetToBase;

        bool IUnit.IsMetric => PrefixSource.IsMetricPrefixAllowed;

        /// <inheritdoc />
        public IUnitMetadata Metadata => UnitMetadata<TUnit>.Instance;

        /// <inheritdoc />
        public IReadOnlyList<IUnit> Components
        {
            get
            {
                if (TryGetOwnComponents(out IUnit[]? components))
                {
                    return Array.AsReadOnly(components);
                }

                return Array.AsReadOnly<IUnit>([(TUnit)this]);
            }
        }

        /// <inheritdoc />
        public bool IsComposite => TryGetOwnComponents(out _);

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out IReadOnlyList<IUnit>? components)
        {
            if (TryGetOwnComponents(out IUnit[]? componentArray))
            {
                components = Array.AsReadOnly(componentArray);
                return true;
            }

            components = null;
            return false;
        }

        /// <inheritdoc />
        public virtual bool Equals(Unit<TUnit>? other)
        {
            if (ReferenceEquals(this, other))
            {
                return true;
            }

            return other is not null
                && EqualityContract == other.EqualityContract
                && Abbreviation == other.Abbreviation
                && Name == other.Name
                && IsMetricPrefixAllowed == other.IsMetricPrefixAllowed
                && FactorToBase.Equals(other.FactorToBase)
                && OffsetToBase.Equals(other.OffsetToBase)
                && PrefixPower == other.PrefixPower
                && (ReferenceEquals(PrefixSource, this)
                    ? ReferenceEquals(other.PrefixSource, other)
                    : !ReferenceEquals(other.PrefixSource, other) && PrefixSource.Equals(other.PrefixSource));
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return HashCode.Combine(EqualityContract, Abbreviation, Name, IsMetricPrefixAllowed, FactorToBase, OffsetToBase, PrefixPower);
        }

        /// <inheritdoc />
        static ICompositeUnit<None, TUnit> ICompositeUnit<None, TUnit>.CreateFrom(None unit1, TUnit unit2)
        {
            return unit2;
        }

        bool ICompositeUnit<None, TUnit>.TryGetComponents([NotNullWhen(true)] out None? unit1, [NotNullWhen(true)] out TUnit? unit2)
        {
            unit1 = None.Unit;
            unit2 = (TUnit)this;
            return true;
        }

        /// <inheritdoc />
        static TUnit IDeltaUnit<TUnit, TUnit>.CreateFrom(TUnit unit)
        {
            return unit;
        }

        /// <summary>
        ///     Formats the unit.
        /// </summary>
        /// <param name="format">
        ///     Combinable format flags: <c>u</c> abbreviation with a middle dot separator (default, e.g. kg·m²), <c>n</c> full name, <c>a</c> plain ASCII (e.g. m.s^-2),
        ///     <c>f</c> fraction notation (e.g. m/s²), <c>*</c> asterisk separator.
        /// </param>
        /// <param name="formatProvider">
        ///     Determines the language of the full name (<c>n</c>), see <see cref="UnitFormatInfo"/>.
        ///     Abbreviations are culture-independent.
        /// </param>
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            if (string.IsNullOrEmpty(format))
            {
                return Abbreviation;
            }

            return UnitFormatter.IsNameFormat(format)
                ? UnitFormatter.FormatName(this, formatProvider)
                : UnitFormatter.FormatAbbreviation(this, format);
        }

        /// <summary>
        ///     Parses a string into a unit.
        /// </summary>
        /// <param name="s"></param>
        /// <param name="provider"></param>
        /// <returns></returns>
        public static TUnit Parse(string s, IFormatProvider? provider = null)
        {
            return ParseInternal(s, provider, ParsingOptions.Default);
        }

        /// <inheritdoc />
        public static TUnit Parse(ReadOnlySpan<char> s, IFormatProvider? provider = null)
        {
            return ParseInternal(s, provider, ParsingOptions.Default);
        }

        /// <inheritdoc />
        public static TUnit Parse(string s, IFormatProvider? provider, ParsingOptions? options = null)
        {
            return ParseInternal(s, provider, options ?? ParsingOptions.Default);
        }

        /// <inheritdoc />
        public static TUnit Parse(ReadOnlySpan<char> s, IFormatProvider? provider, ParsingOptions? options)
        {
            return ParseInternal(s, provider, options ?? ParsingOptions.Default);
        }

        /// <summary>
        ///     Tries to parse a string into a unit.
        /// </summary>
        /// <param name="s"></param>
        /// <param name="provider"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out TUnit result)
        {
            return TryParseInternal(s, provider, ParsingOptions.Default, out result);
        }

        /// <inheritdoc />
        public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, [MaybeNullWhen(false)] out TUnit result)
        {
            return UnitParser<TUnit>.TryParseUnit(s, provider, ParsingOptions.Default, out result);
        }

        /// <summary>
        /// Tries to parse a character span using the current culture.
        /// </summary>
        public static bool TryParse(ReadOnlySpan<char> s, [MaybeNullWhen(false)] out TUnit result)
        {
            return UnitParser<TUnit>.TryParseUnit(s, null, ParsingOptions.Default, out result);
        }

        /// <inheritdoc />
        public static bool TryParse(string? s, IFormatProvider? provider, ParsingOptions? options, [MaybeNullWhen(false)] out TUnit result)
        {
            return TryParseInternal(s, provider, options ?? ParsingOptions.Default, out result);
        }

        /// <inheritdoc />
        public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, ParsingOptions? options, [MaybeNullWhen(false)] out TUnit result)
        {
            return UnitParser<TUnit>.TryParseUnit(s, provider, options ?? ParsingOptions.Default, out result);
        }

        /// <summary>
        ///     The abbreviation or symbol of the unit.
        /// </summary>
        public string Abbreviation { get; }

        /// <summary>
        ///     The name of the unit.
        /// </summary>
        public string Name { get; }

        /// <inheritdoc />
        public UnitNameParts NameParts => _nameParts ??= CreateNameParts();

        void IUnit.InitializeNameParts(UnitNameParts nameParts)
        {
            _nameParts = nameParts;
        }

        private UnitNameParts CreateNameParts()
        {
            if (_nameSource is not null)
            {
                return _nameSource.NameParts;
            }

            if (!ReferenceEquals(PrefixSource, this) && PrefixPower != 0)
            {
                foreach (var prefix in MetricUnitPrefix.Prefixes)
                {
                    if (prefix.Power == PrefixPower && Name == string.Concat(prefix.NamePrefix, PrefixSource.Name))
                    {
                        return new PrefixedUnitName(prefix.NamePrefix, PrefixSource);
                    }
                }
            }

            return new SimpleUnitName(TUnit.GetDeclaredUnitKey((TUnit)this), Name);
        }

        /// <summary>
        ///     Returns an alias of this unit.
        /// </summary>
        /// <param name="abbreviation"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public TUnit GetAlias(string abbreviation, string? name = null)
        {
            if (IUnitMetadata<TUnit>.UnitsByAbbreviation.TryGetValue(abbreviation, out var existing))
            {
                return existing;
            }

            return CreateAlias(abbreviation, name);
        }

        private TUnit CreateAlias(string abbreviation, string? name)
        {
            return IUnitMetadata<TUnit>.UnitsByAbbreviation.GetOrAdd(
                abbreviation,
                abr =>
                {
                    TUnit alias;
                    if (ExplicitConversions.TryGetValue((TUnit.BaseUnit.Abbreviation, Abbreviation), out Func<Rational128, Rational128>? conversionFromSI) &&
                        ExplicitConversions.TryGetValue((Abbreviation, TUnit.BaseUnit.Abbreviation), out Func<Rational128, Rational128>? conversionToSI))
                    {
                        alias = Create(abr, name ?? Name, conversionToSI, conversionFromSI);
                    }
                    else
                    {
                        alias = Create(abr, name ?? Name, FactorToBase, OffsetToBase, IsMetricPrefixAllowed);
                    }

                    if (name is null)
                    {
                        // An alias without its own name shares the name (and its localization) of this unit
                        alias._nameSource = (TUnit)this;
                    }

                    return alias;
                });
        }

        /// <summary>
        ///     Returns a prefixed unit of this unit.
        /// </summary>
        /// <param name="prefix"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public TUnit GetPrefixedUnit(MetricUnitPrefix prefix)
        {
            if (prefix == MetricUnitPrefix.None)
            {
                return (TUnit)this;
            }

            if (!IsMetricPrefixAllowed)
            {
                throw new InvalidOperationException($"Unit {Name} ({Abbreviation}) does not allow metric prefixes");
            }

            var abbreviation = $"{prefix.SymbolPrefix}{Abbreviation}";
            if (!IUnitMetadata<TUnit>.UnitsByAbbreviation.ContainsKey(abbreviation))
            {
                var existingUnit = TUnit.GetDeclaredUnits().SingleOrDefault(u => u.Abbreviation == abbreviation);

                if (existingUnit != null)
                {
                    IUnitMetadata<TUnit>.UnitsByAbbreviation.TryAdd(abbreviation, existingUnit);
                }
            }

            if (FactorToBase == 0)
            {
                throw new InvalidOperationException($"Unit {Name} ({Abbreviation}) does not have a defined factor to base unit");
            }

            return IUnitMetadata<TUnit>.UnitsByAbbreviation.GetOrAdd(abbreviation, abr =>
            {
                var prefixedUnit = Create(abr, $"{prefix.NamePrefix}{Name}", FactorToBase * Rational128.Pow(10, prefix.Power), OffsetToBase, (TUnit)this, prefix.Power);
                // A unit can describe its own name structure, e.g. a volume at conditions (normal + milliliter)
                prefixedUnit._nameParts ??= new PrefixedUnitName(prefix.NamePrefix, this);
                return prefixedUnit;
            });
        }

        /// <summary>
        ///     Tries to get a prefixed unit of this unit.
        /// </summary>
        /// <param name="prefix"></param>
        /// <param name="prefixedUnit"></param>
        /// <returns></returns>
        public bool TryGetPrefixedUnit(MetricUnitPrefix prefix, [NotNullWhen(true)] out TUnit? prefixedUnit)
        {
            if (!IsMetricPrefixAllowed)
            {
                prefixedUnit = null;
                return false;
            }

            prefixedUnit = GetPrefixedUnit(prefix);
            return true;
        }

        /// <inheritdoc />
        public TDelta AsDelta<TDelta>() where TDelta : IDeltaUnit<TDelta, TUnit>, IUnit<TDelta>, IUnitMetadata<TDelta>
        {
            return TDelta.CreateFrom((TUnit)this);
        }

        /// <summary>
        ///     Returns true if this unit is equal to the base unit for the quantity.
        /// </summary>
        /// <returns></returns>
        public bool IsBaseUnit()
        {
            return FactorToBase == 1;
        }

        /// <summary>
        ///     Returns true if this unit is the base unit for the quantity and is also the base unit for the SI system.
        /// </summary>
        /// <returns></returns>
        public bool IsSIBaseUnit()
        {
            return TUnit.SIBaseUnit.Equals(this);
        }

        /// <summary>
        ///     Returns true if this unit is of an SI base quantity and is also the base unit for the quantity.
        /// </summary>
        /// <returns></returns>
        public bool IsSIUnit()
        {
            return TUnit.Dimensions.IsSI() && IsBaseUnit();
        }

        /// <summary>
        ///     Implicitly converts a unit to its abbreviation.
        /// </summary>
        /// <param name="unit"></param>
        public static implicit operator string(Unit<TUnit> unit)
        {
            return unit.Abbreviation;
        }

        /// <inheritdoc/>
        public sealed override string ToString()
        {
            return ToString("u", CultureInfo.CurrentCulture);
        }

        /// <inheritdoc/>
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            string formatted;
            if (format.IsEmpty)
            {
                formatted = Abbreviation;
            }
            else if (UnitFormatter.IsNameFormat(format))
            {
                formatted = UnitFormatter.FormatName(this, provider);
            }
            else
            {
                formatted = UnitFormatter.FormatAbbreviation(this, format);
            }

            if (formatted.AsSpan().TryCopyTo(destination))
            {
                charsWritten = formatted.Length;
                return true;
            }

            charsWritten = 0;
            return false;
        }

        /// <summary>
        ///     Converts the value to the specified unit.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public double Convert(double value, TUnit to)
        {
            var cache = Volatile.Read(ref LinearConversions);
            LinearConversion? conversion = _lastConversion;
            if (conversion is null || !ReferenceEquals(conversion.Generation, cache) || !ReferenceEquals(conversion.From, this) || !ReferenceEquals(conversion.To, to))
            {
                conversion = GetLinearConversion(to, cache);
                _lastConversion = conversion;
            }

            return conversion.IsLinear ? conversion.Apply(value) : ConvertExact(value, to);
        }

        internal bool IsLinearConversion(TUnit to) => GetLinearConversion(to, Volatile.Read(ref LinearConversions)).IsLinear;

        private LinearConversion GetLinearConversion(TUnit to, ConcurrentDictionary<ReferenceKey, LinearConversion> cache)
        {
            var key = new ReferenceKey(this, to);
            if (cache.TryGetValue(key, out LinearConversion? conversion))
            {
                return conversion;
            }

            conversion = CreateLinearConversion(to, cache);
            return cache.GetOrAdd(key, conversion);
        }

        private LinearConversion CreateLinearConversion(TUnit to, object generation)
        {
            if (ExplicitConversions.ContainsKey((Abbreviation, to.Abbreviation)) ||
                ExplicitConversions.ContainsKey((Abbreviation, TUnit.BaseUnit.Abbreviation)) ||
                ExplicitConversions.ContainsKey((TUnit.BaseUnit.Abbreviation, to.Abbreviation)) ||
                FactorToBase == Rational128.Zero ||
                to.FactorToBase == Rational128.Zero)
            {
                return new LinearConversion(this, to, generation);
            }

            Rational128 factor = FactorToBase / to.FactorToBase;
            Rational128 offset = (OffsetToBase - to.OffsetToBase) / to.FactorToBase;

            var factorHigh = (double)factor;
            var offsetHigh = (double)offset;

            if (!double.IsFinite(factorHigh) || !double.IsFinite(offsetHigh))
            {
                return new LinearConversion(this, to, generation);
            }

            var factorLow = (double)(factor - factorHigh);
            var offsetLow = (double)(offset - offsetHigh);

            return new LinearConversion(this, to, generation, factorHigh, factorLow, offsetHigh, offsetLow);
        }

        /// <summary>
        ///     Converts the value to the specified unit using exact rational arithmetic.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        internal double ConvertExact(double value, TUnit to)
        {
            if (ExplicitConversions.TryGetValue((Abbreviation, to.Abbreviation), out Func<Rational128, Rational128>? conversion))
            {
                return (double)conversion(value);
            }

            if (ExplicitConversions.TryGetValue((Abbreviation, TUnit.BaseUnit.Abbreviation), out Func<Rational128, Rational128>? convertToBase))
            {
                var inBaseUnit = convertToBase(value);

                if (ExplicitConversions.TryGetValue((TUnit.BaseUnit.Abbreviation, to.Abbreviation), out Func<Rational128, Rational128>? convertFromBase))
                {
                    return (double)convertFromBase(inBaseUnit);
                }

                if (to.FactorToBase == Rational128.Zero)
                {
                    throw new InvalidOperationException($"There is no known conversion from {this} to {to}");
                }

                return (double)((inBaseUnit - to.OffsetToBase) / to.FactorToBase);
            }

            if (FactorToBase == Rational128.Zero)
            {
                throw new InvalidOperationException($"There is no known conversion from {this} to {to}");
            }

            if (ExplicitConversions.TryGetValue((TUnit.BaseUnit.Abbreviation, to.Abbreviation), out Func<Rational128, Rational128>? convertTo))
            {
                return (double)convertTo((value * FactorToBase) + OffsetToBase);
            }

            if (to.FactorToBase == Rational128.Zero)
            {
                throw new InvalidOperationException($"There is no known conversion from {this} to {to}");
            }

            if (FactorToBase == to.FactorToBase)
            {
                return (double)(value + ((OffsetToBase - to.OffsetToBase) / FactorToBase));
            }

            return (double)((value * (FactorToBase / to.FactorToBase)) + ((OffsetToBase - to.OffsetToBase) / to.FactorToBase));
        }

        /// <inheritdoc />
        public T Convert<T>(T value, TUnit to)
            where T : struct, IFloatingPoint<T>, IPowerFunctions<T>
        {
            if (typeof(T) == typeof(double))
            {
                double converted = Convert(Unsafe.As<T, double>(ref value), to);
                return Unsafe.As<double, T>(ref converted);
            }

            // Lower-precision types are converted with a near-exact double result and rounded once to the target type
            if (typeof(T) == typeof(float) || typeof(T) == typeof(Half))
            {
                return T.CreateChecked(Convert(double.CreateChecked(value), to));
            }

            if (ExplicitConversions.ContainsKey((Abbreviation, to.Abbreviation)) ||
                ExplicitConversions.ContainsKey((Abbreviation, TUnit.BaseUnit.Abbreviation)) ||
                ExplicitConversions.ContainsKey((TUnit.BaseUnit.Abbreviation, to.Abbreviation)))
            {
                return T.CreateChecked(Convert(double.CreateChecked(value), to));
            }

            if (FactorToBase == 0 || to.FactorToBase == 0)
            {
                throw new InvalidOperationException($"There is no known conversion from {this} to {to}");
            }

            if (OffsetToBase != Rational128.Zero || to.OffsetToBase != Rational128.Zero)
            {
                T offset = T.CreateChecked((OffsetToBase - to.OffsetToBase) / to.FactorToBase);

                if (FactorToBase == to.FactorToBase)
                {
                    return value + offset;
                }

                return (value * T.CreateChecked(FactorToBase / to.FactorToBase)) + offset;
            }

            if (FactorToBase == to.FactorToBase)
            {
                return value;
            }

            // If the source unit is the base unit, we can convert using only the factor from base unit
            if (FactorToBase == 1)
            {
                return value / T.CreateChecked(to.FactorToBase);
            }

            // If the target unit is the base unit, we can convert using only the factor to base unit
            if (to.FactorToBase == 1)
            {
                return value * T.CreateChecked(FactorToBase);
            }

            // If both units have the same prefix source, we can convert using the prefix powers
            if (PrefixSource.Equals(to.PrefixSource))
            {
                return value * T.Pow(T.CreateChecked(10), T.CreateChecked(PrefixPower - to.PrefixPower));
            }

            // Otherwise, we convert using the factors to base unit
            return value * (T.CreateChecked(FactorToBase) / T.CreateChecked(to.FactorToBase));
        }

        /// <summary>
        ///     Registers an explicit conversion from one unit to another.
        ///     Subsequent conversions use the registration, including conversions routed through the base unit.
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="conversion"></param>
        public static void RegisterExplicitConversion(TUnit from, TUnit to, Func<Rational128, Rational128> conversion)
        {
            AddConversion((from.Abbreviation, to.Abbreviation), conversion);
            ArithmeticHelper.ClearSimplificationCache<TUnit>();
        }

        /// <summary>
        ///     Creates a custom unit with the specified abbreviation, name, and factor to base unit.
        /// </summary>
        /// <param name="abbreviation"></param>
        /// <param name="name"></param>
        /// <param name="factorToBase"></param>
        /// <returns></returns>
        /// <exception cref="AmbiguousUnitException"></exception>
        public static TUnit CreateCustomUnit(string abbreviation, string name, double factorToBase)
        {
            lock (CustomUnitsLock)
            {
                if (CustomUnits.Any(c => c.Name == name && c.Abbreviation != abbreviation))
                {
                    throw new AmbiguousUnitException($"Custom unit with name {name} already exists with a different abbreviation.");
                }

                if (IUnitMetadata<TUnit>.UnitsByAbbreviation.ContainsKey(abbreviation))
                {
                    throw new AmbiguousUnitException($"Unit with abbreviation {abbreviation} already exists.");
                }

                var unit = TUnit.BaseUnit.Create(abbreviation, name, factorToBase, Rational128.Zero, false);

                if (!IUnitMetadata<TUnit>.UnitsByAbbreviation.TryAdd(abbreviation, unit))
                {
                    throw new AmbiguousUnitException($"Unit with abbreviation {abbreviation} already exists.");
                }

                if (!CustomUnits.Add(unit))
                {
                    throw new AmbiguousUnitException($"Custom unit {abbreviation} already exists.");
                }

                _registeredUnits = null;

                UnitRegistryVersion.Increment();
                ArithmeticHelper.ClearSimplificationCache<TUnit>();
                return unit;
            }
        }

        /// <summary>
        /// Tries to get the individual unit components from a composed unit.
        /// </summary>
        /// <typeparam name="TUnit1"></typeparam>
        /// <typeparam name="TUnit2"></typeparam>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <returns></returns>
        protected virtual bool TryGetComponents<TUnit1, TUnit2>([NotNullWhen(true)] out TUnit1? unit1, [NotNullWhen(true)] out TUnit2? unit2)
            where TUnit1 : class, IUnit
            where TUnit2 : class, IUnit
        {
            if (typeof(TUnit1) == typeof(None) && TryGetOwnComponents(out IUnit[]? components) && components.Length == 1)
            {
                unit1 = None.Unit as TUnit1;
                unit2 = components[0] as TUnit2;
                return unit1 is not null && unit2 is not null;
            }

            if (UnitParser<TUnit>.TryGetComponents((TUnit)this, [typeof(TUnit1), typeof(TUnit2)], out components))
            {
                unit1 = (TUnit1)components[0];
                unit2 = (TUnit2)components[1];
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        /// <summary>
        /// Tries to get the individual unit components from a composed unit.
        /// </summary>
        /// <typeparam name="TUnit1"></typeparam>
        /// <typeparam name="TUnit2"></typeparam>
        /// <typeparam name="TUnit3"></typeparam>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <param name="unit3"></param>
        /// <returns></returns>
        protected virtual bool TryGetComponents<TUnit1, TUnit2, TUnit3>([NotNullWhen(true)] out TUnit1? unit1, [NotNullWhen(true)] out TUnit2? unit2, [NotNullWhen(true)] out TUnit3? unit3)
            where TUnit1 : class, IUnit
            where TUnit2 : class, IUnit
            where TUnit3 : class, IUnit
        {
            if (UnitParser<TUnit>.TryGetComponents((TUnit)this, [typeof(TUnit1), typeof(TUnit2), typeof(TUnit3)], out IUnit[]? components))
            {
                unit1 = (TUnit1)components[0];
                unit2 = (TUnit2)components[1];
                unit3 = (TUnit3)components[2];
                return true;
            }

            unit1 = null;
            unit2 = null;
            unit3 = null;
            return false;
        }

        /// <summary>
        /// Tries to get the individual unit components from a composed unit.
        /// </summary>
        /// <typeparam name="TUnit1"></typeparam>
        /// <typeparam name="TUnit2"></typeparam>
        /// <typeparam name="TUnit3"></typeparam>
        /// <typeparam name="TUnit4"></typeparam>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <param name="unit3"></param>
        /// <param name="unit4"></param>
        /// <returns></returns>
        protected virtual bool TryGetComponents<TUnit1, TUnit2, TUnit3, TUnit4>([NotNullWhen(true)] out TUnit1? unit1, [NotNullWhen(true)] out TUnit2? unit2, [NotNullWhen(true)] out TUnit3? unit3, [NotNullWhen(true)] out TUnit4? unit4)
            where TUnit1 : class, IUnit
            where TUnit2 : class, IUnit
            where TUnit3 : class, IUnit
            where TUnit4 : class, IUnit
        {
            if (UnitParser<TUnit>.TryGetComponents((TUnit)this, [typeof(TUnit1), typeof(TUnit2), typeof(TUnit3), typeof(TUnit4)], out IUnit[]? components))
            {
                unit1 = (TUnit1)components[0];
                unit2 = (TUnit2)components[1];
                unit3 = (TUnit3)components[2];
                unit4 = (TUnit4)components[3];
                return true;
            }

            unit1 = null;
            unit2 = null;
            unit3 = null;
            unit4 = null;
            return false;
        }

        /// <summary>
        /// Gets the components of this unit. Different compositions can produce the same abbreviation (e.g. hp·h is both
        /// horsepower hour and hectopond hand), so only an interpretation with the same conversion as this unit is accepted.
        /// </summary>
        private bool TryGetOwnComponents([NotNullWhen(true)] out IUnit[]? components)
        {
            return UnitParser<TUnit>.TryGetComponents(Abbreviation, (TUnit)this, out components, out _);
        }

        /// <summary>
        /// Creates a new unit.
        /// </summary>
        /// <param name="abbreviation"></param>
        /// <param name="name"></param>
        /// <param name="factor"></param>
        /// <param name="offset"></param>
        /// <param name="isPrefixAllowed"></param>
        /// <returns></returns>
        protected abstract TUnit Create(string abbreviation, string name, Rational128 factor, Rational128 offset, bool isPrefixAllowed);

        /// <summary>
        /// Creates a new unit.
        /// </summary>
        /// <param name="abbreviation"></param>
        /// <param name="name"></param>
        /// <param name="factor"></param>
        /// <param name="offset"></param>
        /// <param name="source"></param>
        /// <param name="prefixPower"></param>
        /// <returns></returns>
        protected abstract TUnit Create(string abbreviation, string name, Rational128 factor, Rational128 offset, TUnit source, int prefixPower);

        /// <summary>
        /// Creates a new unit.
        /// </summary>
        /// <param name="abbreviation"></param>
        /// <param name="name"></param>
        /// <param name="conversionToSI"></param>
        /// <param name="conversionFromSI"></param>
        /// <returns></returns>
        protected abstract TUnit Create(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI);

        /// <summary>
        /// Gets the canonical unit instance for the abbreviation, creating and registering it on first use.
        /// </summary>
        /// <param name="abbreviation"></param>
        /// <param name="creation"></param>
        /// <returns></returns>
        protected static TUnit GetOrAdd(string abbreviation, Func<string, TUnit> creation)
        {
            return IUnitMetadata<TUnit>.UnitsByAbbreviation.GetOrAdd(abbreviation, creation);
        }

        /// <summary>
        /// Gets the canonical unit instance for the abbreviation, creating and registering it on first use.
        /// Different compositions can produce the same abbreviation with a different conversion, e.g. hp·h is both horsepower hour
        /// (power × time) and hectopond hand (force × length). If the canonical instance does not have the expected factor,
        /// a distinct, non-interned instance is returned so the conversion of the requested composition is preserved.
        /// </summary>
        /// <param name="abbreviation"></param>
        /// <param name="factorToBase">The factor to the base unit of the requested composition.</param>
        /// <param name="creation"></param>
        /// <returns></returns>
        protected static TUnit GetOrAdd(string abbreviation, Rational128 factorToBase, Func<string, TUnit> creation)
        {
            TUnit unit = IUnitMetadata<TUnit>.UnitsByAbbreviation.GetOrAdd(abbreviation, creation);
            if (ArithmeticHelper.IsSameValue(unit.FactorToBase, factorToBase) && Rational128.IsZero(unit.OffsetToBase))
            {
                return unit;
            }

            return creation(abbreviation);
        }

        /// <summary>
        /// Gets or adds the unit composed from the given component unit, keyed by the component instance.
        /// Avoids building the composite abbreviation on every call once the composition is known.
        /// </summary>
        /// <param name="component"></param>
        /// <param name="creation"></param>
        /// <returns></returns>
        protected static TUnit GetOrAddComposite<TComponent>(TComponent component, Func<TComponent, TUnit> creation)
            where TComponent : class
        {
            var key = new ReferenceKey(component, typeof(TComponent));
            if (CompositesByComponents.TryGetValue(key, out TUnit? unit))
            {
                return unit;
            }

            return CompositesByComponents.GetOrAdd(key, creation(component));
        }

        /// <summary>
        /// Gets or adds the unit composed of two component units, keyed by their instances.
        /// Avoids rebuilding composite abbreviations and names on repeated dimensional arithmetic.
        /// </summary>
        protected static TUnit GetOrAddComposite<TComponent1, TComponent2>(TComponent1 component1, TComponent2 component2, Func<TComponent1, TComponent2, TUnit> creation)
            where TComponent1 : class
            where TComponent2 : class
        {
            var key = new ReferenceKey(component1, component2);
            if (CompositesByComponents.TryGetValue(key, out TUnit? unit))
            {
                return unit;
            }

            return CompositesByComponents.GetOrAdd(key, creation(component1, component2));
        }

        /// <summary>
        /// Gets or adds the unit composed of three component units, keyed by their instances.
        /// Avoids rebuilding composite abbreviations and names on repeated dimensional arithmetic.
        /// </summary>
        protected static TUnit GetOrAddComposite<TComponent1, TComponent2, TComponent3>(TComponent1 component1, TComponent2 component2, TComponent3 component3, Func<TComponent1, TComponent2, TComponent3, TUnit> creation)
            where TComponent1 : class
            where TComponent2 : class
            where TComponent3 : class
        {
            var key = new ReferenceKey(component1, component2, component3);
            if (CompositesByComponents.TryGetValue(key, out TUnit? unit))
            {
                return unit;
            }

            return CompositesByComponents.GetOrAdd(key, creation(component1, component2, component3));
        }

        /// <summary>
        /// Gets or adds the unit composed of four component units, keyed by their instances.
        /// Avoids rebuilding composite abbreviations and names on repeated dimensional arithmetic.
        /// </summary>
        protected static TUnit GetOrAddComposite<TComponent1, TComponent2, TComponent3, TComponent4>(TComponent1 component1, TComponent2 component2, TComponent3 component3, TComponent4 component4, Func<TComponent1, TComponent2, TComponent3, TComponent4, TUnit> creation)
            where TComponent1 : class
            where TComponent2 : class
            where TComponent3 : class
            where TComponent4 : class
        {
            var key = new ReferenceKey(component1, component2, component3, component4);
            if (CompositesByComponents.TryGetValue(key, out TUnit? unit))
            {
                return unit;
            }

            return CompositesByComponents.GetOrAdd(key, creation(component1, component2, component3, component4));
        }

        private static bool TryParseInternal([NotNullWhen(true)] string? s, IFormatProvider? formatProvider, ParsingOptions? options, [MaybeNullWhen(false)] out TUnit unit)
        {
            return UnitParser<TUnit>.TryParseUnit(s.AsSpan(), formatProvider, options ?? ParsingOptions.Default, out unit);
        }

        internal static bool TryParseCompositeComponent(ReadOnlySpan<char> s, IFormatProvider? formatProvider, ParsingOptions options, [MaybeNullWhen(false)] out TUnit unit)
        {
            s = s.Trim();
            if (s.IsEmpty)
            {
                unit = null;
                return false;
            }

            if (TUnit.TryParseDeclaredUnit(s, formatProvider, options, out unit) ||
                TUnit.TryParseCompositeUnit(s, formatProvider, options, out unit))
            {
                return true;
            }

            var culture = formatProvider as CultureInfo ?? CultureInfo.CurrentCulture;
            return UnitParser<TUnit>.TryFindKnownUnit(s, culture.CompareInfo, options, out unit);
        }

        private static IEnumerable<TUnit> GetPrefixedUnits(TUnit quantityUnit)
        {
            yield return quantityUnit;

            if (!quantityUnit.IsMetricPrefixAllowed)
            {
                yield break;
            }

            foreach (var prefix in MetricUnitPrefix.Prefixes)
            {
                yield return quantityUnit.GetPrefixedUnit(prefix);
            }
        }

        private static TUnit[] GenerateUnits()
        {
            var units = TUnit.GetDeclaredUnits();

            foreach (var unit in units)
            {
                IUnitMetadata<TUnit>.UnitsByAbbreviation.TryAdd(unit.Abbreviation, unit);
            }

            return [.. units.SelectMany(GetPrefixedUnits)];
        }

        private static TUnit ParseInternal(string s, IFormatProvider? formatProvider, ParsingOptions? options)
        {
            if (!TryParseInternal(s, formatProvider, options, out var unit))
            {
                throw new ArgumentException($"Unit {s} is not recognized as a valid unit for {typeof(TUnit)}");
            }

            return unit;
        }

        private static TUnit ParseInternal(ReadOnlySpan<char> s, IFormatProvider? formatProvider, ParsingOptions? options)
        {
            if (!UnitParser<TUnit>.TryParseUnit(s, formatProvider, options ?? ParsingOptions.Default, out var unit))
            {
                throw new ArgumentException($"Unit {s} is not recognized as a valid unit for {typeof(TUnit)}");
            }

            return unit;
        }
    }
}