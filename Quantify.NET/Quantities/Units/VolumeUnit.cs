using Quantify.NET.Attributes;
using Quantify.NET.Extensions.Builders;
using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Parsing;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using static Quantify.NET.Quantities.Units.LengthUnit;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Volume is the quantity that expresses the three-dimensional space occupied by a substance or enclosed by a surface.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record VolumeUnit : ICompositeUnit<None, LengthUnit>, IStaticLengthUnits<CubedUnitBuilder<LengthUnit, VolumeUnit>>
    {
        /// <summary>
        /// The liter unit
        /// </summary>
        [UnitAlias("L")]
        [Prefixable]
        public static VolumeUnit Liter { get; } = new VolumeUnit("l", "liter", new Rational128(1, 1000), true);

        /// <summary>
        /// The cubic centimeter unit
        /// </summary>
        public static VolumeUnit CubicCentimeter { get; } = new VolumeUnit("cc", "cubic centimeter", new Rational128(1, 1000000), false);

        /// <summary>
        /// The metric cup
        /// </summary>
        public static VolumeUnit Cup { get; } = new VolumeUnit("c", "cup", new Rational128(1, 4000), false);

        /// <summary>
        /// The metric tablespoon
        /// </summary>
        public static VolumeUnit Tablespoon { get; } = new VolumeUnit("tbsp", "tablespoon", new Rational128(3, 200000), false);

        /// <summary>
        /// The metric teaspoon
        /// </summary>
        public static VolumeUnit Teaspoon { get; } = new VolumeUnit("tsp", "teaspoon", new Rational128(1, 200000), false);

        /// <summary>
        /// The imperial volume units
        /// </summary>
        [UnitContainer]
        public static ImperialVolumes Imperial { get; } = new ImperialVolumes();

        /// <summary>
        /// The US customary volume units
        /// </summary>
        [UnitContainer]
        public static USCustomaryVolumes USCustomary { get; } = new USCustomaryVolumes();

        /// <inheritdoc />
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Meter { get; } = LengthUnit.Meter;
        /// <inheritdoc />
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Angstrom { get; } = LengthUnit.Angstrom;
        /// <inheritdoc />
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Mile { get; } = LengthUnit.Mile;
        /// <inheritdoc />
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Furlong { get; } = LengthUnit.Furlong;
        /// <inheritdoc />
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Chain { get; } = LengthUnit.Chain;
        /// <inheritdoc />
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Rod { get; } = LengthUnit.Rod;
        /// <inheritdoc />
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Pole { get; } = LengthUnit.Pole;
        /// <inheritdoc />
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Perch { get; } = LengthUnit.Perch;
        /// <inheritdoc />
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Fathom { get; } = LengthUnit.Fathom;
        /// <inheritdoc />
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> League { get; } = LengthUnit.League;
        /// <inheritdoc />
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Yard { get; } = LengthUnit.Yard;
        /// <inheritdoc />
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Foot { get; } = LengthUnit.Foot;
        /// <inheritdoc />
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Hand { get; } = LengthUnit.Hand;
        /// <inheritdoc />
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Inch { get; } = LengthUnit.Inch;
        /// <inheritdoc />
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> NauticalMile { get; } = LengthUnit.NauticalMile;
        /// <inheritdoc />
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Parsec { get; } = LengthUnit.Parsec;
        /// <inheritdoc />
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> LightYear { get; } = LengthUnit.LightYear;
        /// <inheritdoc />
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> AstronomicalUnit { get; } = LengthUnit.AstronomicalUnit;

        /// <inheritdoc />
        public static VolumeUnit SIBaseUnit { get; } = Meter.Cubed;
        /// <inheritdoc />
        public static VolumeUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new Dimensions(length: 3);

        /// <summary>
        /// Creates a new volume unit from the given length unit
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        public static VolumeUnit CreateFrom(LengthUnit length)
        {
            var abbreviation = $"{length.Abbreviation}³";
            return GetOrAdd(
                abbreviation,
                abr => UnitName.Cubic(length).Build(unitName => new VolumeUnit(
                    abr,
                    unitName,
                    length.FactorToBase * length.FactorToBase * length.FactorToBase,
                    false)));
        }



        static ICompositeUnit<None, LengthUnit> ICompositeUnit<None, LengthUnit>.CreateFrom(None _, LengthUnit unit2)
        {
            return CreateFrom(unit2);
        }

        /// <summary>
        /// Tries to get the length component of the volume unit
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        public bool TryGetLengthComponent([NotNullWhen(true)] out LengthUnit? length)
        {
            return TryGetComponents(out None? _, out length);
        }

        bool ICompositeUnit<None, LengthUnit>.TryGetComponents([NotNullWhen(true)] out None? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents(out unit1, out unit2);
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> : ILengthUnits<CubedUnitBuilder<LengthUnit, VolumeUnit>>
        {
            /// <inheritdoc />
            public CubedUnitBuilder<LengthUnit, VolumeUnit> Angstrom => LengthUnit.Angstrom.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CubedUnitBuilder<LengthUnit, VolumeUnit> Mile => LengthUnit.Mile.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CubedUnitBuilder<LengthUnit, VolumeUnit> Furlong => LengthUnit.Furlong.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CubedUnitBuilder<LengthUnit, VolumeUnit> Chain => LengthUnit.Chain.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CubedUnitBuilder<LengthUnit, VolumeUnit> Rod => LengthUnit.Rod.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CubedUnitBuilder<LengthUnit, VolumeUnit> Pole => LengthUnit.Pole.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CubedUnitBuilder<LengthUnit, VolumeUnit> Perch => LengthUnit.Perch.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CubedUnitBuilder<LengthUnit, VolumeUnit> Fathom => LengthUnit.Fathom.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CubedUnitBuilder<LengthUnit, VolumeUnit> League => LengthUnit.League.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CubedUnitBuilder<LengthUnit, VolumeUnit> Yard => LengthUnit.Yard.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CubedUnitBuilder<LengthUnit, VolumeUnit> Foot => LengthUnit.Foot.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CubedUnitBuilder<LengthUnit, VolumeUnit> Hand => LengthUnit.Hand.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CubedUnitBuilder<LengthUnit, VolumeUnit> Inch => LengthUnit.Inch.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CubedUnitBuilder<LengthUnit, VolumeUnit> NauticalMile => LengthUnit.NauticalMile.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CubedUnitBuilder<LengthUnit, VolumeUnit> LightYear => LengthUnit.LightYear.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CubedUnitBuilder<LengthUnit, VolumeUnit> AstronomicalUnit => LengthUnit.AstronomicalUnit.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CubedUnitBuilder<LengthUnit, VolumeUnit> Meter => LengthUnit.Meter.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CubedUnitBuilder<LengthUnit, VolumeUnit> Parsec => LengthUnit.Parsec.GetPrefixedUnit(_prefix);
        }

        /// <summary>
        /// A builder for creating composite volume units
        /// </summary>
        /// <typeparam name="TUnitIn"></typeparam>
        /// <typeparam name="TCompositeUnit"></typeparam>
        public sealed class CompositeVolumeBuilder<TUnitIn, TCompositeUnit> :
            CompositeUnitBuilderBase<CompositeVolumeBuilder<TUnitIn, TCompositeUnit>, TUnitIn, TCompositeUnit>,
            IBaseLengthUnits<CubedUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit>>,
            ICompositeUnitBuilder<CompositeVolumeBuilder<TUnitIn, TCompositeUnit>, TUnitIn, VolumeUnit>,
            IPrefixedUnitBuilder<CompositeVolumeBuilder<TUnitIn, TCompositeUnit>, IPrefixableBaseVolumeUnits<TCompositeUnit>>
            where TCompositeUnit : ICompositeUnit<TUnitIn, LengthUnit>, ICompositeUnit<TUnitIn, VolumeUnit>
        {
            private CompositeVolumeBuilder(TUnitIn precedingUnit) : base(precedingUnit)
            {
            }

            private CompositeVolumeBuilder(MetricUnitPrefix prefix) : base(prefix)
            {
            }

            private CubedUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Create(LengthUnit unit)
            {
                return (CubedUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit>)CubedUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit>.CreateFrom(_precedingUnit, unit.GetPrefixedUnit(_prefix));
            }

            /// <inheritdoc />
            public static implicit operator CompositeVolumeBuilder<TUnitIn, TCompositeUnit>(TUnitIn unit)
            {
                return new CompositeVolumeBuilder<TUnitIn, TCompositeUnit>(unit);
            }

            /// <inheritdoc />
            static IPrefixableBaseVolumeUnits<TCompositeUnit> IPrefixedUnitBuilder<CompositeVolumeBuilder<TUnitIn, TCompositeUnit>, IPrefixableBaseVolumeUnits<TCompositeUnit>>.Create(
                MetricUnitPrefix prefix)
            {
                return new CompositeVolumeBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            /// <inheritdoc />
            public static CompositeVolumeBuilder<TUnitIn, TCompositeUnit> Create(TUnitIn precedingUnit)
            {
                return new CompositeVolumeBuilder<TUnitIn, TCompositeUnit>(precedingUnit);
            }

            /// <inheritdoc/>
            public CubedUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Angstrom => Create(LengthUnit.Angstrom);

            /// <inheritdoc/>
            public CubedUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Mile => Create(LengthUnit.Mile);

            /// <inheritdoc/>
            public CubedUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Furlong => Create(LengthUnit.Furlong);

            /// <inheritdoc/>
            public CubedUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Chain => Create(LengthUnit.Chain);

            /// <inheritdoc/>
            public CubedUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Rod => Create(LengthUnit.Rod);

            /// <inheritdoc/>
            public CubedUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Pole => Create(LengthUnit.Pole);

            /// <inheritdoc/>
            public CubedUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Perch => Create(LengthUnit.Perch);

            /// <inheritdoc/>
            public CubedUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Fathom => Create(LengthUnit.Fathom);

            /// <inheritdoc/>
            public CubedUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> League => Create(LengthUnit.League);

            /// <inheritdoc/>
            public CubedUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Yard => Create(LengthUnit.Yard);

            /// <inheritdoc/>
            public CubedUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Foot => Create(LengthUnit.Foot);

            /// <inheritdoc/>
            public CubedUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Hand => Create(LengthUnit.Hand);

            /// <inheritdoc/>
            public CubedUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Inch => Create(LengthUnit.Inch);

            /// <inheritdoc/>
            public CubedUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> NauticalMile => Create(LengthUnit.NauticalMile);

            /// <inheritdoc/>
            public CubedUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> LightYear => Create(LengthUnit.LightYear);

            /// <inheritdoc/>
            public CubedUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> AstronomicalUnit => Create(LengthUnit.AstronomicalUnit);

            /// <inheritdoc/>
            public CubedUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Meter => Create(LengthUnit.Meter);

            /// <inheritdoc/>
            public CubedUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Parsec => Create(LengthUnit.Parsec);
        }

        public partial interface IPrefixableVolumeUnits<out TCompositeUnit> : IPrefixableLengthUnits<CubedUnitBuilder<LengthUnit, VolumeUnit>>
        {
        }

        /// <summary>
        /// Contains imperial volume units
        /// </summary>
        public sealed record ImperialVolumes
        {
            /// <summary>
            /// The imperial gallon
            /// </summary>
            public VolumeUnit Gallon { get; } = new VolumeUnit("gal", "gallon", new Rational128(454609, 100000000), false);

            /// <summary>
            /// The imperial quart, defined as one-fourth of an imperial gallon
            /// </summary>
            public VolumeUnit Quart { get; } = new VolumeUnit("qt", "quart", new Rational128(454609, 400000000), false);

            /// <summary>
            /// The imperial pint defined as one-eighth of a imperial gallon
            /// </summary>
            public VolumeUnit Pint { get; } = new VolumeUnit("pt", "pint", new Rational128(454609, 800000000), false);

            /// <summary>
            /// The imperial cup
            /// </summary>
            public VolumeUnit Cup { get; } = new VolumeUnit("c (imperial)", "imperial cup", new Rational128(1363827, 8000000000), false);

            /// <summary>
            /// The imperial gill
            /// </summary>
            public VolumeUnit Gill { get; } = new VolumeUnit("gi", "imperial gill", new Rational128(454609, 3200000000), false);

            /// <summary>
            /// The imperial fluid ounce
            /// </summary>
            public VolumeUnit FluidOunce { get; } = new VolumeUnit("fl oz", "imperial fluid ounce", new Rational128(454609, 16000000000), false);

            /// <summary>
            /// The imperial fluid dram
            /// </summary>
            public VolumeUnit FluidDram { get; } = new VolumeUnit("fl dr", "fluid dram", new Rational128(473176473, 128000000000000), false);

            /// <summary>
            /// The imperial tablespoon
            /// </summary>
            public VolumeUnit Tablespoon { get; } = new VolumeUnit("tbsp (imperial)", "imperial tablespoon", new Rational128(454609, 32000000000), false);

            /// <summary>
            /// The imperial teaspoon
            /// </summary>
            public VolumeUnit Teaspoon { get; } = new VolumeUnit("tsp (imperial)", "imperial teaspoon", new Rational128(454609, 128000000000), false);

            /// <summary>
            /// The imperial minim
            /// </summary>
            public VolumeUnit Minim { get; } = new VolumeUnit("min", "imperial minim", new Rational128(454609, 7680000000000), false);

            /// <summary>
            /// The imperial peck
            /// </summary>
            public VolumeUnit Peck { get; } = new VolumeUnit("pk", "imperial peck", new Rational128(220244188543, 25000000000000), false);

            /// <summary>
            /// The imperial bushel
            /// </summary>
            public VolumeUnit Bushel { get; } = new VolumeUnit("bu", "imperial bushel", new Rational128(220244188543, 6250000000000), false);
        }

        /// <summary>
        /// Contains US customary volume units
        /// </summary>
        public sealed record USCustomaryVolumes
        {
            /// <summary>
            /// The US gallon (liquid)
            /// </summary>
            public VolumeUnit LiquidGallon { get; } = new VolumeUnit("US gal (liquid)", "US gallon (liquid)", new Rational128(473176473, 125000000000), false);

            /// <summary>
            /// The US gallon (dry)
            /// </summary>
            public VolumeUnit DryGallon { get; } = new VolumeUnit("US gal (dry)", "US gallon (dry)", new Rational128(220244188543, 50000000000000), false);

            /// <summary>
            /// The US customary quart (liquid), defined as one-fourth of a US gallon (liquid)
            /// </summary>
            public VolumeUnit LiquidQuart { get; } = new VolumeUnit("US qt (liquid)", "US quart (liquid)", new Rational128(473176473, 500000000000), false);

            /// <summary>
            /// The US customary quart (dry)
            /// </summary>
            public VolumeUnit DryQuart { get; } = new VolumeUnit("US qt (dry)", "US quart (dry)", new Rational128(220244188543, 200000000000000), false);

            /// <summary>
            /// The US customary pint (liquid) defined as one-eighth of a US gallon
            /// </summary>
            public VolumeUnit LiquidPint { get; } = new VolumeUnit("US pt (liquid)", "US pint (liquid)", new Rational128(473176473, 1000000000000), false);

            /// <summary>
            /// The US customary pint (dry)
            /// </summary>
            public VolumeUnit DryPint { get; } = new VolumeUnit("US pt (dry)", "US pint (dry)", new Rational128(220244188543, 400000000000000), false);

            /// <summary>
            /// The US customary cup is equal to half of a US liquid pint
            /// </summary>
            public VolumeUnit Cup { get; } = new VolumeUnit("US c", "US cup", new Rational128(473177, 2000000000), false);

            /// <summary>
            /// The legal cup currently used in the United States for nutrition labelling is defined in United States law as 240 ml.
            /// </summary>
            public static VolumeUnit LegalCup { get; } = new VolumeUnit("US c (legal)", "US legal cup", new Rational128(3, 12500), false);

            /// <summary>
            /// The US customary gill, defined as one-fourth of a US liquid pint (4 US fluid ounces) ≈ 118.29411825 mL.
            /// </summary>
            public VolumeUnit Gill { get; } = new VolumeUnit("US gi", "US gill", new Rational128(473176473, 4000000000000), false);

            /// <summary>
            /// The US customary fluid ounce, defined as 1/128 of a US liquid gallon ≈ 29.5735295625 mL.
            /// </summary>
            public VolumeUnit FluidOunce { get; } = new VolumeUnit("US fl oz", "US fluid ounce", new Rational128(473176473, 16000000000000), false);

            /// <summary>
            /// The US fluid dram, historically defined as 1/8 of a US fluid ounce (apothecaries). Approx. 3.5516328125 mL.
            /// </summary>
            public VolumeUnit FluidDram { get; } = new VolumeUnit("US fl dr", "US fluid dram", new Rational128(454609, 128000000000), false);

            /// <summary>
            /// The US customary tablespoon, defined as 3 US teaspoons or 1/16 US cup ≈ 14.78676478125 mL.
            /// </summary>
            public VolumeUnit Tablespoon { get; } = new VolumeUnit("US tbsp", "US tablespoon", new Rational128(473176473, 32000000000000), false);

            /// <summary>
            /// The US customary teaspoon, standard culinary measure ≈ 4.92892159375 mL.
            /// </summary>
            public VolumeUnit Teaspoon { get; } = new VolumeUnit("US tsp", "US teaspoon", new Rational128(157725491, 32000000000000), false);

            /// <summary>
            /// The US minim, defined as 1/60 of a US fluid dram ≈ 0.061611519921875 mL.
            /// </summary>
            public VolumeUnit Minim { get; } = new VolumeUnit("US min", "US minim", new Rational128(157725491, 2560000000000000), false);

            /// <summary>
            /// The US peck (dry), equal to 1/4 US bushel or 8 US dry quarts ≈ 8.80976754172 L.
            /// </summary>
            public VolumeUnit Peck { get; } = new VolumeUnit("US pk", "US peck", new Rational128(220244188543, 25000000000000), false);

            /// <summary>
            /// The US bushel (dry), defined as 2150.42 cubic inches ≈ 35.23907016688 L.
            /// </summary>
            public VolumeUnit Bushel { get; } = new VolumeUnit("US bu", "US bushel", new Rational128(220244188543, 6250000000000), false);

            /// <summary>
            /// The US liquid barrel, defined as 31.5 US gallons ≈ 119.240471196 L.
            /// </summary>
            public VolumeUnit LiquidBarrel { get; } = new VolumeUnit("bbl (liquid)", "barrel (liquid)", new Rational128(29810117799, 250000000000), false);

            /// <summary>
            /// The US oil barrel, defined as 42 US gallons ≈ 158.987294928 L.
            /// </summary>
            public VolumeUnit OilBarrel { get; } = new VolumeUnit("bbl (oil)", "barrel (oil)", new Rational128(9936705933, 62500000000), false);

            /// <summary>
            /// The US dry barrel, historically used for dry commodities ≈ 115.627123584 L.
            /// </summary>
            public VolumeUnit DryBarrel { get; } = new VolumeUnit("bbl (dry)", "barrel (dry)", new Rational128(903336903, 7812500000), false);

            /// <summary>
            /// The US hogshead, commonly 63 US gallons (e.g. for wine) ≈ 238.480942392 L.
            /// </summary>
            public VolumeUnit Hogshead { get; } = new VolumeUnit("hogshead", "hogshead", new Rational128(29810117799, 125000000000), false);
        }
    }

    /// <summary>
    /// Represents a volume unit at specific conditions.
    /// </summary>
    /// <typeparam name="TConditions"></typeparam>
    public record VolumeUnit<TConditions> :
        Unit<VolumeUnit<TConditions>>, IUnitMetadata<VolumeUnit<TConditions>>, IUnitAtConditions
        where TConditions : IUnitConditions<TConditions>
    {
        // One wrapper per base unit instance, so the identity-keyed caches of Unit<TUnit> (e.g. LinearConversions) stay bounded.
        // Must be declared before SIBaseUnit and BaseUnit, which are initialized through it.
        private static readonly ConditionalWeakTable<VolumeUnit, VolumeUnit<TConditions>> WrappersByBaseForm = new ConditionalWeakTable<VolumeUnit, VolumeUnit<TConditions>>();

        // The name of a prefixed unit is based on the prefixed base form, e.g. normal milliliter instead of millinormal liter
        private VolumeUnit(string abbreviation, Rational128 factorToBase, Rational128 offset, VolumeUnit<TConditions> source, int prefixPower, VolumeUnit baseForm)
            : base(abbreviation, $"{TConditions.NamePrefix} {baseForm.Name}", factorToBase, offset, source.IsMetricPrefixAllowed, source, prefixPower)
        {
            BaseForm = baseForm;
            ((IUnit)this).InitializeNameParts(new ConditionsUnitName(TConditions.NamePrefix, baseForm));
        }

        /// <summary>
        /// Creates a new volume unit
        /// </summary>
        private VolumeUnit(VolumeUnit baseForm)
            : base($"{baseForm.Abbreviation}{TConditions.PostFix}", $"{TConditions.NamePrefix} {baseForm.Name}", baseForm.FactorToBase, baseForm.IsMetricPrefixAllowed)
        {
            BaseForm = baseForm;
            ((IUnit)this).InitializeNameParts(new ConditionsUnitName(TConditions.NamePrefix, baseForm));
        }

        /// <inheritdoc/>
        public static VolumeUnit<TConditions> SIBaseUnit { get; } = GetOrCreate(VolumeUnit.SIBaseUnit);

        /// <inheritdoc/>
        public static VolumeUnit<TConditions> BaseUnit { get; } = GetOrCreate(VolumeUnit.BaseUnit);

        /// <inheritdoc/>
        public static Dimensions Dimensions => VolumeUnit.Dimensions;

        /// <summary>
        /// Gets the base form of the volume unit, which is the unit without any specific conditions applied.
        /// </summary>
        public VolumeUnit BaseForm { get; }

        bool IUnitMetadata<VolumeUnit<TConditions>>.OmitValueSeparator { get; init; } = false;

        string IUnitAtConditions.PostFix => TConditions.PostFix;

        string IUnitAtConditions.AsciiPostFix => TConditions.AsciiPostFix;

        static bool IUnitMetadata<VolumeUnit<TConditions>>.TryParseDeclaredUnit(ReadOnlySpan<char> s, IFormatProvider? provider, ParsingOptions options, [MaybeNullWhen(false)] out VolumeUnit<TConditions> result)
        {
            // The units at conditions are abbreviations with a postfix; they have no name of their own to parse.
            if (options.Mode == ParsingOptions.ParseMode.ByName)
            {
                result = null;
                return false;
            }

            return TryParseWithPostFix(s, provider, options, out result);
        }

        /// <summary>
        /// Parses a volume abbreviation followed by the given postfix, e.g. m^3ₙ, ln or µls.
        /// The ASCII postfix is only accepted when <see cref="ParsingOptions.AllowAsciiSubstitution"/> is set.
        /// </summary>
        private static bool TryParseWithPostFix(ReadOnlySpan<char> s, IFormatProvider? provider, ParsingOptions options, [MaybeNullWhen(false)] out VolumeUnit<TConditions> result)
        {
            result = null;

            if (s.IsEmpty || char.IsWhiteSpace(s[^1]))
            {
                return false;
            }

            string postfix = TConditions.PostFix;
            if (!s.EndsWith(postfix, StringComparison.Ordinal))
            {
                postfix = TConditions.AsciiPostFix;
                if (!options.AllowAsciiSubstitution || !s.EndsWith(postfix, StringComparison.Ordinal))
                {
                    return false;
                }
            }

            var baseText = s[..^postfix.Length];
            if (baseText.IsEmpty || char.IsWhiteSpace(baseText[^1]) ||
                !VolumeUnit.TryParse(baseText, provider, options, out var baseForm) ||
                !UnitConditions.IsAbbreviation(baseText, baseForm))
            {
                return false;
            }

            result = GetOrCreate(baseForm);
            return true;
        }

        /// <summary>
        /// Gets the cached <see cref="VolumeUnit{TConditions}"/> for the given base form, creating it on first use.
        /// </summary>
        internal static VolumeUnit<TConditions> GetOrCreate(VolumeUnit baseForm)
        {
            ArgumentNullException.ThrowIfNull(baseForm);

            // A prefixed unit (e.g. ml) is created through its prefix source, so it is the same instance as the prefixed wrapper (e.g. mln)
            if (!ReferenceEquals(baseForm.PrefixSource, baseForm) && baseForm.PrefixPower != 0)
            {
                return GetOrCreate(baseForm.PrefixSource).GetPrefixedUnit(MetricUnitPrefix.Get(baseForm.PrefixPower));
            }

            return WrappersByBaseForm.GetValue(baseForm, static u => new VolumeUnit<TConditions>(u));
        }

        static VolumeUnit<TConditions>[] IUnitMetadata<VolumeUnit<TConditions>>.GetDeclaredUnits()
        {
            return GetDeclaredUnits<VolumeUnit>();
        }

        private static VolumeUnit<TConditions>[] GetDeclaredUnits<T>() where T : IUnitMetadata<VolumeUnit>
        {
            // The (SI) base unit, the cubic meter, is a composite unit and therefore not declared by VolumeUnit itself
            return [.. new[] { SIBaseUnit, BaseUnit }.Concat(T.GetDeclaredUnits().Select(GetOrCreate)).Distinct()];
        }

        /// <inheritdoc/>
        protected override VolumeUnit<TConditions> Create(string abbreviation, string name, Rational128 factorToBase, Rational128 offset, VolumeUnit<TConditions> source, int prefixPower)
        {
            var baseForm = source.BaseForm.GetPrefixedUnit(MetricUnitPrefix.Get(prefixPower));
            return new VolumeUnit<TConditions>(abbreviation, factorToBase, offset, source, prefixPower, baseForm);
        }

        /// <inheritdoc/>
        protected override VolumeUnit<TConditions> Create(string abbreviation, string name, Rational128 factor, Rational128 offset, bool isPrefixAllowed)
        {
            throw new NotSupportedException("Creating a new VolumeUnit<TConditions> with a factor and offset is not supported. Use the Create method with a source unit instead.");
        }

        /// <inheritdoc/>
        protected override VolumeUnit<TConditions> Create(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI)
        {
            throw new NotSupportedException("Creating a new VolumeUnit<TConditions> with conversion functions is not supported. Use the Create method with a source unit instead.");
        }
    }

    /// <summary>
    /// Extension methods for <see cref="VolumeUnit"/>
    /// </summary>
    public static class VolumeUnitExtensions
    {
        /// <summary>
        /// Gets the <see cref="VolumeUnit{TConditions}"/> of the <see cref="VolumeUnit"/> at the specified <typeparamref name="TConditions"/>.
        /// </summary>
        public static VolumeUnit<TConditions> AtConditions<TConditions>(this VolumeUnit unit) where TConditions : IUnitConditions<TConditions>
        {
            return VolumeUnit<TConditions>.GetOrCreate(unit);
        }

        /// <summary>
        /// Interprets the <see cref="VolumeUnit"/> as a volume unit at normal conditions (0 °C and 1 atm), e.g. the normal cubic meter (m³ₙ).
        /// </summary>
        public static VolumeUnit<NormalConditions> Normal(this VolumeUnit unit)
        {
            return VolumeUnit<NormalConditions>.GetOrCreate(unit);
        }

        /// <summary>
        /// Interprets the <see cref="VolumeUnit"/> as a volume unit at standard conditions (20 °C and 1 atm), e.g. the standard cubic meter (m³ₛ).
        /// </summary>
        public static VolumeUnit<StandardConditions> Standard(this VolumeUnit unit)
        {
            return VolumeUnit<StandardConditions>.GetOrCreate(unit);
        }
    }

    /// <summary>
    /// Normal conditions are defined as a temperature of 0°C (273.15 K) and a pressure of 1 atm (101.325 kPa).
    /// </summary>
    public readonly struct NormalConditions : IUnitConditions<NormalConditions>
    {
        /// <inheritdoc/>
        public static Temperature<Rational128> Temperature { get; } = ((Rational128)0d).DegreesCelsius;
        /// <inheritdoc/>
        public static Pressure<Rational128> Pressure { get; } = ((Rational128)1d).Atmosphere;
        /// <inheritdoc/>
        public static string PostFix { get; } = "ₙ";
        /// <inheritdoc/>
        public static string AsciiPostFix { get; } = "n";
        /// <inheritdoc/>
        public static string NamePrefix { get; } = "normal";
    }

    /// <summary>
    /// Standard conditions are defined as a temperature of 20°C (293.15 K) and a pressure of 1 atm (101.325 kPa).
    /// </summary>
    public readonly struct StandardConditions : IUnitConditions<StandardConditions>
    {
        /// <inheritdoc/>
        public static Temperature<Rational128> Temperature { get; } =((Rational128)20d).DegreesCelsius;
        /// <inheritdoc/>
        public static Pressure<Rational128> Pressure { get; } = ((Rational128)1d).Atmosphere;
        /// <inheritdoc/>
        public static string PostFix { get; } = "ₛ";
        /// <inheritdoc/>
        public static string AsciiPostFix { get; } = "s";
        /// <inheritdoc/>
        public static string NamePrefix { get; } = "standard";
    }

    /// <summary>
    /// A unit at reference conditions, of which the abbreviation contains the postfix of the conditions, e.g. m³ₙ.
    /// </summary>
    internal interface IUnitAtConditions : IUnit
    {
        /// <inheritdoc cref="IUnitConditions{TSelf}.PostFix"/>
        string PostFix { get; }

        /// <inheritdoc cref="IUnitConditions{TSelf}.AsciiPostFix"/>
        string AsciiPostFix { get; }
    }

    internal static class UnitConditions
    {
        /// <summary>
        /// Determines whether the text from which the unit was parsed is an abbreviation (e.g. l, ul or m^3) rather than a name (e.g. liter),
        /// as a postfix is only accepted after an abbreviation: liters is not a standard liter.
        /// </summary>
        public static bool IsAbbreviation(ReadOnlySpan<char> text, IUnit unit)
        {
            if (text.IsEmpty || char.IsWhiteSpace(text[0]) || char.IsWhiteSpace(text[^1]) || text.Equals(unit.Name, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            foreach (var c in text)
            {
                if (!char.IsLetter(c))
                {
                    // A composite or ASCII notation, e.g. m^3 or m³/h
                    return true;
                }
            }

            var abbreviation = unit.Abbreviation.AsSpan();
            return text.SequenceEqual(abbreviation)
                || (text[0] == 'u' && abbreviation.StartsWith(MetricUnitPrefix.Micro.SymbolPrefix, StringComparison.Ordinal) && text[1..].SequenceEqual(abbreviation[MetricUnitPrefix.Micro.SymbolPrefix.Length..]));
        }

        /// <summary>
        /// Gets the ratio of the volume of an (ideal) gas at <typeparamref name="TTo"/> to its volume at <typeparamref name="TFrom"/>,
        /// following from the ideal gas law: V₂ = V₁ · (p₁ / p₂) · (T₂ / T₁).
        /// </summary>
        public static Rational128 GetGasVolumeRatio<TFrom, TTo>()
            where TFrom : IUnitConditions<TFrom>
            where TTo : IUnitConditions<TTo>
        {
            return TFrom.Pressure.ConvertToBaseUnit().Value / TTo.Pressure.ConvertToBaseUnit().Value
                * TTo.Temperature.ConvertTo(TemperatureUnit.Kelvin).Value / TFrom.Temperature.ConvertTo(TemperatureUnit.Kelvin).Value;
        }

        /// <summary>
        /// Gets the gas volume ratio, based on the ideal-gas law, using the requested numeric type. Rational types use a high-precision intermediate;
        /// other types use the existing double-precision calculation.
        /// </summary>
        public static TValue GetGasVolumeRatio<TValue, TFrom, TTo>()
            where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
            where TFrom : IUnitConditions<TFrom>
            where TTo : IUnitConditions<TTo>
        {
            return TValue.CreateChecked(GetGasVolumeRatio<TFrom, TTo>());
        }
    }

    /// <summary>
    /// Represents a unit condition for volume units, allowing for the specification of temperature and pressure conditions.
    /// </summary>
    /// <typeparam name="TSelf"></typeparam>
    public interface IUnitConditions<TSelf> where TSelf : IUnitConditions<TSelf>
    {
        /// <summary>
        /// The temperature condition associated with the unit condition.
        /// </summary>
        static abstract Temperature<Rational128> Temperature { get; }

        /// <summary>
        /// The pressure condition associated with the unit condition.
        /// </summary>
        static abstract Pressure<Rational128> Pressure { get; }

        /// <summary>
        /// The abbreviation postfix associated with the unit condition, used for distinguishing units under different conditions, e.g. ₙ.
        /// </summary>
        static abstract string PostFix { get; }

        /// <summary>
        /// The plain ASCII alternative of the <see cref="PostFix"/>, e.g. n, used by the ASCII (<c>a</c>) format and accepted when parsing.
        /// </summary>
        /// <remarks>
        /// A unit written with the ASCII postfix can clash with a unit of another quantity (e.g. cs is both the standard cup and the centisecond).
        /// Parsing it as a unit of the specific type (e.g. <see cref="VolumeUnit{TConditions}"/>) is unambiguous, whereas parsing it as a unit of any quantity
        /// (e.g. <see cref="Base.Unit.TryParse(string, IFormatProvider?, Parsing.ParsingOptions?, out IUnit?)"/>) is resolved by the
        /// <see cref="Parsing.ParsingOptions.AmbiguousUnitResolver"/>, e.g. <see cref="Parsing.AmbiguousUnitResolver.Strict"/> throws an <see cref="Exceptions.AmbiguousUnitException"/>.
        /// </remarks>
        static abstract string AsciiPostFix { get; }

        /// <summary>
        /// The prefix for the unit name associated with the unit condition, used for distinguishing units under different conditions, e.g. "normal" or "standard".
        /// </summary>
        static abstract string NamePrefix { get; }
    }
}
