using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    public class CompositeUnitBuilder<TUnit1, TUnit1Builder, TUnit2, TUnit2Builder>
        where TUnit1Builder : ICompositeUnitBuilder<TUnit1Builder, None, TUnit1>
        where TUnit2Builder : ICompositeUnitBuilder<TUnit2Builder, TUnit1, TUnit2>
    {
        public CompositeUnitBuilder(TUnit1 unit)
        {
            Per = TUnit2Builder.Create(unit);
        }

        public TUnit2Builder Per { get; }

        public static implicit operator CompositeUnitBuilder<TUnit1, TUnit1Builder, TUnit2, TUnit2Builder>(TUnit1 unit)
        {
            return new CompositeUnitBuilder<TUnit1, TUnit1Builder, TUnit2, TUnit2Builder>(unit);
        }
    }

    public class SquaredUnitBuilder<TUnit1, TUnit2, TCompositeUnit> : ICompositeUnit<SquaredUnitBuilder<TUnit1, TUnit2, TCompositeUnit>, TUnit1, TUnit2>
        where TCompositeUnit : ICompositeUnit<TCompositeUnit, TUnit1, TUnit2>
    {
        public SquaredUnitBuilder(TUnit1 unit1, TUnit2 unit2)
        {
            Squared = TCompositeUnit.Create(unit1, unit2);
        }

        public TCompositeUnit Squared { get; }

        public static SquaredUnitBuilder<TUnit1, TUnit2, TCompositeUnit> Create(TUnit1 unit1, TUnit2 unit2)
        {
            return new SquaredUnitBuilder<TUnit1, TUnit2, TCompositeUnit>(unit1, unit2);
        }
    }

    public interface ICompositeUnit<TSelf, TUnit1, TUnit2>
            where TSelf : ICompositeUnit<TSelf, TUnit1, TUnit2>
    {
        public static abstract TSelf Create(TUnit1 unit1, TUnit2 unit2);
    }

    public interface ICompositeUnitBuilder<TSelf, TUnit1, TUnit2>
        where TSelf : ICompositeUnitBuilder<TSelf, TUnit1, TUnit2>
    {
        public static abstract TSelf Create(TUnit1 unit1);
    }
}
