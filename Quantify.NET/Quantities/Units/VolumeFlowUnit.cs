using System.Diagnostics.CodeAnalysis;
using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Parsing;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using CompositeVolumeFlowUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.VolumeUnit,
    Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.VolumeUnit,
        Quantify.NET.Quantities.Units.VolumeFlowUnit>>;

using CompositeVolumeFlowUnitFromBaseUnitsBuilder = Quantify.NET.Quantities.Units.Base.Composition.CubedUnitBuilder<
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.TimeUnit,
        Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
            Quantify.NET.Quantities.Units.LengthUnit,
                        Quantify.NET.Quantities.Units.VolumeFlowUnit>>>;
using System.Collections.Generic;
using System.Buffers;
using System.Globalization;
namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Volume flow is the movement of a volume per unit of time.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record VolumeFlowUnit : ICompositeUnit<VolumeUnit, TimeUnit>, VolumeUnit.IStaticVolumeUnits<CompositeVolumeFlowUnitBuilder>,
        ICompositeUnit<LengthUnit, TimeUnit>, LengthUnit.IStaticLengthUnits<CompositeVolumeFlowUnitFromBaseUnitsBuilder>

    {
        /// <inheritdoc />
        public static CompositeVolumeFlowUnitBuilder Liter { get; } = VolumeUnit.Liter;
        /// <inheritdoc />
        public static CompositeVolumeFlowUnitBuilder CubicCentimeter { get; } = VolumeUnit.CubicCentimeter;
        /// <inheritdoc />
        public static CompositeVolumeFlowUnitBuilder Cup { get; } = VolumeUnit.Cup;
        /// <inheritdoc />
        public static CompositeVolumeFlowUnitBuilder Tablespoon { get; } = VolumeUnit.Tablespoon;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitBuilder Teaspoon { get; } = VolumeUnit.Teaspoon;


        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Meter { get; } = LengthUnit.Meter;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Parsec { get; } = LengthUnit.Parsec;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Angstrom { get; } = LengthUnit.Angstrom;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Mile { get; } = LengthUnit.Mile;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Furlong { get; } = LengthUnit.Furlong;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Chain { get; } = LengthUnit.Chain;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Rod { get; } = LengthUnit.Rod;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Pole { get; } = LengthUnit.Pole;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Perch { get; } = LengthUnit.Perch;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Fathom { get; } = LengthUnit.Fathom;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder League { get; } = LengthUnit.League;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Yard { get; } = LengthUnit.Yard;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Foot { get; } = LengthUnit.Foot;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Hand { get; } = LengthUnit.Hand;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Inch { get; } = LengthUnit.Inch;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder NauticalMile { get; } = LengthUnit.NauticalMile;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder LightYear { get; } = LengthUnit.LightYear;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder AstronomicalUnit { get; } = LengthUnit.AstronomicalUnit;

        static ICompositeUnit<VolumeUnit, TimeUnit> ICompositeUnit<VolumeUnit, TimeUnit>.CreateFrom(VolumeUnit unit1, TimeUnit unit2)
        {
            if (unit1.TryGetLengthComponent(out var length))
            {
                return CreateFrom(length, unit2);
            }

            return CreateFrom(unit1, unit2);
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out LengthUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<LengthUnit, TimeUnit>(out unit1, out unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out VolumeUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<VolumeUnit, TimeUnit>(out unit1, out unit2);
        }

        /// <inheritdoc />
        public static VolumeFlowUnit SIBaseUnit { get; } = Meter.Cubed.Per.Second;
        /// <inheritdoc />
        public static VolumeFlowUnit BaseUnit { get; } = Liter.Per.Second;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: 3, time: -1);

        /// <summary>
        /// Creates a new instance of <see cref="VolumeFlowUnit"/> from the given mass and time units.
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <returns></returns>
        public static VolumeFlowUnit CreateFrom(VolumeUnit unit1, TimeUnit unit2)
        {
            return GetOrAddComposite(unit1, unit2, static (u1, u2) =>
            {
                var abbreviation = $"{u1.Abbreviation}·{u2.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation, abr => UnitName.Of(u1).Per(u2).Build(unitName => new VolumeFlowUnit(abr, unitName, u1.FactorToBase / u2.FactorToBase, false)));
            });
        }

        /// <summary>
        /// Creates a new <see cref="VolumeFlowUnit"/> composed from a <see cref="LengthUnit"/> (cubed) and a <see cref="TimeUnit"/>.
        /// </summary>
        /// <param name="unit1">The length unit whose cubic form defines the volume component (e.g. meter).</param>
        /// <param name="unit2">The time unit that forms the per-time denominator (e.g. second).</param>
        /// <returns>A cached or newly created <see cref="VolumeFlowUnit"/> representing cubic <paramref name="unit1"/> per <paramref name="unit2"/>.</returns>
        public static VolumeFlowUnit CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return GetOrAddComposite(unit1, unit2, static (u1, u2) =>
            {
                var abbreviation = $"{u1.Abbreviation}³·{u2.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation, abr => UnitName.Cubic(u1).Per(u2).Build(unitName => new VolumeFlowUnit(
                    abr,
                    unitName,
                    u1.FactorToBase * u1.FactorToBase * u1.FactorToBase / u2.FactorToBase,
                    false)));
            });
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            VolumeUnit.IBaseVolumeUnits<CompositeVolumeFlowUnitBuilder>,
            LengthUnit.IBaseLengthUnits<CompositeVolumeFlowUnitFromBaseUnitsBuilder>
        {
            /// <inheritdoc />
            public CompositeVolumeFlowUnitBuilder CubicCentimeter => VolumeUnit.CubicCentimeter.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitBuilder Cup => VolumeUnit.Cup.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitBuilder Tablespoon => VolumeUnit.Tablespoon.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitBuilder Teaspoon => VolumeUnit.Teaspoon.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitBuilder Liter => VolumeUnit.Liter.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Meter => LengthUnit.Meter.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Parsec => LengthUnit.Parsec.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Angstrom => LengthUnit.Angstrom.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Mile => LengthUnit.Mile.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Furlong => LengthUnit.Furlong.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Chain => LengthUnit.Chain.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Rod => LengthUnit.Rod.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Pole => LengthUnit.Pole.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Perch => LengthUnit.Perch.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Fathom => LengthUnit.Fathom.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder League => LengthUnit.League.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Yard => LengthUnit.Yard.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Foot => LengthUnit.Foot.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Hand => LengthUnit.Hand.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Inch => LengthUnit.Inch.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder NauticalMile => LengthUnit.NauticalMile.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder LightYear => LengthUnit.LightYear.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder AstronomicalUnit => LengthUnit.AstronomicalUnit.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableVolumeFlowUnits<out TCompositeUnit> :
            VolumeUnit.IPrefixableBaseVolumeUnits<CompositeVolumeFlowUnitBuilder>,
            LengthUnit.IPrefixableBaseLengthUnits<CompositeVolumeFlowUnitFromBaseUnitsBuilder>
        {

        }
    }

    /// <summary>
    /// Represents a volume flow unit at specific conditions, e.g. the normal cubic meter per hour (m³ₙ·h⁻¹).
    /// </summary>
    /// <typeparam name="TConditions">The conditions at which the volume is specified.</typeparam>
    public record VolumeFlowUnit<TConditions> :
        Unit<VolumeFlowUnit<TConditions>>, IUnitMetadata<VolumeFlowUnit<TConditions>>, IUnitAtConditions
        where TConditions : IUnitConditions<TConditions>
    {
        // One wrapper per base unit instance, so the identity-keyed caches of Unit<TUnit> (e.g. LinearConversions) stay bounded.
        // Must be declared before SIBaseUnit and BaseUnit, which are initialized through it.
        private static readonly ConditionalWeakTable<VolumeFlowUnit, VolumeFlowUnit<TConditions>> WrappersByBaseForm = new ConditionalWeakTable<VolumeFlowUnit, VolumeFlowUnit<TConditions>>();

        private VolumeFlowUnit(string abbreviation, string name, Rational128 factorToBase, VolumeFlowUnit<TConditions> source, int prefixPower, VolumeFlowUnit baseForm)
            : base(abbreviation, name, factorToBase, Rational128.Zero, source.IsMetricPrefixAllowed, source, prefixPower)
        {
            BaseForm = baseForm;
        }

        private VolumeFlowUnit(string abbreviation, string name, Rational128 factorToBase, VolumeFlowUnit baseForm)
            : base(abbreviation, name, factorToBase, Rational128.Zero, baseForm.IsMetricPrefixAllowed)
        {
            BaseForm = baseForm;
        }

        /// <inheritdoc/>
        public static VolumeFlowUnit<TConditions> SIBaseUnit { get; } = GetOrCreate(VolumeFlowUnit.SIBaseUnit);

        /// <inheritdoc/>
        public static VolumeFlowUnit<TConditions> BaseUnit { get; } = GetOrCreate(VolumeFlowUnit.BaseUnit);

        /// <inheritdoc/>
        public static Dimensions Dimensions => VolumeFlowUnit.Dimensions;

        /// <summary>
        /// Gets the base form of the volume flow unit, which is the unit without any specific conditions applied.
        /// </summary>
        public VolumeFlowUnit BaseForm { get; }

        bool IUnitMetadata<VolumeFlowUnit<TConditions>>.OmitValueSeparator { get; init; } = false;

        string IUnitAtConditions.PostFix => TConditions.PostFix;

        string IUnitAtConditions.AsciiPostFix => TConditions.AsciiPostFix;

        static bool IUnitMetadata<VolumeFlowUnit<TConditions>>.TryParseDeclaredUnit(ReadOnlySpan<char> s, IFormatProvider? provider, ParsingOptions options, [MaybeNullWhen(false)] out VolumeFlowUnit<TConditions> result)
        {
            var compareInfo = (provider as CultureInfo ?? CultureInfo.CurrentCulture).CompareInfo;
            var matchAbbreviation = options.Accepts(ParsingOptions.ParseMode.ByAbbreviation);
            var matchName = options.Accepts(ParsingOptions.ParseMode.ByName);
            foreach (var namedUnit in GetNamedUnits())
            {
                if ((matchAbbreviation && compareInfo.Compare(s, namedUnit.Abbreviation.AsSpan(), CompareOptions.None) == 0) ||
                    (matchName && compareInfo.Compare(s, namedUnit.Name.AsSpan(), CompareOptions.None) == 0))
                {
                    result = namedUnit;
                    return true;
                }
            }

            // The composed units at conditions are abbreviations with a postfix; they have no name of their own to parse.
            if (!matchAbbreviation)
            {
                result = null;
                return false;
            }

            return TryParseWithPostFix(s, provider, options, out result);
        }

        // Units with their own abbreviation that only exist at specific conditions, e.g. sccm at normal conditions
        private static VolumeFlowUnit<TConditions>[] GetNamedUnits()
        {
            if (typeof(TConditions) == typeof(NormalConditions))
            {
                return (VolumeFlowUnit<TConditions>[])(object)NormalVolumeFlowUnits.Units;
            }

            return [];
        }

        /// <summary>
        /// Creates (or gets) a volume flow unit at <typeparamref name="TConditions"/> with its own abbreviation and name,
        /// e.g. sccm, which converts like (and is decomposed into) the given volume and time unit.
        /// </summary>
        /// <param name="abbreviation">The abbreviation of the unit, e.g. <c>sccm</c>.</param>
        /// <param name="name">The (English) name of the unit.</param>
        /// <param name="key">The stable key used to localize the name, see <see cref="SimpleUnitName.Key"/>.</param>
        /// <param name="volumeUnit">The volume unit of which the unit is composed.</param>
        /// <param name="timeUnit">The time unit of which the unit is composed.</param>
        internal static VolumeFlowUnit<TConditions> CreateNamed(string abbreviation, string name, string key, VolumeUnit volumeUnit, TimeUnit timeUnit)
        {
            var composite = CreateFrom(volumeUnit, timeUnit);
            return GetOrAdd(abbreviation, abr =>
            {
                var unit = new VolumeFlowUnit<TConditions>(abr, name, composite.FactorToBase, composite.BaseForm);
                ((IUnit)unit).InitializeNameParts(new SimpleUnitName(key, name));
                return unit;
            });
        }

        private static readonly SearchValues<char> Separators = SearchValues.Create(['/', '·', '.', '*', '×']);

        /// <summary>
        /// Parses a volume flow with the given postfix after its volume component, e.g. m³ₙ/h or m^3n.h^-1.
        /// </summary>
        internal static bool TryParseWithPostFix(ReadOnlySpan<char> s, IFormatProvider? provider, ParsingOptions options, [MaybeNullWhen(false)] out VolumeFlowUnit<TConditions> result)
        {
            var index = s.IndexOfAny(Separators);
            if (index < 0 || index == 0 || index == s.Length - 1)
            {
                result = null;
                return false;
            }

            if (VolumeUnit<TConditions>.TryParse(s[..index], provider, options, out var volumeUnit))
            {
                var baseForm = volumeUnit.BaseForm.Abbreviation;
                var abbreviation = $"{baseForm}{s[index..]}";

                if (TryParseFromBaseForm(abbreviation, provider, options, out result))
                {
                    return true;
                }

                return false;
            }

            result = null;
            return false;
        }

        private static bool TryParseFromBaseForm(ReadOnlySpan<char> s, IFormatProvider? provider, ParsingOptions options, [MaybeNullWhen(false)] out VolumeFlowUnit<TConditions> result)
        {
            if (VolumeFlowUnit.TryParse(s, provider, options, out var baseForm) && UnitConditions.IsAbbreviation(s, baseForm))
            {
                var source = !ReferenceEquals(baseForm.PrefixSource, baseForm) && baseForm.PrefixPower != 0 ? baseForm.PrefixSource : baseForm;
                if (TryGetVolumeAndTimeComponents(source, out _, out _, options, provider))
                {
                    result = GetOrCreate(baseForm);
                    return true;
                }
            }

            result = null;
            return false;
        }

        /// <summary>
        /// Creates the volume flow unit at <typeparamref name="TConditions"/> composed of a volume and a time unit, e.g. m³ₙ·h⁻¹.
        /// </summary>
        public static VolumeFlowUnit<TConditions> CreateFrom(VolumeUnit<TConditions> volumeUnit, TimeUnit timeUnit)
        {
            return GetOrAddComposite(volumeUnit, timeUnit, static (u1, u2) =>
            {
                var baseForm = VolumeFlowUnit.CreateFrom(u1.BaseForm, u2);
                var abbreviation = $"{u1.Abbreviation}·{u2.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation, abr => UnitName.Of(u1).Per(u2).Build(unitName =>
                new VolumeFlowUnit<TConditions>(abr, unitName, u1.FactorToBase / u2.FactorToBase, baseForm)));
            });
        }

        /// <summary>
        /// Creates the volume flow unit at <typeparamref name="TConditions"/> composed of a volume and a time unit, e.g. m³ₙ·h⁻¹.
        /// </summary>
        public static VolumeFlowUnit<TConditions> CreateFrom(VolumeUnit volumeUnit, TimeUnit timeUnit)
        {
            // Composed of the volume at conditions, so the name (and its localization) includes the conditions, e.g. normal liter per minute
            return CreateFrom(volumeUnit.AtConditions<TConditions>(), timeUnit);
        }

        /// <summary>
        /// Tries to get the volume and time units of which this volume flow unit is composed.
        /// </summary>
        public bool TryGetComponents([NotNullWhen(true)] out VolumeUnit<TConditions>? volumeUnit, [NotNullWhen(true)] out TimeUnit? timeUnit)
        {
            if (TryGetVolumeAndTimeComponents(BaseForm, out VolumeUnit? volume, out timeUnit))
            {
                volumeUnit = VolumeUnit<TConditions>.GetOrCreate(volume.Simplify());
                return true;
            }

            volumeUnit = null;
            return false;
        }

        // A volume flow composed of a cubed length (e.g. m³·s⁻¹) cannot be decomposed into a volume and time unit directly,
        // as the volume component is itself a composite unit, so it is decomposed into its length and time units instead.
        private static bool TryGetVolumeAndTimeComponents(VolumeFlowUnit baseForm, [NotNullWhen(true)] out VolumeUnit? volumeUnit, [NotNullWhen(true)] out TimeUnit? timeUnit, ParsingOptions? options = null, IFormatProvider? provider = null)
        {
            if (baseForm.TryGetComponents(out volumeUnit, out timeUnit))
            {
                return true;
            }

            if (baseForm.TryGetComponents(out LengthUnit? lengthUnit, out timeUnit))
            {
                volumeUnit = VolumeUnit.CreateFrom(lengthUnit);
                return true;
            }

            return TryGetComponentsFromAbbreviation(baseForm, options ?? ParsingOptions.Default, provider ?? CultureInfo.InvariantCulture, out volumeUnit, out timeUnit);
        }

        // The component regex does not support every declared abbreviation (for example, US gal (liquid)).
        // Use the same component parsers as the generated composite parser as a fallback, and verify the conversion
        // before accepting the components so an ambiguous interpretation cannot change the unit's value.
        private static bool TryGetComponentsFromAbbreviation(VolumeFlowUnit baseForm, ParsingOptions options, IFormatProvider? provider, [NotNullWhen(true)] out VolumeUnit? volumeUnit, [NotNullWhen(true)] out TimeUnit? timeUnit)
        {
            volumeUnit = null;
            timeUnit = null;

            var abbreviation = baseForm.Abbreviation.AsSpan();
            Span<Range> parts = stackalloc Range[3];
            var partCount = abbreviation.SplitAny(parts, Constants.GetCompositionCharacters(options.AllowAsciiSubstitution));
            if (partCount != 2)
            {
                return false;
            }

            var volumeText = abbreviation[parts[0]];
            var timeText = abbreviation[parts[1]];
            var powerCharacters = Constants.GetPowerCharacters(options.AllowAsciiSubstitution);

            if ((VolumeUnit.TryParseCompositeComponent(volumeText.TrimEnd(powerCharacters), provider, options, out volumeUnit) ||
                 VolumeUnit.TryParseCompositeComponent(volumeText, provider, options, out volumeUnit)) &&
                (TimeUnit.TryParseCompositeComponent(timeText.TrimEnd(powerCharacters), provider, options, out timeUnit) ||
                 TimeUnit.TryParseCompositeComponent(timeText, provider, options, out timeUnit)) &&
                ArithmeticHelper.HasSameConversion(baseForm, VolumeFlowUnit.CreateFrom(volumeUnit, timeUnit)))
            {
                return true;
            }

            volumeUnit = null;
            timeUnit = null;

            if ((LengthUnit.TryParseCompositeComponent(volumeText.TrimEnd(powerCharacters), provider, options, out var lengthUnit) ||
                 LengthUnit.TryParseCompositeComponent(volumeText, provider, options, out lengthUnit)) &&
                (TimeUnit.TryParseCompositeComponent(timeText.TrimEnd(powerCharacters), provider, options, out timeUnit) ||
                 TimeUnit.TryParseCompositeComponent(timeText, provider, options, out timeUnit)) &&
                ArithmeticHelper.HasSameConversion(baseForm, VolumeFlowUnit.CreateFrom(lengthUnit, timeUnit)))
            {
                volumeUnit = VolumeUnit.CreateFrom(lengthUnit);
                return true;
            }

            volumeUnit = null;
            timeUnit = null;
            return false;
        }

        /// <summary>
        /// Gets the cached <see cref="VolumeFlowUnit{TConditions}"/> for the given base form, creating it on first use.
        /// </summary>
        internal static VolumeFlowUnit<TConditions> GetOrCreate(VolumeFlowUnit baseForm)
        {
            ArgumentNullException.ThrowIfNull(baseForm);

            if (!ReferenceEquals(baseForm.PrefixSource, baseForm) && baseForm.PrefixPower != 0)
            {
                return GetOrCreate(baseForm.PrefixSource).GetPrefixedUnit(MetricUnitPrefix.Get(baseForm.PrefixPower));
            }

            return WrappersByBaseForm.GetValue(baseForm, static u => CreateFrom(u));
        }

        private static VolumeFlowUnit<TConditions> CreateFrom(VolumeFlowUnit baseForm)
        {
            if (TryGetVolumeAndTimeComponents(baseForm, out VolumeUnit? volume, out TimeUnit? time))
            {
                var volumeAtConditions = VolumeUnit<TConditions>.GetOrCreate(volume);
                return CreateFrom(volumeAtConditions, time);
            }

            throw new InvalidOperationException($"Cannot create a {nameof(VolumeFlowUnit<>)} from the base form {baseForm} because it is not composed of a volume and time unit.");
        }


        static VolumeFlowUnit<TConditions>[] IUnitMetadata<VolumeFlowUnit<TConditions>>.GetDeclaredUnits()
        {
            return GetDeclaredUnits<VolumeFlowUnit>();
        }

        private static VolumeFlowUnit<TConditions>[] GetDeclaredUnits<T>() where T : IUnitMetadata<VolumeFlowUnit>
        {
            HashSet<VolumeFlowUnit> units = new HashSet<VolumeFlowUnit>();

            foreach (var lengthUnit in QuantityHelper.GetDeclaredUnits<LengthUnit>())
            {
                foreach (var timeUnit in QuantityHelper.GetDeclaredUnits<TimeUnit>())
                {
                    var unit = VolumeFlowUnit.CreateFrom(lengthUnit, timeUnit);
                    units.Add(unit);
                }
            }

            return [.. T.GetDeclaredUnits().Concat(units).Select(GetOrCreate).Concat(GetNamedUnits()).Distinct()];
        }

        /// <inheritdoc/>
        protected override VolumeFlowUnit<TConditions> Create(string abbreviation, string name, Rational128 factorToBase, Rational128 offset, VolumeFlowUnit<TConditions> source, int prefixPower)
        {
            var baseForm = source.BaseForm.GetPrefixedUnit(MetricUnitPrefix.Get(prefixPower));
            return new VolumeFlowUnit<TConditions>(abbreviation, name, factorToBase, source, prefixPower, baseForm);
        }

        /// <inheritdoc/>
        protected override VolumeFlowUnit<TConditions> Create(string abbreviation, string name, Rational128 factor, Rational128 offset, bool isPrefixAllowed)
        {
            // Only an alias, which converts like this unit, can be created as it shares the base form of this unit
            if (!factor.Equals(FactorToBase) || !Rational128.IsZero(offset))
            {
                throw new NotSupportedException("Creating a new VolumeFlowUnit<TConditions> is not supported. Use the VolumeFlowUnit.AtConditions<TConditions>() method to create a new instance.");
            }

            return new VolumeFlowUnit<TConditions>(abbreviation, name, factor, BaseForm);
        }

        /// <inheritdoc/>
        protected override VolumeFlowUnit<TConditions> Create(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI)
        {
            throw new NotSupportedException("Creating a new VolumeFlowUnit<TConditions> is not supported. Use the VolumeFlowUnit.AtConditions<TConditions>() method to create a new instance.");
        }
    }

    /// <summary>
    /// Named volume flow units at normal conditions (0 °C and 1 atm), as commonly used for mass flow controllers (SEMI E12).
    /// Although their names say "standard", their reference conditions are the <see cref="NormalConditions"/>.
    /// </summary>
    public static class NormalVolumeFlowUnits
    {
        /// <summary>
        /// Standard cubic centimeter per minute (sccm) is the flow of one cubic centimeter of gas per minute at normal conditions (0 °C and 1 atm), equal to ccₙ·m⁻¹.
        /// </summary>
        public static VolumeFlowUnit<NormalConditions> SCCM { get; } = VolumeFlowUnit<NormalConditions>.CreateNamed("sccm", "standard cubic centimeter per minute", "NormalVolumeFlowUnits.SCCM", VolumeUnit.CubicCentimeter, TimeUnit.Minute);

        /// <summary>
        /// Standard liter per minute (slpm) is the flow of one liter of gas per minute at normal conditions (0 °C and 1 atm), equal to lₙ·m⁻¹.
        /// </summary>
        public static VolumeFlowUnit<NormalConditions> SLPM { get; } = VolumeFlowUnit<NormalConditions>.CreateNamed("slpm", "standard liter per minute", "NormalVolumeFlowUnits.SLPM", VolumeUnit.Liter, TimeUnit.Minute);

        /// <summary>
        /// Standard liter per minute (slm), an alias of <see cref="SLPM"/>.
        /// </summary>
        public static VolumeFlowUnit<NormalConditions> SLM { get; } = SLPM.GetAlias("slm");

        internal static VolumeFlowUnit<NormalConditions>[] Units { get; } = [SCCM, SLPM, SLM];
    }

    /// <summary>
    /// Extension methods for <see cref="VolumeFlowUnit"/>
    /// </summary>
    public static class VolumeFlowUnitExtensions
    {
        /// <summary>
        /// Gets the <see cref="VolumeFlowUnit{TConditions}"/> of the <see cref="VolumeFlowUnit"/> at the specified <typeparamref name="TConditions"/>.
        /// </summary>
        public static VolumeFlowUnit<TConditions> AtConditions<TConditions>(this VolumeFlowUnit unit) where TConditions : IUnitConditions<TConditions>
        {
            return VolumeFlowUnit<TConditions>.GetOrCreate(unit);
        }

        /// <summary>
        /// Interprets the <see cref="VolumeFlowUnit"/> as a volume flow unit at normal conditions (0 °C and 1 atm), e.g. the normal cubic meter per hour.
        /// </summary>
        public static VolumeFlowUnit<NormalConditions> Normal(this VolumeFlowUnit unit)
        {
            return VolumeFlowUnit<NormalConditions>.GetOrCreate(unit);
        }

        /// <summary>
        /// Interprets the <see cref="VolumeFlowUnit"/> as a volume flow unit at standard conditions (20 °C and 1 atm), e.g. the standard cubic meter per hour.
        /// </summary>
        public static VolumeFlowUnit<StandardConditions> Standard(this VolumeFlowUnit unit)
        {
            return VolumeFlowUnit<StandardConditions>.GetOrCreate(unit);
        }
    }
}