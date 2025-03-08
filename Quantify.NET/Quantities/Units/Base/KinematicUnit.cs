using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Diagnostics.CodeAnalysis;

namespace Quantify.NET.Quantities.Units.Base
{
    public abstract record KinematicUnit<TSelf, TCompositeBuilder> :
        PrefixableUnit<TSelf, double, KinematicUnit<TSelf, TCompositeBuilder>.CompositeUnitBuilder<None, TSelf>, LengthUnit.IPrefixableLengthUnits<TCompositeBuilder>>
        where TCompositeBuilder : ICompositeUnitBuilder<TCompositeBuilder, LengthUnit, TimeUnit>
        where TSelf : KinematicUnit<TSelf, TCompositeBuilder>, IUnitMetadata<TSelf>, ICompositeUnit<LengthUnit, TimeUnit>
    {
        protected KinematicUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        protected KinematicUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(
            abbreviation,
            name,
            conversionToSI,
            conversionFromSI)
        {
        }

        public static TCompositeBuilder Meter => LengthUnit.Meter;
        public static TCompositeBuilder Angstrom => LengthUnit.Angstrom;
        public static TCompositeBuilder Mile => LengthUnit.Mile;
        public static TCompositeBuilder Furlong => LengthUnit.Furlong;
        public static TCompositeBuilder Chain => LengthUnit.Chain;
        public static TCompositeBuilder Rod => LengthUnit.Rod;
        public static TCompositeBuilder Pole => LengthUnit.Pole;
        public static TCompositeBuilder Perch => LengthUnit.Perch;
        public static TCompositeBuilder Fathom => LengthUnit.Fathom;
        public static TCompositeBuilder Yard => LengthUnit.Yard;
        public static TCompositeBuilder Foot => LengthUnit.Foot;
        public static TCompositeBuilder Hand => LengthUnit.Hand;
        public static TCompositeBuilder Inch => LengthUnit.Inch;
        public static TCompositeBuilder NauticalMile => LengthUnit.NauticalMile;
        public static TCompositeBuilder Parsec => LengthUnit.Parsec;
        public static TCompositeBuilder LightYear => LengthUnit.LightYear;
        public static TCompositeBuilder Astronomical => LengthUnit.AstronomicalUnit;

        public bool TryGetComponents([NotNullWhen(true)] out LengthUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<LengthUnit, TimeUnit>(out unit1, out unit2);
        }
        public sealed class CompositeUnitBuilder<TUnitIn, TCompositeUnit> : 
                PrefixedCompositeUnitBuilder<TSelf, LengthUnit.IPrefixableLengthUnits<TCompositeBuilder>>,
                IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, LengthUnit.IPrefixableLengthUnits<TCompositeBuilder>>,
                ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, TUnitIn, TSelf>,
                LengthUnit.ILengthUnits<TCompositeBuilder>
            where TCompositeUnit : ICompositeUnit<TUnitIn, TSelf>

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

            public TCompositeBuilder Meter => LengthUnit.Meter.GetPrefixedUnit(_prefix);

            public TCompositeBuilder Parsec => LengthUnit.Parsec.GetPrefixedUnit(_prefix);

            public TCompositeBuilder Angstrom => LengthUnit.Angstrom.GetPrefixedUnit(_prefix);

            public TCompositeBuilder Mile => LengthUnit.Mile.GetPrefixedUnit(_prefix);

            public TCompositeBuilder Furlong => LengthUnit.Furlong.GetPrefixedUnit(_prefix);

            public TCompositeBuilder Chain => LengthUnit.Chain.GetPrefixedUnit(_prefix);

            public TCompositeBuilder Rod => LengthUnit.Rod.GetPrefixedUnit(_prefix);

            public TCompositeBuilder Pole => LengthUnit.Pole.GetPrefixedUnit(_prefix);

            public TCompositeBuilder Perch => LengthUnit.Perch.GetPrefixedUnit(_prefix);

            public TCompositeBuilder Fathom => LengthUnit.Fathom.GetPrefixedUnit(_prefix);

            public TCompositeBuilder League => LengthUnit.League.GetPrefixedUnit(_prefix);

            public TCompositeBuilder Yard => LengthUnit.Yard.GetPrefixedUnit(_prefix);

            public TCompositeBuilder Foot => LengthUnit.Foot.GetPrefixedUnit(_prefix);

            public TCompositeBuilder Hand => LengthUnit.Hand.GetPrefixedUnit(_prefix);

            public TCompositeBuilder Inch => LengthUnit.Inch.GetPrefixedUnit(_prefix);

            public TCompositeBuilder NauticalMile => LengthUnit.NauticalMile.GetPrefixedUnit(_prefix);

            public TCompositeBuilder LightYear => LengthUnit.LightYear.GetPrefixedUnit(_prefix);

            public TCompositeBuilder AstronomicalUnit => LengthUnit.AstronomicalUnit.GetPrefixedUnit(_prefix);

            public static CompositeUnitBuilder<TUnitIn, TCompositeUnit> Create(TUnitIn precedingUnit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(precedingUnit);
            }

            static LengthUnit.IPrefixableLengthUnits<TCompositeBuilder> IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, LengthUnit.IPrefixableLengthUnits<TCompositeBuilder>>.Create(
                MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            public override LengthUnit.IPrefixableLengthUnits<TCompositeBuilder> Create(MetricUnitPrefix prefix)
            {
                _prefix = prefix;
                return this;
            }

            public static implicit operator CompositeUnitBuilder<TUnitIn, TCompositeUnit>(TUnitIn unit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(unit);
            }
        }
    }
}
