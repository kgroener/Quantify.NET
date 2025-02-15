using System;
using System.Runtime.CompilerServices;
using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using static Quantify.NET.Quantities.Units.MassUnit;

namespace Quantify.NET.Quantities.Units
{
    public sealed record MassUnit : PrefixableUnit<MassUnit, Mass, CompositeUnitBuilder<None, MassUnit>, IPrefixableMassUnits<None, MassUnit>>, IUnitMetadata<MassUnit>
    {
        /// <inheritdoc />
        public MassUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        public static MassUnit Gram { get; } = new("g", "gram", 0.001d, true);
        public static MassUnit Ton { get; } = new("t", "ton", 1000d, true);
        public static MassUnit Pound { get; } = new("lb", "pound", 0.45359237, false);
        public static MassUnit Ounce { get; } = new("oz", "ounce", 0.02834952, false);

        public static MassUnit BaseUnit { get; } = Kilo.Gram;

        public static MassUnit[] Units { get; } = GenerateUnits();

        /// <inheritdoc />
        protected override MassUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new MassUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        public class CompositeUnitBuilder<TUnitIn, TCompositeUnit> :
            PrefixedCompositeUnitBuilder<TUnitIn, MassUnit, TCompositeUnit, IPrefixableMassUnits<TUnitIn, TCompositeUnit>>,
            IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableMassUnits<TUnitIn, TCompositeUnit>>,
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, TUnitIn, MassUnit>,
            IPrefixableMassUnits<TUnitIn, TCompositeUnit>
            where TCompositeUnit : ICompositeUnit<TCompositeUnit, TUnitIn, MassUnit>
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

            public TCompositeUnit Gram => TCompositeUnit.Create(_precedingUnit, MassUnit.Gram.GetPrefixedUnit(_prefix));
            public TCompositeUnit Ton => TCompositeUnit.Create(_precedingUnit, MassUnit.Ton.GetPrefixedUnit(_prefix));
            public TCompositeUnit Pound => TCompositeUnit.Create(_precedingUnit, MassUnit.Pound.GetPrefixedUnit(_prefix));
            public TCompositeUnit Ounce => TCompositeUnit.Create(_precedingUnit, MassUnit.Ounce.GetPrefixedUnit(_prefix));

            public static CompositeUnitBuilder<TUnitIn, TCompositeUnit> Create(TUnitIn precedingUnit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(precedingUnit);
            }

            static IPrefixableMassUnits<TUnitIn, TCompositeUnit> IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableMassUnits<TUnitIn, TCompositeUnit>>.Create(UnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            public override IPrefixableMassUnits<TUnitIn, TCompositeUnit> Create(UnitPrefix prefix)
            {
                _prefix = prefix;
                return this;
            }
        }

        public interface IPrefixableMassUnits<TUnitIn, TCompositeUnit> :
        IPrefixCreatable<IPrefixableMassUnits<TUnitIn, TCompositeUnit>>
        where TCompositeUnit : ICompositeUnit<TCompositeUnit, TUnitIn, MassUnit>
        {
            TCompositeUnit Gram { get; }
            TCompositeUnit Ton { get; }
        }
    }
}
