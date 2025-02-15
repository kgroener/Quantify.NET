using System;
using System.Runtime.CompilerServices;
using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Powers;
using static Quantify.NET.Quantities.Units.MassUnit;

namespace Quantify.NET.Quantities.Units
{
    public sealed record MassUnit : PrefixableUnit<MassUnit, Mass, PrefixedMassUnitBuilder>, IUnitMetadata<MassUnit>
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

        public sealed class PrefixedMassUnitBuilder : IPrefixedUnitBuilder<PrefixedMassUnitBuilder>
        {
            private readonly UnitPrefix _prefix;

            private PrefixedMassUnitBuilder(UnitPrefix prefix)
            {
                _prefix = prefix;
            }

            public MassUnit Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            public static PrefixedMassUnitBuilder Create(UnitPrefix prefix)
            {
                return new PrefixedMassUnitBuilder(prefix);
            }
        }

        public class CompositeUnitBuilder<TUnitIn, TPowerUnitIn, TCompositeUnit> : 
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn, TPowerUnitIn, TCompositeUnit>, TUnitIn, TPowerUnitIn, MassUnit, One>
            where TCompositeUnit : ICompositeUnit<TCompositeUnit, TUnitIn, TPowerUnitIn, MassUnit, One>
            where TPowerUnitIn : IUnitPower
        {
            private readonly TUnitIn _precedingUnit;

            protected CompositeUnitBuilder(TUnitIn precedingUnit)
            {
                _precedingUnit = precedingUnit;
            }

            public TCompositeUnit Gram => TCompositeUnit.Create(_precedingUnit, MassUnit.Gram);
            public TCompositeUnit Ton => TCompositeUnit.Create(_precedingUnit, MassUnit.Ton);
            public TCompositeUnit Pound => TCompositeUnit.Create(_precedingUnit, MassUnit.Pound);
            public TCompositeUnit Ounce => TCompositeUnit.Create(_precedingUnit, MassUnit.Ounce);

            public static CompositeUnitBuilder<TUnitIn, TPowerUnitIn, TCompositeUnit> Create(TUnitIn precedingUnit)
            {
                return new CompositeUnitBuilder<TUnitIn, TPowerUnitIn, TCompositeUnit>(precedingUnit);
            }
        }
    }
}
