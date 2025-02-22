using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    public class CubedUnitBuilder<TUnit1, TUnit2, TCompositeUnit> : ICompositeUnit<TUnit1, TUnit2>
        where TCompositeUnit : ICompositeUnit<TUnit1, TUnit2>
    {
        private CubedUnitBuilder(TUnit1 unit1, TUnit2 unit2)
        {
            Cubed = (TCompositeUnit)TCompositeUnit.Create(unit1, unit2);
        }

        public TCompositeUnit Cubed { get; }

        public static ICompositeUnit<TUnit1, TUnit2> Create(TUnit1 unit1, TUnit2 unit2)
        {
            return new CubedUnitBuilder<TUnit1, TUnit2, TCompositeUnit>(unit1, unit2);
        }
    }
}
