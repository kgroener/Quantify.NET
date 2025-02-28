using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Diagnostics.CodeAnalysis;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    public class CubedUnitBuilder<TUnit1, TUnit2, TCompositeUnit> : ICompositeUnit<TUnit1, TUnit2>
        where TCompositeUnit : ICompositeUnit<TUnit1, TUnit2>
    {
        protected CubedUnitBuilder(TUnit1 unit1, TUnit2 unit2)
        {
            Cubed = (TCompositeUnit)TCompositeUnit.Create(unit1, unit2);
        }

        public TCompositeUnit Cubed { get; }

        public static ICompositeUnit<TUnit1, TUnit2> Create(TUnit1 unit1, TUnit2 unit2)
        {
            return new CubedUnitBuilder<TUnit1, TUnit2, TCompositeUnit>(unit1, unit2);
        }

        bool ICompositeUnit<TUnit1, TUnit2>.TryGetComponents([NotNullWhen(true)] out TUnit1? unit1, [NotNullWhen(true)] out TUnit2? unit2)
        {
            throw new NotSupportedException();
        }
    }

    public class CubedUnitBuilder<TUnit, TCompositeUnit> : CubedUnitBuilder<None, TUnit, TCompositeUnit>
        where TCompositeUnit : ICompositeUnit<None, TUnit>
    {
        public CubedUnitBuilder(TUnit unit) : base(None.Unit, unit)
        {
        }

        public static ICompositeUnit<None, TUnit> Create(TUnit unit)
        {
            return new CubedUnitBuilder<TUnit, TCompositeUnit>(unit);
        }

        public static implicit operator CubedUnitBuilder<TUnit, TCompositeUnit>(TUnit unit)
        {
            return new CubedUnitBuilder<TUnit, TCompositeUnit>(unit);
        }
    }
}
