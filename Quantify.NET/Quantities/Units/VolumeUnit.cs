using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using static Quantify.NET.Quantities.Units.LengthUnit;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Volume is the quantity that expresses the three-dimensional space occupied by a substance or enclosed by a surface.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record VolumeUnit : ICompositeUnit<None, LengthUnit>, IStaticLengthUnits<CubedUnitBuilder<LengthUnit, VolumeUnit>>
    {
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
                abr => new VolumeUnit(
                    abr,
                    $"cubic {length.Name}",
                    length.FactorToBase * length.FactorToBase * length.FactorToBase,
                    false));
        }

        /// <summary>
        /// The liter unit
        /// </summary>
        [UnitAlias("L")]
        [Prefixable]
        public static VolumeUnit Liter { get; } = new VolumeUnit("l", "liter", 1E-3, true);

        /// <summary>
        /// The cubic centimeter unit
        /// </summary>
        public static VolumeUnit CubicCentimeter { get; } = new VolumeUnit("cc", "cubic centimeter", 1E-6, true);

        /// <summary>
        /// The imperial gallon
        /// </summary>
        public static VolumeUnit ImperialGallon { get; } = new VolumeUnit("gal", "gallon", 0.00454609, false);

        /// <summary>
        /// The US gallon (liquid)
        /// </summary>
        public static VolumeUnit USLiquidGallon { get; } = new VolumeUnit("gal (liquid)", "US gallon (liquid)", 0.003785411784, false);

        /// <summary>
        /// The US gallon (dry)
        /// </summary>
        public static VolumeUnit USDryGallon { get; } = new VolumeUnit("gal (dry)", "US gallon (dry)", 0.00440488377086, false);

        /// <summary>
        /// The imperial quart, defined as one-fourth of an imperial gallon
        /// </summary>
        public static VolumeUnit ImperialQuart { get; } = new VolumeUnit("qt", "quart", 0.0011365225, false);

        /// <summary>
        /// The US customary quart (liquid), defined as one-fourth of a US gallon (liquid)
        /// </summary>
        public static VolumeUnit USLiquidQuart { get; } = new VolumeUnit("qt (liquid)", "US quart (liquid)", 0.000946352946, false);

        /// <summary>
        /// The US customary quart (dry)
        /// </summary>
        public static VolumeUnit USDryQuart { get; } = new VolumeUnit("qt (dry)", "US quart (dry)", 0.001101220942715, false);

        /// <summary>
        /// The imperial pint defined as one-eighth of a imperial gallon
        /// </summary>
        [UnitAlias("p")]
        public static VolumeUnit ImperialPint { get; } = new VolumeUnit("pt (imperial)", "pint", 0.00056826125, false);

        /// <summary>
        /// The US customary pint (liquid) defined as one-eighth of a US gallon
        /// </summary>
        public static VolumeUnit USLiquidPint { get; } = new VolumeUnit("pt (liquid)", "US pint (liquid)", 0.000473176473, false);

        /// <summary>
        /// The US customary pint (dry)
        /// </summary>
        public static VolumeUnit USDryPint { get; } = new VolumeUnit("pt (dry)", "US pint (dry)", 0.0005506104713575, false);

        /// <summary>
        /// The imperial cup
        /// </summary>
        public static VolumeUnit ImperialCup { get; } = new VolumeUnit("c (imperial)", "imperial cup", 0.00017047837500000002, false);
        /// <summary>
        /// The US customary cup is equal to half of a US liquid pint
        /// </summary>
        public static VolumeUnit USCup { get; } = new VolumeUnit("c (US)", "US cup", 0.0002365885, false);

        /// <summary>
        /// The cup currently used in the United States for nutrition labelling is defined in United States law as 240 ml.
        /// </summary>
        public static VolumeUnit LegalCup { get; } = new VolumeUnit("c (legal)", "US legal cup", 0.000240, false);
        /// <summary>
        /// The metric cup
        /// </summary>
        public static VolumeUnit Cup { get; } = new VolumeUnit("c", "cup", 0.000250, false);

        /// <summary>
        /// TODO: Add description
        /// </summary>
        public static VolumeUnit ImperialGill { get; } = new VolumeUnit("gi (imperial)", "imperial gill", 0.0001420653125, false);
        /// <summary>
        /// TODO: Add description
        /// </summary>
        public static VolumeUnit USGill { get; } = new VolumeUnit("gi (US)", "US gill", 0.00011829411825, false);
        /// <summary>
        /// TODO: Add description
        /// </summary>
        public static VolumeUnit ImperialFluidOunce { get; } = new VolumeUnit("fl oz (imperial)", "imperial fluid ounce", 0.0000284130625, false);
        /// <summary>
        /// TODO: Add description
        /// </summary>
        public static VolumeUnit USFluidOunce { get; } = new VolumeUnit("fl oz (US)", "US fluid ounce", 0.0000295735295625, false);
        /// <summary>
        /// TODO: Add description
        /// </summary>
        public static VolumeUnit ImperialFluidDram { get; } = new VolumeUnit("fl dr (imperial)", "fluid dram", 0.0000036966911953125, false);
        /// <summary>
        /// TODO: Add description
        /// </summary>
        public static VolumeUnit USFluidDram { get; } = new VolumeUnit("fl dr (US)", "US fluid dram", 0.0000035516328125, false);
        /// <summary>
        /// TODO: Add description
        /// </summary>
        public static VolumeUnit Tablespoon { get; } = new VolumeUnit("tbsp", "tablespoon", 0.000015, false);
        /// <summary>
        /// TODO: Add description
        /// </summary>
        public static VolumeUnit Teaspoon { get; } = new VolumeUnit("tsp", "teaspoon", 0.000005, false);
        /// <summary>
        /// TODO: Add description
        /// </summary>
        public static VolumeUnit ImperialTablespoon { get; } = new VolumeUnit("tbsp (imperial)", "imperial tablespoon", 1.420653125E-05, false);
        /// <summary>
        /// TODO: Add description
        /// </summary>
        public static VolumeUnit ImperialTeaspoon { get; } = new VolumeUnit("tsp (imperial)", "imperial teaspoon", 3.5516328125E-06, false);
        /// <summary>
        /// TODO: Add description
        /// </summary>
        public static VolumeUnit USTablespoon { get; } = new VolumeUnit("tbsp (US)", "US tablespoon", 0.00001478676478125, false);
        /// <summary>
        /// TODO: Add description
        /// </summary>
        public static VolumeUnit USTeaspoon { get; } = new VolumeUnit("tsp (US)", "US teaspoon", 0.00000492892159375, false);
        /// <summary>
        /// TODO: Add description
        /// </summary>
        public static VolumeUnit ImperialMinim { get; } = new VolumeUnit("min (imperial)", "imperial minim", 5.919388020833334e-08, false);
        /// <summary>
        /// TODO: Add description
        /// </summary>
        public static VolumeUnit USMinim { get; } = new VolumeUnit("min (US)", "US minim", 6.1611519921875E-08, false);
        /// <summary>
        /// TODO: Add description
        /// </summary>
        public static VolumeUnit ImperialPeck { get; } = new VolumeUnit("pk (imperial)", "imperial peck", 0.00880976754172, false);
        /// <summary>
        /// TODO: Add description
        /// </summary>
        public static VolumeUnit USPeck { get; } = new VolumeUnit("pk (US)", "US peck", 0.00880976754172, false);
        /// <summary>
        /// TODO: Add description
        /// </summary>
        public static VolumeUnit ImperialBushel { get; } = new VolumeUnit("bu (imperial)", "imperial bushel", 0.03523907016688, false);
        /// <summary>
        /// TODO: Add description
        /// </summary>
        public static VolumeUnit USBushel { get; } = new VolumeUnit("bu (US)", "US bushel", 0.03523907016688, false);
        /// <summary>
        /// TODO: Add description
        /// </summary>
        public static VolumeUnit LiquidBarrel { get; } = new VolumeUnit("bbl (liquid)", "barrel (liquid)", 0.119240471196, false);
        /// <summary>
        /// TODO: Add description
        /// </summary>
        public static VolumeUnit OilBarrel { get; } = new VolumeUnit("bbl (oil)", "barrel (oil)", 0.158987294928, false);
        /// <summary>
        /// TODO: Add description
        /// </summary>
        public static VolumeUnit DryBarrel { get; } = new VolumeUnit("bbl (dry)", "barrel (dry)", 0.115627123584, false);
        /// <summary>
        /// TODO: Add description
        /// </summary>
        public static VolumeUnit Hogshead { get; } = new VolumeUnit("hogshead", "hogshead", 0.238480942392, false);

        
        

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
            IPrefixedUnitBuilder<CompositeVolumeBuilder<TUnitIn, TCompositeUnit>, IPrefixableBaseVolumeUnits<TCompositeUnit>>,
            IPrefixableBaseVolumeUnits<TCompositeUnit>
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
    }
}
