using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Quantify.NET.Extensions;
using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using static Quantify.NET.Quantities.Units.Base.Constants;

namespace Quantify.NET.Quantities.Units.Base
{
    /// <summary>
    ///    Represents a unit of measurement.
    /// </summary>
    /// <typeparam name="TUnit"></typeparam>
    public abstract record Unit<TUnit> : IUnit<TUnit>, ICompositeUnit<None, TUnit>, IDeltaUnit<TUnit, TUnit>
        where TUnit : Unit<TUnit>,
        IUnitMetadata<TUnit>,
        ICompositeUnit<None, TUnit>
    {
        private static readonly Lazy<TUnit[]> BaseUnits;

        private static readonly HashSet<TUnit> CustomUnits = new();

        // ReSharper disable once StaticMemberInGenericType
        private static readonly Lazy<(Type[] Types, MethodInfo[] TryParseMethods, MethodInfo CreateMethod)[]> Compositions;

        // ReSharper disable once StaticMemberInGenericType
        private static readonly ConcurrentDictionary<(string, string), Func<Rational128, Rational128>> Conversions;

        // ReSharper disable once StaticMemberInGenericType
        private static readonly ConcurrentDictionary<string, TUnit> UnitCache;

        // ReSharper disable once StaticMemberInGenericType
        private static readonly ConcurrentDictionary<string, (TUnit Unit, IUnit[] Components)> UnitComponents;

        // ReSharper disable once StaticMemberInGenericType
        private static readonly object CustomUnitsLock = new();

        private static TUnit[]? _unitsCache;

        // ReSharper disable once StaticMemberInGenericType
        private static IReadOnlyList<TUnit>? _registeredUnitsCache;

        // ReSharper disable once StaticMemberInGenericType
        private static LinearConversionCache LinearConversions = new();

        // ReSharper disable once StaticMemberInGenericType
        private static readonly ConcurrentDictionary<ConversionKey, TUnit> CompositeCache = new();

        // Most recently used conversion from this unit; validated by reference so record copies never reuse it
        private LinearConversion? _lastConversion;

        // How the name is built; set on creation for prefixed and composite units, otherwise derived lazily
        private UnitNameParts? _nameParts;

        // The unit this unit is an unnamed alias of
        private TUnit? _nameSource;

        private sealed class LinearConversionCache
        {
            public object Generation { get; } = new();
            public ConcurrentDictionary<ConversionKey, LinearConversion> Entries { get; } = new();
        }

        private readonly struct ConversionKey : IEquatable<ConversionKey>
        {
            private readonly object _u1;
            private readonly object _u2;
            private readonly object? _u3;
            private readonly object? _u4;

            private readonly int _dimensions;

            public ConversionKey(object u1, object u2)
            {
                _u1 = u1;
                _u2 = u2;
                _u3 = null;
                _u4 = null;
                _dimensions = 2;
            }

            public ConversionKey(object u1, object u2, object u3)
            {
                _u1 = u1;
                _u2 = u2;
                _u3 = u3;
                _u4 = null;
                _dimensions = 3;
            }

            public ConversionKey(object u1, object u2, object u3, object u4)
            {
                _u1 = u1;
                _u2 = u2;
                _u3 = u3;
                _u4 = u4;
                _dimensions = 4;
            }

            public bool Equals(ConversionKey other)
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

            public override bool Equals(object? obj) => obj is ConversionKey other && Equals(other);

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
            Conversions = new ConcurrentDictionary<(string, string), Func<Rational128, Rational128>>();
            UnitComponents = new ConcurrentDictionary<string, (TUnit Unit, IUnit[] Components)>();
            UnitCache = new ConcurrentDictionary<string, TUnit>();

            BaseUnits = new Lazy<TUnit[]>(GenerateUnits);

            Compositions = new Lazy<(Type[] Types, MethodInfo[] TryParseMethods, MethodInfo CreateMethod)[]>(
                () => typeof(TUnit).GetInterfaces()
                    .Where(IsCompositeUnitType)
                    .Select(
                        i =>
                        {
                            Type[] types = i.GetGenericArguments();
                            var createMethod = typeof(TUnit).GetMethodFromBase(nameof(ICompositeUnit<None, None>.CreateFrom), BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, types)!;
                            return (
                                Types: types,
                                TryParseMethods: types.Select(
                                        t => t.GetMethodFromBase(nameof(TryParse), BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, typeof(string), typeof(IFormatProvider), t.MakeByRefType())!)
                                    .ToArray(),
                                CreateMethod: createMethod
                            );
                        })
                    .ToArray());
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

        /// <inheritdoc />
        public static TUnit[] Units => _unitsCache ?? BuildUnitsCache();

        /// <summary>
        /// Gets an immutable view of all currently registered units.
        /// </summary>
        public static IReadOnlyList<TUnit> RegisteredUnits
        {
            get
            {
                if (_registeredUnitsCache is not null)
                {
                    return _registeredUnitsCache;
                }

                BuildUnitsCache();
                return _registeredUnitsCache!;
            }
        }

        /// <summary>
        /// Enumerates all currently registered units.
        /// </summary>
        public static IEnumerable<TUnit> EnumerateUnits()
        {
            TUnit[] baseUnits;
            lock (CustomUnitsLock)
            {
                baseUnits = TUnit.GetDeclaredUnits().Concat(CustomUnits).DistinctBy(u => u.Name).ToArray();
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

            foreach (var composite in Compositions.Value.OrderBy(c => c.Types.Length))
            {
                foreach (var args in GetArguments(composite.Types))
                {
                    var unit = (TUnit)composite.CreateMethod.Invoke(null, args)!;
                    yield return unit;
                }
            }
        }

        private static IEnumerable<object[]> GetArguments(Type[] types)
        {
            var enumerators = new IEnumerator<object>?[types.Length];
            var cachedUnits = new List<object>[types.Length];
            var exhausted = new bool[types.Length];
            var arguments = new object[types.Length];

            try
            {
                for (var i = 0; i < types.Length; i++)
                {
                    var enumerator = EnumerateUnitsOfType(types[i]).GetEnumerator();
                    enumerators[i] = enumerator;
                    if (!enumerator.MoveNext())
                    {
                        yield break;
                    }

                    cachedUnits[i] = [enumerator.Current];
                }

                // The last component is the outermost loop so the first component varies fastest, e.g. b.s⁻¹, B.s⁻¹, kb.s⁻¹, ... before b.m⁻¹.
                foreach (var permutation in Expand(types.Length - 1))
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

            IEnumerable<object[]> Expand(int dimension)
            {
                if (dimension < 0)
                {
                    yield return (object[])arguments.Clone();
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

        private static IEnumerable<object> EnumerateUnitsOfType(Type unitType)
        {
            if (unitType == typeof(None))
            {
                // Single-component compositions (e.g. squared, cubed or reciprocal units) use None as placeholder for the absent component
                yield return None.Unit;
                yield break;
            }
            var unitsEnumerable = typeof(Unit<>).MakeGenericType(unitType).GetMethod(nameof(EnumerateUnits), BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic) is MethodInfo unitsMethod
                ? (IEnumerable<object>)unitsMethod.Invoke(null, null)!
                : throw new InvalidOperationException($"Unit type {unitType.FullName} does not have a static EnumerateUnits method.");
            foreach (var unit in unitsEnumerable)
            {
                yield return unit;
            }
        }

        private static TUnit[] BuildUnitsCache()
        {
            lock (CustomUnitsLock)
            {
                var units = new TUnit[BaseUnits.Value.Length + CustomUnits.Count];
                BaseUnits.Value.CopyTo(units, 0);
                CustomUnits.CopyTo(units, BaseUnits.Value.Length);
                _unitsCache = units;
                _registeredUnitsCache = Array.AsReadOnly((TUnit[])units.Clone());
                return units;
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
            if (!Conversions.TryAdd(key, conversion))
            {
                return false;
            }

            // In-flight lookups may still populate the old dictionary, but cannot populate the new generation.
            Interlocked.Exchange(ref LinearConversions, new LinearConversionCache());
            return true;
        }

        internal bool IsMetricPrefixAllowed { get; }
        internal Rational128 FactorToBase { get; }
        internal Rational128 OffsetToBase { get; }
        internal int PrefixPower { get; }
        internal TUnit PrefixSource { get; }

        Rational128 IUnit.FactorToBase => FactorToBase;

        /// <inheritdoc />
        public IUnitMetadata Metadata => UnitMetadata<TUnit>.Instance;

        /// <inheritdoc />
        public IReadOnlyList<IUnit> Components
        {
            get
            {
                if (TryGetComponents(Abbreviation, out IUnit[]? components, out _))
                {
                    return Array.AsReadOnly(components);
                }

                return Array.AsReadOnly<IUnit>([(TUnit)this]);
            }
        }

        /// <inheritdoc />
        public bool IsComposite => TryGetComponents(Abbreviation, out _, out _);

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out IReadOnlyList<IUnit>? components)
        {
            if (TryGetComponents(Abbreviation, out IUnit[]? componentArray, out _))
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
        ///     Combinable format flags: <c>u</c> abbreviation (default), <c>n</c> full name, <c>a</c> plain ASCII (e.g. m.s^-2),
        ///     <c>f</c> fraction notation (e.g. m/s²), <c>d</c> middle dot separator (e.g. kg·m²), <c>*</c> asterisk separator.
        /// </param>
        /// <param name="formatProvider">
        ///     Determines the language of the full name (<c>n</c>), see <see cref="Quantify.NET.Globalization.UnitFormatInfo"/>.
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
                : UnitFormatter.Format(Abbreviation, format);
        }

        /// <summary>
        ///     Parses a string into a unit.
        /// </summary>
        /// <param name="s"></param>
        /// <param name="provider"></param>
        /// <returns></returns>
        public static TUnit Parse(string s, IFormatProvider? provider = null)
        {
            return ParseInternal(s, provider);
        }

        /// <inheritdoc />
        public static TUnit Parse(ReadOnlySpan<char> s, IFormatProvider? provider = null)
        {
            return ParseInternal(s, provider);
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
            return TryParseInternal(s, provider, out result);
        }

        /// <inheritdoc />
        public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, [MaybeNullWhen(false)] out TUnit result)
        {
            return TryParseInternal(s, provider, out result);
        }

        /// <summary>
        /// Tries to parse a character span using the current culture.
        /// </summary>
        public static bool TryParse(ReadOnlySpan<char> s, [MaybeNullWhen(false)] out TUnit result)
        {
            return TryParseInternal(s, null, out result);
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
            if (UnitCache.TryGetValue(abbreviation, out var existing))
            {
                return existing;
            }

            return CreateAlias(abbreviation, name);
        }

        private TUnit CreateAlias(string abbreviation, string? name)
        {
            return UnitCache.GetOrAdd(
                abbreviation,
                abr =>
                {
                    TUnit alias;
                    if (Conversions.TryGetValue((TUnit.BaseUnit.Abbreviation, Abbreviation), out Func<Rational128, Rational128>? conversionFromSI) &&
                        Conversions.TryGetValue((Abbreviation, TUnit.BaseUnit.Abbreviation), out Func<Rational128, Rational128>? conversionToSI))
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
            if (!UnitCache.ContainsKey(abbreviation))
            {
                var existingUnit = TUnit.GetDeclaredUnits().SingleOrDefault(u => u.Abbreviation == abbreviation);

                if (existingUnit != null)
                {
                    UnitCache.TryAdd(abbreviation, existingUnit);
                }
            }

            if (FactorToBase == 0)
            {
                throw new InvalidOperationException($"Unit {Name} ({Abbreviation}) does not have a defined factor to base unit");
            }

            return UnitCache.GetOrAdd(abbreviation, abr =>
            {
                var prefixedUnit = Create(abr, $"{prefix.NamePrefix}{Name}", FactorToBase * PowerOfTen(prefix.Power), OffsetToBase, (TUnit)this, prefix.Power);
                prefixedUnit._nameParts = new PrefixedUnitName(prefix.NamePrefix, this);
                return prefixedUnit;
            });
        }

        private static Rational128 PowerOfTen(int power)
        {
            var result = Rational128.One;
            var ten = new Rational128(10);
            for (var i = 0; i < Math.Abs(power); i++)
            {
                result *= ten;
            }

            return power < 0 ? Rational128.One / result : result;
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
                formatted = UnitFormatter.Format(Abbreviation, format);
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
            if (conversion is null || !ReferenceEquals(conversion.Generation, cache.Generation) || !ReferenceEquals(conversion.From, this) || !ReferenceEquals(conversion.To, to))
            {
                conversion = GetLinearConversion(to, cache);
                _lastConversion = conversion;
            }

            return conversion.IsLinear ? conversion.Apply(value) : ConvertExact(value, to);
        }

        internal bool IsLinearConversion(TUnit to) => GetLinearConversion(to, Volatile.Read(ref LinearConversions)).IsLinear;

        private LinearConversion GetLinearConversion(TUnit to, LinearConversionCache cache)
        {
            var key = new ConversionKey(this, to);
            if (cache.Entries.TryGetValue(key, out LinearConversion? conversion))
            {
                return conversion;
            }

            conversion = CreateLinearConversion(to, cache.Generation);
            return cache.Entries.GetOrAdd(key, conversion);
        }

        private LinearConversion CreateLinearConversion(TUnit to, object generation)
        {
            if (Conversions.ContainsKey((Abbreviation, to.Abbreviation)) ||
                Conversions.ContainsKey((Abbreviation, TUnit.BaseUnit.Abbreviation)) ||
                Conversions.ContainsKey((TUnit.BaseUnit.Abbreviation, to.Abbreviation)) ||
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
            if (Conversions.TryGetValue((Abbreviation, to.Abbreviation), out Func<Rational128, Rational128>? conversion))
            {
                return (double)conversion(value);
            }

            if (Conversions.TryGetValue((Abbreviation, TUnit.BaseUnit.Abbreviation), out Func<Rational128, Rational128>? convertToBase))
            {
                var inBaseUnit = convertToBase(value);

                if (Conversions.TryGetValue((TUnit.BaseUnit.Abbreviation, to.Abbreviation), out Func<Rational128, Rational128>? convertFromBase))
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

            if (Conversions.TryGetValue((TUnit.BaseUnit.Abbreviation, to.Abbreviation), out Func<Rational128, Rational128>? convertTo))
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

            if (Conversions.ContainsKey((Abbreviation, to.Abbreviation)) ||
                Conversions.ContainsKey((Abbreviation, TUnit.BaseUnit.Abbreviation)) ||
                Conversions.ContainsKey((TUnit.BaseUnit.Abbreviation, to.Abbreviation)))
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
        /// <exception cref="ArgumentException"></exception>
        public static TUnit CreateCustomUnit(string abbreviation, string name, double factorToBase)
        {
            var unit = TUnit.BaseUnit.Create(abbreviation, name, factorToBase, Rational128.Zero, false);
            if (!UnitCache.TryAdd(abbreviation, unit))
            {
                throw new ArgumentException($"Unit with abbreviation {abbreviation} already exists.");
            }

            lock (CustomUnitsLock)
            {
                if (!CustomUnits.Add(unit))
                {
                    throw new ArgumentException($"Custom unit already exists.");
                }

                _unitsCache = null;
                _registeredUnitsCache = null;
            }

            ArithmeticHelper.ClearSimplificationCache<TUnit>();
            return unit;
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
            if (typeof(TUnit1) == typeof(None) && TryGetComponents(Abbreviation, out IUnit[]? components, out var unit) && components.Length == 1)
            {
                unit1 = None.Unit as TUnit1;
                unit2 = components[0] as TUnit2;
                return unit1 is not null && unit2 is not null;
            }

            if (TryGetComponents(Abbreviation, out components, out unit) && components.Length == 2)
            {
                unit1 = components[0] as TUnit1;
                unit2 = components[1] as TUnit2;
                return unit1 is not null && unit2 is not null;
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
            if (TryGetComponents(Abbreviation, out IUnit[]? components, out var unit) && components.Length == 3)
            {
                unit1 = components[0] as TUnit1;
                unit2 = components[1] as TUnit2;
                unit3 = components[2] as TUnit3;
                return unit1 is not null && unit2 is not null && unit3 is not null;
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
            if (TryGetComponents(Abbreviation, out IUnit[]? components, out var unit) && components.Length == 4)
            {
                unit1 = components[0] as TUnit1;
                unit2 = components[1] as TUnit2;
                unit3 = components[2] as TUnit3;
                unit4 = components[3] as TUnit4;
                return unit1 is not null && unit2 is not null && unit3 is not null && unit4 is not null;
            }

            unit1 = null;
            unit2 = null;
            unit3 = null;
            unit4 = null;
            return false;
        }

        /// <summary>
        /// Tries to get the individual unit components from a composed unit.
        /// </summary>
        /// <param name="abbreviation"></param>
        /// <param name="components"></param>
        /// <param name="unit"></param>
        /// <returns></returns>
        protected static bool TryGetComponents(string abbreviation, [NotNullWhen(true)] out IUnit[]? components, [NotNullWhen(true)] out TUnit? unit)
        {
            if (UnitComponents.TryGetValue(abbreviation, out (TUnit Unit, IUnit[] Components) cache))
            {
                unit = cache.Unit;
                components = cache.Components;
                return true;
            }

            StringBuilder unitBuilder = new();
            var matches = Regexes.UnitCompositionRegex.Matches(abbreviation);

            Dictionary<(Type[] Types, MethodInfo[] TryParseMethods, MethodInfo CreateMethod), Dictionary<int, IUnit>> validCompositions =
                Compositions.Value.Where(c => c.Types.Count(t => t != typeof(None)) <= matches.Count)
                    .ToDictionary(
                        k => k,
                        v =>
                        {
                            if (v.Types[0] == typeof(None))
                            {
                                return new Dictionary<int, IUnit> { { 0, None.SIBaseUnit } };
                            }

                            return new Dictionary<int, IUnit>();
                        });

            if (validCompositions.Count == 0)
            {
                unit = null;
                components = null;
                return false;
            }

            var matchIndex = 0;

            foreach (Match match in matches)
            {
                var operatorGroup = match.Groups["OPERATOR"];
                var unitGroup = match.Groups["UNIT"];
                var powerGroup = match.Groups["POWER"];

                foreach (KeyValuePair<(Type[] Types, MethodInfo[] TryParseMethods, MethodInfo CreateMethod), Dictionary<int, IUnit>> composition in validCompositions.ToArray())
                {
                    // If the composition is already 'full' but we haven't processed all matches yet, then it is not valid
                    if (composition.Value.Count == composition.Key.TryParseMethods.Length)
                    {
                        validCompositions.Remove(composition.Key);
                        continue;
                    }

                    // For units that contain '.' or '/' in their abbreviation, e.g. ft.lbf (foot-pound)
                    // Try to match a combination of previous matches and the current one
                    var isFirst = true;
                    var intermediateUnit = new StringBuilder();
                    for (int i = composition.Value.Keys.MaxOrDefault(); i < matchIndex; i++)
                    {
                        if (isFirst)
                        {
                            intermediateUnit
                                .Append(matches[i].Groups["UNIT"].Value)
                                .Append(matches[i].Groups["POWER"].Value);
                            isFirst = false;
                        }
                        else
                        {
                            intermediateUnit.Append(matches[i]);
                        }
                    }

                    if (!isFirst)
                    {
                        intermediateUnit.Append(operatorGroup.Value);
                    }

                    intermediateUnit.Append(unitGroup.Value);

                    // Call the try parse method for the current composition
                    var tryParseMethod = composition.Key.TryParseMethods[composition.Value.Count];
                    object?[] parameters = [intermediateUnit.ToString(), CultureInfo.InvariantCulture, null];
                    if (!(bool)tryParseMethod.Invoke(null, parameters)!)
                    {
                        if (composition.Key.TryParseMethods.Length - composition.Value.Count > matches.Count - matchIndex - 1)
                        {
                            validCompositions.Remove(composition.Key);
                        }
                    }
                    else
                    {
                        composition.Value.Add(matchIndex + 1, (IUnit)parameters[2]!);
                    }
                }

                if (validCompositions.Count == 0)
                {
                    unit = null;
                    components = null;
                    return false;
                }

                var power = 1;
                if (powerGroup.Success)
                {
                    string powerString = powerGroup.Value.TrimStart('^').ReplaceSuperscriptNumbers();
                    if (!int.TryParse(powerString, out power))
                    {
                        unit = null;
                        components = null;
                        return false;
                    }
                }

                if (operatorGroup.Success)
                {
                    if (operatorGroup.Value == "/")
                    {
                        power *= -1;
                    }

                    unitBuilder.Append('.');
                }

                unitBuilder.Append(unitGroup.Value);

                if (power != 1)
                {
                    unitBuilder.Append(power.ConvertToSuperscript());
                }

                matchIndex++;
            }

            if (validCompositions.Count != 1)
            {
                unit = null;
                components = null;
                return false;
            }

            KeyValuePair<(Type[] Types, MethodInfo[] TryParseMethods, MethodInfo CreateMethod), Dictionary<int, IUnit>> result = validCompositions.Single();
            var createMethod = result.Key.CreateMethod;
            components = result.Value.Values.ToArray();
            var createdUnit = (TUnit)createMethod.Invoke(null, components)!;

            if (createdUnit.Abbreviation != unitBuilder.ToString())
            {
                unit = createdUnit;
                return false;
            }

            unit = UnitCache.GetOrAdd(createdUnit.Abbreviation, createdUnit);
            UnitComponents[abbreviation] = (unit, components);
            return true;
        }

        /// <summary>
        /// Gets all the components of a composed unit.
        /// </summary>
        /// <returns></returns>
        protected IUnit[] GetComponents()
        {
            if (TryGetComponents(Abbreviation, out IUnit[]? components, out _))
            {
                return components;
            }

            return [(TUnit)this];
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
        /// Gets or adds the unit to the cache.
        /// </summary>
        /// <param name="abbreviation"></param>
        /// <param name="creation"></param>
        /// <returns></returns>
        protected static TUnit GetOrAdd(string abbreviation, Func<string, TUnit> creation)
        {
            return UnitCache.GetOrAdd(abbreviation, creation);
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
            var key = new ConversionKey(component, typeof(TComponent));
            if (CompositeCache.TryGetValue(key, out TUnit? unit))
            {
                return unit;
            }

            return CompositeCache.GetOrAdd(key, creation(component));
        }

        /// <summary>
        /// Gets or adds the unit composed of two component units, keyed by their instances.
        /// Avoids rebuilding composite abbreviations and names on repeated dimensional arithmetic.
        /// </summary>
        protected static TUnit GetOrAddComposite<TComponent1, TComponent2>(TComponent1 component1, TComponent2 component2, Func<TComponent1, TComponent2, TUnit> creation)
            where TComponent1 : class
            where TComponent2 : class
        {
            var key = new ConversionKey(component1, component2);
            if (CompositeCache.TryGetValue(key, out TUnit? unit))
            {
                return unit;
            }

            return CompositeCache.GetOrAdd(key, creation(component1, component2));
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
            var key = new ConversionKey(component1, component2, component3);
            if (CompositeCache.TryGetValue(key, out TUnit? unit))
            {
                return unit;
            }

            return CompositeCache.GetOrAdd(key, creation(component1, component2, component3));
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
            var key = new ConversionKey(component1, component2, component3, component4);
            if (CompositeCache.TryGetValue(key, out TUnit? unit))
            {
                return unit;
            }

            return CompositeCache.GetOrAdd(key, creation(component1, component2, component3, component4));
        }

        private static bool IsCompositeUnitType(Type i)
        {
            if (!i.IsGenericType)
            {
                return false;
            }

            if (i.GetGenericArguments()
                .Any(t => t == typeof(TUnit) || (t.IsGenericType && IntermediateTypes.Contains(t.GetGenericTypeDefinition()))))
            {
                return false;
            }

            var genericTypeDefinition = i.GetGenericTypeDefinition();
            return CompositeTypes.Contains(genericTypeDefinition);
        }

        private static bool TryParseInternal([NotNullWhen(true)] string? s, IFormatProvider? formatProvider, [MaybeNullWhen(false)] out TUnit unit)
        {
            return TryParseInternal(s.AsSpan(), formatProvider, out unit);
        }

        internal static bool TryParseCompositeComponent(ReadOnlySpan<char> s, IFormatProvider? formatProvider, [MaybeNullWhen(false)] out TUnit unit)
        {
            s = s.Trim();
            if (s.IsEmpty)
            {
                unit = null;
                return false;
            }

            if (TUnit.TryParseDeclaredUnit(s, formatProvider, out unit) ||
                TUnit.TryParseCompositeUnit(s, formatProvider, out unit))
            {
                return true;
            }

            var culture = formatProvider as CultureInfo ?? CultureInfo.CurrentCulture;
            return TryFindKnownUnit(s, culture.CompareInfo, matchName: true, out unit);
        }

        private static bool TryParseInternal(ReadOnlySpan<char> s, IFormatProvider? formatProvider, [MaybeNullWhen(false)] out TUnit unit)
        {
            s = s.Trim();
            if (s.IsEmpty)
            {
                unit = null;
                return false;
            }

            if (TUnit.TryParseDeclaredUnit(s, formatProvider, out unit))
            {
                return true;
            }

            if (TUnit.TryParseCompositeUnit(s, formatProvider, out unit))
            {
                return true;
            }

            var culture = formatProvider as CultureInfo ?? CultureInfo.CurrentCulture;
            if (TryFindKnownUnit(s, culture.CompareInfo, matchName: true, out unit))
            {
                return true;
            }

            var unitText = s.ToString();
            if (TryGetComponents(unitText, out _, out unit))
            {
                return true;
            }

            // ASCII micro prefix: "um" -> "µm". Only applied when the remainder is a known unit, so canonical matches always take precedence.
            if (s.Length > 1 && s[0] == 'u')
            {
                var micro = MetricUnitPrefix.Micro.SymbolPrefix + unitText[1..];
                if (TryFindKnownUnit(micro.AsSpan(), culture.CompareInfo, matchName: false, out unit))
                {
                    return true;
                }
            }

            var normalized = NormalizeAsciiNotation(unitText);
            if (normalized is null || normalized == unitText)
            {
                unit = null;
                return false;
            }

            if (TryFindKnownUnit(normalized.AsSpan(), culture.CompareInfo, matchName: false, out unit))
            {
                return true;
            }

            if (TryGetComponents(normalized, out _, out unit))
            {
                return true;
            }

            var microNormalized = NormalizeAsciiNotation(unitText, replaceAsciiMicro: true);
            return microNormalized is not null && microNormalized != normalized && TryGetComponents(microNormalized, out _, out unit);
        }

        private static bool TryFindKnownUnit(ReadOnlySpan<char> s, CompareInfo compareInfo, bool matchName, [MaybeNullWhen(false)] out TUnit unit)
        {
            foreach (var candidate in BaseUnits.Value)
            {
                if (compareInfo.Compare(candidate.Abbreviation.AsSpan(), s, CompareOptions.None) == 0 ||
                    (matchName && compareInfo.Compare(candidate.Name.AsSpan(), s, CompareOptions.None) == 0))
                {
                    unit = candidate;
                    return true;
                }
            }

            if (matchName)
            {
                TUnit? namedCustomUnit = null;
                lock (CustomUnitsLock)
                {
                    foreach (var candidate in CustomUnits)
                    {
                        if (compareInfo.Compare(candidate.Name.AsSpan(), s, CompareOptions.None) == 0 &&
                            (namedCustomUnit is null || string.CompareOrdinal(candidate.Abbreviation, namedCustomUnit.Abbreviation) < 0))
                        {
                            namedCustomUnit = candidate;
                        }
                    }
                }

                if (namedCustomUnit is not null)
                {
                    unit = namedCustomUnit;
                    return true;
                }
            }

            //foreach (var candidate in UnitCache.Values)
            //{
            //    if (compareInfo.Compare(candidate.Abbreviation.AsSpan(), s, CompareOptions.None) == 0)
            //    {
            //        unit = candidate;
            //        return true;
            //    }
            //}

            unit = null;
            return false;
        }

        /// <summary>
        /// Converts plain ASCII unit notation (e.g. "m/s^2", "m*s-2", "1/s", "m2") to the canonical notation (e.g. "m.s⁻²").
        /// Returns null if the input cannot be tokenized.
        /// </summary>
        private static string? NormalizeAsciiNotation(string s, bool replaceAsciiMicro = false)
        {
            var input = new string(s.Where(c => !char.IsWhiteSpace(c)).ToArray())
                .Replace('*', '.')
                .Replace('·', '.')
                .Replace('×', '.');

            if (input.StartsWith("1/", StringComparison.Ordinal))
            {
                input = input[1..];
            }

            var builder = new StringBuilder();
            var position = 0;
            foreach (Match match in Regexes.AsciiUnitTokenRegex.Matches(input))
            {
                if (match.Length == 0)
                {
                    break;
                }

                var power = 1;
                var powerGroup = match.Groups["POWER"];
                if (powerGroup.Success && !int.TryParse(powerGroup.Value.TrimStart('^').ReplaceSuperscriptNumbers(), out power))
                {
                    return null;
                }

                if (match.Groups["OPERATOR"].Value == "/")
                {
                    power *= -1;
                }

                if (builder.Length > 0)
                {
                    builder.Append('.');
                }

                var unitText = match.Groups["UNIT"].Value;
                if (replaceAsciiMicro && unitText.Length > 1 && unitText[0] == 'u')
                {
                    unitText = MetricUnitPrefix.Micro.SymbolPrefix + unitText[1..];
                }

                builder.Append(unitText);
                if (power != 1)
                {
                    builder.Append(power.ConvertToSuperscript());
                }

                position += match.Length;
            }

            return position == input.Length && builder.Length > 0 ? builder.ToString() : null;
        }

        private static IEnumerable<TUnit> GetPrefixedUnits(TUnit quantityUnit, TUnit[] baseUnits)
        {
            yield return quantityUnit;

            if (!quantityUnit.IsMetricPrefixAllowed)
            {
                yield break;
            }

            foreach (var prefix in MetricUnitPrefix.Prefixes)
            {
                string abbreviation = $"{prefix.SymbolPrefix}{quantityUnit.Abbreviation}";
                yield return quantityUnit.GetPrefixedUnit(prefix);
            }
        }

        private static TUnit[] GenerateUnits()
        {
            var units = TUnit.GetDeclaredUnits();

            foreach (var unit in units)
            {
                UnitCache.TryAdd(unit.Abbreviation, unit);
            }

            return units.SelectMany(u => GetPrefixedUnits(u, units)).ToArray();
        }

        private static TUnit ParseInternal(string s, IFormatProvider? formatProvider)
        {
            if (!TryParseInternal(s, formatProvider, out var unit))
            {
                throw new ArgumentException($"Unit {s} is not recognized as a valid unit for {typeof(TUnit)}");
            }

            return unit;
        }

        private static TUnit ParseInternal(ReadOnlySpan<char> s, IFormatProvider? formatProvider)
        {
            if (!TryParseInternal(s, formatProvider, out var unit))
            {
                throw new ArgumentException($"Unit {s.ToString()} is not recognized as a valid unit for {typeof(TUnit)}");
            }

            return unit;
        }
    }
}