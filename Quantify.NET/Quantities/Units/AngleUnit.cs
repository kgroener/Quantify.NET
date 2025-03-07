using System;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using static Quantify.NET.Quantities.Units.AngleUnit;

namespace Quantify.NET.Quantities.Units
{
    public sealed record AngleUnit : PrefixableUnit<AngleUnit, CompositeUnitBuilder<None, AngleUnit>, IPrefixableAngleUnits<AngleUnit>>,
                                     IUnitMetadata<AngleUnit>,
                                     IStaticAngleUnits<AngleUnit>
    {
        private AngleUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private AngleUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }

        public static AngleUnit Radian { get; } = new AngleUnit("rad", "radian", 1, true);
        public static AngleUnit Degree { get; } = new AngleUnit("°", "degree", Math.PI/180, true);
        public static AngleUnit Arcminute { get; } = new AngleUnit("′", "arcminute", Math.PI / (180 * 60), false);
        public static AngleUnit Arcsecond { get; } = new AngleUnit("″", "arcsecond", Math.PI / (180 * 60 * 60), false);
        [UnitAlias("ᵍ")]
        [UnitAlias("grade")]
        [UnitAlias("gon")]
        public static AngleUnit Grad { get; } = new AngleUnit("grad", "gradian", Math.PI / 200, true);
        public static AngleUnit Turn { get; } = new AngleUnit("turn", "turn", 2 * Math.PI, false);

        [UnitAlias("rev")]
        public static AngleUnit Revolution { get; } = new("r", "revolution", 2 * Math.PI, false);

        public static AngleUnit HourAngle { get; } = new AngleUnit("h", "hour angle", Math.PI/12, false);
        public static AngleUnit Point { get; } = new AngleUnit("point", "point", Math.PI/16, false);
        public static AngleUnit BinaryDegree { get; } = new AngleUnit("BAM", "binary degree", Math.PI/128, false);
        public static AngleUnit Quadrant { get; } = new AngleUnit("quad", "quadrant", Math.PI/2, false);

        public static Dimensions Dimensions { get; } = new Dimensions(ratio: 1);
        public static AngleUnit SIBaseUnit => Radian;

        public sealed class CompositeUnitBuilder<TUnitIn, TCompositeUnit> :
            PrefixedCompositeUnitBuilder<AngleUnit, IPrefixableAngleUnits<TCompositeUnit>>,
            IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableAngleUnits<TCompositeUnit>>,
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, TUnitIn, AngleUnit>,
            IPrefixableAngleUnits<TCompositeUnit>
            where TCompositeUnit : ICompositeUnit<TUnitIn, AngleUnit>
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

            public TCompositeUnit Radian => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, AngleUnit.Radian.GetPrefixedUnit(_prefix));
            public TCompositeUnit Degree => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, AngleUnit.Degree.GetPrefixedUnit(_prefix));
            public TCompositeUnit Grad => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, AngleUnit.Grad.GetPrefixedUnit(_prefix));

            public static CompositeUnitBuilder<TUnitIn, TCompositeUnit> Create(TUnitIn precedingUnit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(precedingUnit);
            }

            static IPrefixableAngleUnits<TCompositeUnit> IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableAngleUnits<TCompositeUnit>>.Create(
                MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            public override IPrefixableAngleUnits<TCompositeUnit> Create(MetricUnitPrefix prefix)
            {
                _prefix = prefix;
                return this;
            }

            public static implicit operator CompositeUnitBuilder<TUnitIn, TCompositeUnit>(TUnitIn unit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(unit);
            }
        }

        public interface IPrefixableAngleUnits<out TCompositeUnit>
        {
            TCompositeUnit Radian { get; }
            TCompositeUnit Degree { get; }
            TCompositeUnit Grad { get; }
        }

        public interface IStaticAngleUnits<out TCompositeUnit>
        {
            public static abstract TCompositeUnit Radian { get; }
            public static abstract TCompositeUnit Degree { get; }
            public static abstract TCompositeUnit Arcminute { get; }
            public static abstract TCompositeUnit Arcsecond { get; }
            public static abstract TCompositeUnit Grad { get; }
            public static abstract TCompositeUnit Turn { get; }
            public static abstract TCompositeUnit Revolution { get; }
            public static abstract TCompositeUnit HourAngle { get; }
            public static abstract TCompositeUnit Point { get; }
            public static abstract TCompositeUnit BinaryDegree { get; }
            public static abstract TCompositeUnit Quadrant { get; }
        }

        protected override AngleUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new AngleUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        protected override AngleUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return new AngleUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }
    }
}
