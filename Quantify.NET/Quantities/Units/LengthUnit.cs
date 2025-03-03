using System;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using static Quantify.NET.Quantities.Units.LengthUnit;

namespace Quantify.NET.Quantities.Units
{
    public sealed record LengthUnit : PrefixableUnit<LengthUnit, CompositeUnitBuilder<None, LengthUnit>, IPrefixableLengthUnits<LengthUnit>>, IUnitMetadata<LengthUnit>
    {
        private LengthUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private LengthUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }

        public static LengthUnit Meter { get; } = new LengthUnit("m", "meter", 1.0, true);
        public static LengthUnit Angstrom { get; } = new LengthUnit("Å", "ångström", 1E-10, false);
        public static LengthUnit Mile { get; } = new LengthUnit("mi", "mile", 1609.344, false);
        public static LengthUnit Furlong { get; } = new LengthUnit("fur", "furlong", 201.168, false);
        public static LengthUnit Chain { get; } = new LengthUnit("ch", "chain", 20.1168, false);
        public static LengthUnit Rod { get; } = new LengthUnit("rd", "rod", 5.0292, false);
        public static LengthUnit Pole { get; } = new LengthUnit("pole", "pole", 5.0292, false);
        public static LengthUnit Perch { get; } = new LengthUnit("perch", "perch", 5.0292, false);
        public static LengthUnit Fathom { get; } = new LengthUnit("fathom", "fathom", 1.8288, false);
        public static LengthUnit League { get; } = new LengthUnit("league", "league", 5556, false);
        public static LengthUnit Yard { get; } = new LengthUnit("yd", "yard", 0.9144, false);
        public static LengthUnit Foot { get; } = new LengthUnit("ft", "foot", 0.3048, false);
        public static LengthUnit Hand { get; } = new LengthUnit("h", "hand", 0.1016, false);
        public static LengthUnit Inch { get; } = new LengthUnit("in", "inch", 0.0254, false);
        public static LengthUnit NauticalMile { get; } = new LengthUnit("nmi", "nautical mile", 1852, false);
        public static LengthUnit Parsec { get; } = new LengthUnit("pc", "parsec", 3.085678e+16, true);
        public static LengthUnit LightYear { get; } = new LengthUnit("ly", "light-year", 9460730472580800, false);
        public static LengthUnit AstronomicalUnit { get; } = new LengthUnit("AU", "astronomical unit", 149598072995, false);

        public static LengthUnit SIBaseUnit => Meter;
        public static Dimensions Dimensions { get; } = new(length: 1);

        protected override LengthUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new LengthUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        /// <inheritdoc />
        protected override LengthUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return new LengthUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }

        public sealed class CompositeUnitBuilder<TUnitIn, TCompositeUnit> :
            PrefixedCompositeUnitBuilder<LengthUnit, IPrefixableLengthUnits<TCompositeUnit>>,
            IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableLengthUnits<TCompositeUnit>>,
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, TUnitIn, LengthUnit>,
            IPrefixableLengthUnits<TCompositeUnit>
            where TCompositeUnit : ICompositeUnit<TUnitIn, LengthUnit>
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

            public TCompositeUnit Meter => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, LengthUnit.Meter.GetPrefixedUnit(_prefix));
            public TCompositeUnit Angstrom => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, LengthUnit.Angstrom.GetPrefixedUnit(_prefix));
            public TCompositeUnit Mile => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, LengthUnit.Mile.GetPrefixedUnit(_prefix));
            public TCompositeUnit Furlong => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, LengthUnit.Furlong.GetPrefixedUnit(_prefix));
            public TCompositeUnit League => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, LengthUnit.League.GetPrefixedUnit(_prefix));
            public TCompositeUnit Chain => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, LengthUnit.Chain.GetPrefixedUnit(_prefix));
            public TCompositeUnit Rod => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, LengthUnit.Rod.GetPrefixedUnit(_prefix));
            public TCompositeUnit Pole => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, LengthUnit.Pole.GetPrefixedUnit(_prefix));
            public TCompositeUnit Perch => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, LengthUnit.Perch.GetPrefixedUnit(_prefix));
            public TCompositeUnit Fathom => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, LengthUnit.Fathom.GetPrefixedUnit(_prefix));
            public TCompositeUnit Yard => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, LengthUnit.Yard.GetPrefixedUnit(_prefix));
            public TCompositeUnit Foot => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, LengthUnit.Foot.GetPrefixedUnit(_prefix));
            public TCompositeUnit Hand => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, LengthUnit.Hand.GetPrefixedUnit(_prefix));
            public TCompositeUnit Inch => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, LengthUnit.Inch.GetPrefixedUnit(_prefix));
            public TCompositeUnit NauticalMile => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, LengthUnit.NauticalMile.GetPrefixedUnit(_prefix));
            public TCompositeUnit Parsec => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, LengthUnit.Parsec.GetPrefixedUnit(_prefix));
            public TCompositeUnit LightYear => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, LengthUnit.LightYear.GetPrefixedUnit(_prefix));
            public TCompositeUnit AstronomicalUnit => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, LengthUnit.AstronomicalUnit.GetPrefixedUnit(_prefix));

            public static CompositeUnitBuilder<TUnitIn, TCompositeUnit> Create(TUnitIn precedingUnit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(precedingUnit);
            }

            static IPrefixableLengthUnits<TCompositeUnit> IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableLengthUnits<TCompositeUnit>>.Create(MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            public override IPrefixableLengthUnits<TCompositeUnit> Create(MetricUnitPrefix prefix)
            {
                _prefix = prefix;
                return this;
            }

            public static implicit operator CompositeUnitBuilder<TUnitIn, TCompositeUnit>(TUnitIn unit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(unit);
            }
        }

        public interface IPrefixableLengthUnits<out TCompositeUnit>
        {
            TCompositeUnit Meter { get; }
            TCompositeUnit Parsec { get; }
        }
    }
}
