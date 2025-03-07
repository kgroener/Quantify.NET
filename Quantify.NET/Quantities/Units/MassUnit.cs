using System;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using static Quantify.NET.Quantities.Units.MassUnit;

namespace Quantify.NET.Quantities.Units
{
    public sealed record MassUnit : PrefixableUnit<MassUnit, CompositeUnitBuilder<None, MassUnit>, IPrefixableMassUnits<MassUnit>>, IUnitMetadata<MassUnit>
    {
        /// <inheritdoc />
        private MassUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private MassUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }

        public static MassUnit Gram { get; } = new("g", "gram", 0.001d, true);
        public static MassUnit Ton { get; } = new("t", "ton", 1000d, true);
        public static MassUnit Pound { get; } = new("lb", "pound", 0.45359237, false);
        public static MassUnit Ounce { get; } = new("oz", "ounce", 0.02834952, false);

        public static MassUnit SIBaseUnit { get; } = Kilo.Gram;
        public static Dimensions Dimensions { get; } = new(mass: 1);

        /// <inheritdoc />
        protected override MassUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new MassUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        /// <inheritdoc />
        protected override MassUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return new MassUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }

        public class CompositeUnitBuilder<TUnitIn, TCompositeUnit> :
            PrefixedCompositeUnitBuilder<MassUnit, IPrefixableMassUnits<TCompositeUnit>>,
            IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableMassUnits<TCompositeUnit>>,
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, TUnitIn, MassUnit>,
            IMassUnits<TCompositeUnit>
            where TCompositeUnit : ICompositeUnit<TUnitIn, MassUnit>
            where TUnitIn : IUnitMetadata<TUnitIn>
        {
            private readonly TUnitIn _precedingUnit;
            private MetricUnitPrefix _prefix = MetricUnitPrefix.None;

            protected CompositeUnitBuilder(TUnitIn precedingUnit)
            {
                _precedingUnit = precedingUnit;
            }

            protected CompositeUnitBuilder(MetricUnitPrefix prefix)
            {
                if (typeof(TUnitIn) != typeof(None))
                {
                    throw new InvalidOperationException("Expected a None unit as preceding unit.");
                }

                _precedingUnit = default!;
                _prefix = prefix;
            }

            public TCompositeUnit Gram => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, MassUnit.Gram.GetPrefixedUnit(_prefix));
            public TCompositeUnit Ton => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, MassUnit.Ton.GetPrefixedUnit(_prefix));
            public TCompositeUnit Pound => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, MassUnit.Pound.GetPrefixedUnit(_prefix));
            public TCompositeUnit Ounce => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, MassUnit.Ounce.GetPrefixedUnit(_prefix));

            public static CompositeUnitBuilder<TUnitIn, TCompositeUnit> Create(TUnitIn precedingUnit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(precedingUnit);
            }

            static IPrefixableMassUnits<TCompositeUnit> IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableMassUnits<TCompositeUnit>>.Create(
                MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            public override IPrefixableMassUnits<TCompositeUnit> Create(MetricUnitPrefix prefix)
            {
                _prefix = prefix;
                return this;
            }

            public static implicit operator CompositeUnitBuilder<TUnitIn, TCompositeUnit>(TUnitIn unit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(unit);
            }
        }

        public interface IPrefixableMassUnits<out TCompositeUnit>
        {
            TCompositeUnit Gram { get; }
            TCompositeUnit Ton { get; }
        }

        public interface IMassUnits<out TCompositeUnit> : IPrefixableMassUnits<TCompositeUnit>
        {
            TCompositeUnit Pound { get; }
            TCompositeUnit Ounce { get; }
        }
    }
}
