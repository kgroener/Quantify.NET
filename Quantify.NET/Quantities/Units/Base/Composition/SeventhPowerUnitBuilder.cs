using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;
using System;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    public class SeventhPowerUnitBuilder<TUnit1, TUnit2, TCompositeUnit> : ICompositeUnit<TUnit1, TUnit2>
        where TCompositeUnit : ICompositeUnit<TUnit1, TUnit2>
    {
        protected SeventhPowerUnitBuilder(TUnit1 unit1, TUnit2 unit2)
        {
            ToTheSeventhPower = (TCompositeUnit)TCompositeUnit.CreateFrom(unit1, unit2);
        }

        public TCompositeUnit ToTheSeventhPower { get; }

        public static ICompositeUnit<TUnit1, TUnit2> CreateFrom(TUnit1 unit1, TUnit2 unit2)
        {
            return new SeventhPowerUnitBuilder<TUnit1, TUnit2, TCompositeUnit>(unit1, unit2);
        }

        bool ICompositeUnit<TUnit1, TUnit2>.TryGetComponents([NotNullWhen(true)] out TUnit1? unit1, [NotNullWhen(true)] out TUnit2? unit2)
        {
            throw new NotSupportedException();
        }

    }

    public class SeventhPowerUnitBuilder<TUnit, TCompositeUnit> : SeventhPowerUnitBuilder<None, TUnit, TCompositeUnit>
        where TCompositeUnit : ICompositeUnit<None, TUnit>
    {
        protected SeventhPowerUnitBuilder(TUnit unit2) : base(None.Unit, unit2)
        {
        }

        public static implicit operator SeventhPowerUnitBuilder<TUnit, TCompositeUnit>(TUnit unit)
        {
            return new SeventhPowerUnitBuilder<TUnit, TCompositeUnit>(unit);
        }

    }
}
