using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;
using System;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    public class FifthPowerUnitBuilder<TUnit1, TUnit2, TCompositeUnit> : ICompositeUnit<TUnit1, TUnit2>
        where TCompositeUnit : ICompositeUnit<TUnit1, TUnit2>
    {
        protected FifthPowerUnitBuilder(TUnit1 unit1, TUnit2 unit2)
        {
            ToTheFifthPower = (TCompositeUnit)TCompositeUnit.CreateFrom(unit1, unit2);
        }

        public TCompositeUnit ToTheFifthPower { get; }

        public static ICompositeUnit<TUnit1, TUnit2> CreateFrom(TUnit1 unit1, TUnit2 unit2)
        {
            return new FifthPowerUnitBuilder<TUnit1, TUnit2, TCompositeUnit>(unit1, unit2);
        }

        bool ICompositeUnit<TUnit1, TUnit2>.TryGetComponents([NotNullWhen(true)] out TUnit1? unit1, [NotNullWhen(true)] out TUnit2? unit2)
        {
            throw new NotSupportedException();
        }

    }

    public class FifthPowerUnitBuilder<TUnit, TCompositeUnit> : FifthPowerUnitBuilder<None, TUnit, TCompositeUnit>
        where TCompositeUnit : ICompositeUnit<None, TUnit>
    {
        protected FifthPowerUnitBuilder(TUnit unit2) : base(None.Unit, unit2)
        {
        }

        public static implicit operator FifthPowerUnitBuilder<TUnit, TCompositeUnit>(TUnit unit)
        {
            return new FifthPowerUnitBuilder<TUnit, TCompositeUnit>(unit);
        }

    }
}
