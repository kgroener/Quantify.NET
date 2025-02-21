using System;
using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using static Quantify.NET.Quantities.Units.MassUnit;

namespace Quantify.NET.Quantities.Units
{
    public sealed record MassUnit : PrefixableUnit<MassUnit, Mass, CompositeUnitBuilder<None, MassUnit>, IPrefixableMassUnits<None, MassUnit>>, IUnitMetadata<MassUnit>
    {
        /// <inheritdoc />
        public MassUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private MassUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }

        public static MassUnit Gram { get; } = new("g", "gram", 0.001d, true);
        public static MassUnit Ton { get; } = new("t", "ton", 1000d, true);
        public static MassUnit Pound { get; } = new("lb", "pound", 0.45359237, false);
        public static MassUnit Ounce { get; } = new("oz", "ounce", 0.02834952, false);

        public static MassUnit BaseUnit { get; } = Kilo.Gram;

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
            PrefixedCompositeUnitBuilder<MassUnit, IPrefixableMassUnits<TUnitIn, TCompositeUnit>>,
            IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableMassUnits<TUnitIn, TCompositeUnit>>,
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, TUnitIn, MassUnit>,
            IPrefixableMassUnits<TUnitIn, TCompositeUnit>
            where TCompositeUnit : ICompositeUnit<TUnitIn, MassUnit>
            where TUnitIn : IUnitMetadata<TUnitIn>
        {
            private readonly TUnitIn _precedingUnit;
            private UnitPrefix _prefix = UnitPrefix.None;

            protected CompositeUnitBuilder(TUnitIn precedingUnit)
            {
                _precedingUnit = precedingUnit;
            }

            protected CompositeUnitBuilder(UnitPrefix prefix)
            {
                if (typeof(TUnitIn) != typeof(None))
                {
                    throw new InvalidOperationException("Expected a None unit as preceding unit.");
                }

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

            static IPrefixableMassUnits<TUnitIn, TCompositeUnit> IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableMassUnits<TUnitIn, TCompositeUnit>>.Create(
                UnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            public override IPrefixableMassUnits<TUnitIn, TCompositeUnit> Create(UnitPrefix prefix)
            {
                _prefix = prefix;
                return this;
            }
        }

        public interface IPrefixableMassUnits<TUnitIn, out TCompositeUnit>
            where TCompositeUnit : ICompositeUnit<TUnitIn, MassUnit>
            where TUnitIn : IUnitMetadata<TUnitIn>
        {
            TCompositeUnit Gram { get; }
            TCompositeUnit Ton { get; }
        }
    }
}
