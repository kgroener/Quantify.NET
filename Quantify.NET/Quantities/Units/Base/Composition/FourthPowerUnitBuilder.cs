using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;
using System;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    public class FourthPowerUnitBuilder<TUnit1, TUnit2, TCompositeUnit> : ICompositeUnit<TUnit1, TUnit2>
        where TCompositeUnit : ICompositeUnit<TUnit1, TUnit2>
    {
        protected FourthPowerUnitBuilder(TUnit1 unit1, TUnit2 unit2)
        {
            ToTheFourthPower = (TCompositeUnit)TCompositeUnit.CreateFrom(unit1, unit2);
        }

        public TCompositeUnit ToTheFourthPower { get; }

        public static ICompositeUnit<TUnit1, TUnit2> CreateFrom(TUnit1 unit1, TUnit2 unit2)
        {
            return new FourthPowerUnitBuilder<TUnit1, TUnit2, TCompositeUnit>(unit1, unit2);
        }

        bool ICompositeUnit<TUnit1, TUnit2>.TryGetComponents([NotNullWhen(true)] out TUnit1? unit1, [NotNullWhen(true)] out TUnit2? unit2)
        {
            throw new NotSupportedException();
        }

    }

    public class FourthPowerUnitBuilder<TUnit, TCompositeUnit> : FourthPowerUnitBuilder<None, TUnit, TCompositeUnit>
        where TCompositeUnit : ICompositeUnit<None, TUnit>
    {
        protected FourthPowerUnitBuilder(TUnit unit2) : base(None.Unit, unit2)
        {
        }

        public static implicit operator FourthPowerUnitBuilder<TUnit, TCompositeUnit>(TUnit unit)
        {
            return new FourthPowerUnitBuilder<TUnit, TCompositeUnit>(unit);
        }

    }
}
