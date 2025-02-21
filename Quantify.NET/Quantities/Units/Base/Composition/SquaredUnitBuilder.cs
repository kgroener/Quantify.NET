using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    public class SquaredUnitBuilder<TUnit1, TUnit2, TCompositeUnit> : ICompositeUnit<TUnit1, TUnit2>
        where TCompositeUnit : ICompositeUnit<TUnit1, TUnit2>
    {
        private SquaredUnitBuilder(TUnit1 unit1, TUnit2 unit2)
        {
            Squared = (TCompositeUnit)TCompositeUnit.Create(unit1, unit2);
        }

        public TCompositeUnit Squared { get; }

        public static ICompositeUnit<TUnit1, TUnit2> Create(TUnit1 unit1, TUnit2 unit2)
        {
            return new SquaredUnitBuilder<TUnit1, TUnit2, TCompositeUnit>(unit1, unit2);
        }
    }
}
