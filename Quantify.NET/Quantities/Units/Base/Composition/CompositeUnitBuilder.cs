using Quantify.NET.Quantities.Units.Base.Powers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    public class CompositeUnitBuilder<TUnit1, TPower1, TUnit1Builder, TUnit2, TPower2, TUnit2Builder>
        where TUnit1Builder : ICompositeUnitBuilder<TUnit1Builder, None, One, TUnit1, TPower1>
        where TUnit2Builder : ICompositeUnitBuilder<TUnit2Builder, TUnit1, TPower1, TUnit2, TPower2>
        where TPower1 : IUnitPower
        where TPower2 : IUnitPower
    {
        public CompositeUnitBuilder(TUnit1 unit)
        {
            Per = TUnit2Builder.Create(unit);
        }

        public TUnit2Builder Per { get; }

        public static implicit operator CompositeUnitBuilder<TUnit1, TPower1, TUnit1Builder, TUnit2, TPower2, TUnit2Builder>(TUnit1 unit)
        {
            return new CompositeUnitBuilder<TUnit1, TPower1, TUnit1Builder, TUnit2, TPower2, TUnit2Builder>(unit);
        }
    }

    public interface ICompositeUnit<TSelf, TUnit1, TPower1, TUnit2, TPower2>
            where TSelf : ICompositeUnit<TSelf, TUnit1, TPower1, TUnit2, TPower2>
        where TPower1 : IUnitPower
        where TPower2 : IUnitPower
    {
        public static abstract TSelf Create(TUnit1 unit1, TUnit2 unit2);
    }

    public interface ICompositeUnitBuilder<TSelf, TUnit1, TPower1, TUnit2, TPower2>
        where TSelf : ICompositeUnitBuilder<TSelf, TUnit1, TPower1, TUnit2, TPower2>
        where TPower1 : IUnitPower
        where TPower2 : IUnitPower
    {
        public static abstract TSelf Create(TUnit1 unit1);
    }
}
