using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Quantities.Units
{
    public sealed record VolumeUnit :
        PrefixableUnit<VolumeUnit, LengthUnit.CompositeUnitBuilder<None, CubedUnitBuilder<LengthUnit, VolumeUnit>>, LengthUnit.IPrefixableLengthUnits<CubedUnitBuilder<LengthUnit, VolumeUnit>>>,
        IUnitMetadata<VolumeUnit>,
        ICompositeUnit<None, LengthUnit>
    {
        private VolumeUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private VolumeUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }

        public static VolumeUnit Create(LengthUnit length)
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
        public static VolumeUnit Liter { get; } = new VolumeUnit("l", "liter", 1E-3, true);
        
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

        public static VolumeUnit ImperialGill { get; } = new VolumeUnit("gi (imperial)", "imperial gill", 0.0001420653125, false);
        public static VolumeUnit USGill { get; } = new VolumeUnit("gi (US)", "US gill", 0.00011829411825, false);

        public static VolumeUnit ImperialFluidOunce { get; } = new VolumeUnit("fl oz (imperial)", "imperial fluid ounce", 0.0000284130625, false);
        public static VolumeUnit USFluidOunce { get; } = new VolumeUnit("fl oz (US)", "US fluid ounce", 0.0000295735295625, false);
        
        public static VolumeUnit ImperialFluidDram { get; } = new VolumeUnit("fl dr (imperial)", "fluid dram", 0.0000036966911953125, false);
        public static VolumeUnit USFluidDram { get; } = new VolumeUnit("fl dr (US)", "US fluid dram", 0.0000035516328125, false);

        public static VolumeUnit Tablespoon { get; } = new VolumeUnit("tbsp", "tablespoon", 0.000015, false);
        public static VolumeUnit Teaspoon { get; } = new VolumeUnit("tsp", "teaspoon", 0.000005, false);
        public static VolumeUnit ImperialTablespoon { get; } = new VolumeUnit("tbsp (imperial)", "imperial tablespoon", 1.420653125E-05, false);
        public static VolumeUnit ImperialTeaspoon { get; } = new VolumeUnit("tsp (imperial)", "imperial teaspoon", 3.5516328125E-06, false);
        public static VolumeUnit USTablespoon { get; } = new VolumeUnit("tbsp (US)", "US tablespoon", 0.00001478676478125, false);
        public static VolumeUnit USTeaspoon { get; } = new VolumeUnit("tsp (US)", "US teaspoon", 0.00000492892159375, false);

        public static VolumeUnit ImperialMinim { get; } = new VolumeUnit("min (imperial)", "imperial minim", 5.919388020833334e-08, false);
        public static VolumeUnit USMinim { get; } = new VolumeUnit("min (US)", "US minim", 6.1611519921875E-08, false);

        public static VolumeUnit ImperialPeck { get; } = new VolumeUnit("pk (imperial)", "imperial peck", 0.00880976754172, false);
        public static VolumeUnit USPeck { get; } = new VolumeUnit("pk (US)", "US peck", 0.00880976754172, false);

        public static VolumeUnit ImperialBushel { get; } = new VolumeUnit("bu (imperial)", "imperial bushel", 0.03523907016688, false);
        public static VolumeUnit USBushel { get; } = new VolumeUnit("bu (US)", "US bushel", 0.03523907016688, false);

        public static VolumeUnit LiquidBarrel { get; } = new VolumeUnit("bbl (liquid)", "barrel (liquid)", 0.119240471196, false);
        public static VolumeUnit OilBarrel { get; } = new VolumeUnit("bbl (oil)", "barrel (oil)", 0.158987294928, false);
        public static VolumeUnit DryBarrel { get; } = new VolumeUnit("bbl (dry)", "barrel (dry)", 0.115627123584, false);

        public static VolumeUnit Hogshead { get; } = new VolumeUnit("hogshead", "hogshead", 0.238480942392, false);

        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Meter { get; } = LengthUnit.Meter;
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Angstrom { get; } = LengthUnit.Angstrom;
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Mile { get; } = LengthUnit.Mile;
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Furlong { get; } = LengthUnit.Furlong;
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Chain { get; } = LengthUnit.Chain;
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Rod { get; } = LengthUnit.Rod;
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Pole { get; } = LengthUnit.Pole;
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Perch { get; } = LengthUnit.Perch;
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Fathom { get; } = LengthUnit.Fathom;
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> League { get; } = LengthUnit.League;
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Yard { get; } =  LengthUnit.Yard;
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Foot { get; } = LengthUnit.Foot;
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Hand { get; } = LengthUnit.Hand;
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Inch { get; } = LengthUnit.Inch;
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> NauticalMile { get; } = LengthUnit.NauticalMile;
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> Parsec { get; } = LengthUnit.Parsec;
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> LightYear { get; } = LengthUnit.LightYear;
        public static CubedUnitBuilder<LengthUnit, VolumeUnit> AstronomicalUnit { get; } = LengthUnit.AstronomicalUnit;
        public static VolumeUnit SIBaseUnit { get; } = Meter.Cubed;

        public static Dimensions Dimensions { get; } = new Dimensions(length: 3);

        static ICompositeUnit<None, LengthUnit> ICompositeUnit<None, LengthUnit>.Create(None _, LengthUnit unit2)
        {
            return Create(unit2);
        }

        protected override VolumeUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new VolumeUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        protected override VolumeUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return new VolumeUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }

        bool ICompositeUnit<None, LengthUnit>.TryGetComponents([NotNullWhen(true)] out None? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents(out unit1, out unit2);
        }

        public sealed class CompositeUnitBuilder<TUnitIn, TCompositeUnit> :
           PrefixedCompositeUnitBuilder<VolumeUnit, IPrefixableVolumeUnits<TCompositeUnit>>,
           IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableVolumeUnits<TCompositeUnit>>,
           ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, TUnitIn, VolumeUnit>,
           IPrefixableVolumeUnits<TCompositeUnit>
           where TCompositeUnit : ICompositeUnit<TUnitIn, VolumeUnit>
           where TUnitIn : IUnitMetadata<TUnitIn>
        {
            private readonly TUnitIn _precedingUnit;
            private MetricUnitPrefix _prefix = MetricUnitPrefix.None;

            private CompositeUnitBuilder(TUnitIn precedingUnit)
            {
                _precedingUnit = precedingUnit;
            }

            private CompositeUnitBuilder(MetricUnitPrefix prefix)
            {
                if (typeof(TUnitIn) != typeof(None))
                {
                    throw new InvalidOperationException("Expected a None unit as preceding unit.");
                }

                _precedingUnit = default!;
                _prefix = prefix;
            }

            public TCompositeUnit Liter => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, VolumeUnit.Liter.GetPrefixedUnit(_prefix));

            public static CompositeUnitBuilder<TUnitIn, TCompositeUnit> Create(TUnitIn precedingUnit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(precedingUnit);
            }

            static IPrefixableVolumeUnits<TCompositeUnit> IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableVolumeUnits<TCompositeUnit>>.Create(MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            public override IPrefixableVolumeUnits<TCompositeUnit> Create(MetricUnitPrefix prefix)
            {
                _prefix = prefix;
                return this;
            }

            public static implicit operator CompositeUnitBuilder<TUnitIn, TCompositeUnit>(TUnitIn unit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(unit);
            }
        }

        public interface IPrefixableVolumeUnits<out TCompositeUnit>
        {
            TCompositeUnit Liter { get; }
        }
    }
}
