using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using static Quantify.NET.Quantities.Units.AreaUnit;
using static Quantify.NET.Quantities.Units.LengthUnit;
using CompositeAreaUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<Quantify.NET.Quantities.Units.LengthUnit, Quantify.NET.Quantities.Units.AreaUnit>;

namespace Quantify.NET.Quantities.Units
{
    public sealed record AreaUnit : PrefixableUnit<AreaUnit, PrefixedAreaUnitBuilder, PrefixedAreaUnitBuilder>, IUnitMetadata<AreaUnit>, ICompositeUnit<None, LengthUnit>
    {
        private AreaUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private AreaUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }

        public static AreaUnit Acre { get; } = new("ac", "acre", 4046.8564224, false);
        public static AreaUnit Are { get; } = new("a", "are", 100, true);


        public static AreaUnit Barn { get; } = new("b", "barn", 10E-28, true);
        public static AreaUnit Decare { get; } = new("daa", "decare", 1000, false);
        public static AreaUnit Hectare { get; } = new("ha", "hectare", 10000, false);
        public static CompositeAreaUnitBuilder Angstrom => LengthUnit.Angstrom;
        public static CompositeAreaUnitBuilder AstronomicalUnit => LengthUnit.AstronomicalUnit;
        public static CompositeAreaUnitBuilder Chain => LengthUnit.Chain;
        public static CompositeAreaUnitBuilder Fathom => LengthUnit.Fathom;
        public static CompositeAreaUnitBuilder Foot => LengthUnit.Foot;
        public static CompositeAreaUnitBuilder Furlong => LengthUnit.Furlong;
        public static CompositeAreaUnitBuilder Hand => LengthUnit.Hand;
        public static CompositeAreaUnitBuilder Inch => LengthUnit.Inch;
        public static CompositeAreaUnitBuilder League => LengthUnit.League;
        public static CompositeAreaUnitBuilder LightYear => LengthUnit.LightYear;

        public static CompositeAreaUnitBuilder Meter => LengthUnit.Meter;
        public static CompositeAreaUnitBuilder Mile => LengthUnit.Mile;
        public static CompositeAreaUnitBuilder NauticalMile => LengthUnit.NauticalMile;
        public static CompositeAreaUnitBuilder Parsec => LengthUnit.Parsec;
        public static CompositeAreaUnitBuilder Perch => LengthUnit.Perch;
        public static CompositeAreaUnitBuilder Pole => LengthUnit.Pole;
        public static CompositeAreaUnitBuilder Rod => LengthUnit.Rod;
        public static CompositeAreaUnitBuilder Yard => LengthUnit.Yard;

        static ICompositeUnit<None, LengthUnit> ICompositeUnit<None, LengthUnit>.Create(None unit1, LengthUnit unit2)
        {
            return Create(unit2);
        }

        bool ICompositeUnit<None, LengthUnit>.TryGetComponents([NotNullWhen(true)] out None? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents(out unit1, out unit2);
        }

        public static AreaUnit SIBaseUnit => Meter.Squared;
        public static Dimensions Dimensions { get; } = new(length: 2);

        public static AreaUnit Create(LengthUnit length)
        {
            var abbreviation = $"{length.Abbreviation}²";
            return GetOrAdd(abbreviation, abr => new AreaUnit(abr, $"{length.Name} squared", length.FactorToBase * length.FactorToBase, false));
        }

        protected override AreaUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new AreaUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        protected override AreaUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return new AreaUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }

        public class PrefixedAreaUnitBuilder : IPrefixedUnitBuilder<PrefixedAreaUnitBuilder, PrefixedAreaUnitBuilder>, IPrefixableLengthUnits<CompositeAreaUnitBuilder>
        {
            private readonly MetricUnitPrefix _prefix;

            private PrefixedAreaUnitBuilder(MetricUnitPrefix prefix)
            {
                _prefix = prefix;
            }

            public AreaUnit Are => AreaUnit.Are.GetPrefixedUnit(_prefix);

            public AreaUnit Barn => AreaUnit.Barn.GetPrefixedUnit(_prefix);

            public CompositeAreaUnitBuilder Meter => LengthUnit.Meter.GetPrefixedUnit(_prefix);

            public CompositeAreaUnitBuilder Parsec => LengthUnit.Parsec.GetPrefixedUnit(_prefix);

            public static PrefixedAreaUnitBuilder Create(MetricUnitPrefix prefix)
            {
                return new PrefixedAreaUnitBuilder(prefix);
            }
        }
    }
}