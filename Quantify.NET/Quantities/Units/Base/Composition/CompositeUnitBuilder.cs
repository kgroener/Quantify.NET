using Quantify.NET.Contracts;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    public class CompositeUnitBuilder<TUnit1, TUnit1Builder, TUnit2, TUnit2Builder>
        where TUnit1Builder : ICompositeUnitBuilder<TUnit1Builder, None, TUnit1>
        where TUnit2Builder : ICompositeUnitBuilder<TUnit2Builder, TUnit1, TUnit2>
    {
        private CompositeUnitBuilder(TUnit1 unit)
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
        where TUnit1 : IUnitMetadata<TUnit1>
        where TUnit2 : IUnitMetadata<TUnit2>
    {
        private SquaredUnitBuilder(TUnit1 unit1, TUnit2 unit2)
        {
            Squared = TCompositeUnit.Create(unit1, unit2);
        }

        public TCompositeUnit Squared { get; }

        public static SquaredUnitBuilder<TUnit1, TUnit2, TCompositeUnit> Create(TUnit1 unit1, TUnit2 unit2)
        {
            return new SquaredUnitBuilder<TUnit1, TUnit2, TCompositeUnit>(unit1, unit2);
        }

        public (TUnit1, TUnit2) Expand()
        {
            return Squared.Expand();
        }
    }

    public interface ICompositeUnit<TSelf, TUnit1, TUnit2>
        where TSelf : ICompositeUnit<TSelf, TUnit1, TUnit2>
        where TUnit1 : IUnitMetadata<TUnit1>
        where TUnit2 : IUnitMetadata<TUnit2>
    {
        public static abstract TSelf Create(TUnit1 unit1, TUnit2 unit2);

        //public static IEnumerable<TSelf> GetUnits()
        //{
        //    foreach (var unit in TUnit1.Units)
        //    {
        //        foreach (var unit2 in TUnit2.Units)
        //        {
        //            yield return TSelf.Create(unit, unit2);
        //        }
        //    }
        //}

       

        public (TUnit1, TUnit2) Expand();
    }

    public interface ICompositeUnitBuilder<out TSelf, in TUnit1, TUnit2>
        where TSelf : ICompositeUnitBuilder<TSelf, TUnit1, TUnit2>
    {
        public static abstract TSelf Create(TUnit1 unit1);
    }

}
