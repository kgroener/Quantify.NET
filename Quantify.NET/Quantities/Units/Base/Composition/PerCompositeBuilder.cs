using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;
using System;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    public class PerCompositeBuilder<TUnit1, TUnit2, TUnit2Builder> : ICompositeUnit<None, TUnit1>,
        ICompositeUnitBuilder<PerCompositeBuilder<TUnit1, TUnit2, TUnit2Builder>, TUnit1, TUnit2>
        where TUnit2Builder : ICompositeUnitBuilder<TUnit2Builder, TUnit1, TUnit2>
    {
        private PerCompositeBuilder(TUnit1 unit)
        {
            Per = TUnit2Builder.Create(unit);
        }

        public TUnit2Builder Per { get; }

        public static implicit operator PerCompositeBuilder<TUnit1, TUnit2, TUnit2Builder>(TUnit1 unit)
        {
            return new PerCompositeBuilder<TUnit1, TUnit2, TUnit2Builder>(unit);
        }

        /// <inheritdoc />
        public static ICompositeUnit<None, TUnit1> CreateFrom(None none, TUnit1 unit1)
        {
            return new PerCompositeBuilder<TUnit1, TUnit2, TUnit2Builder>(unit1);
        }

        bool ICompositeUnit<None, TUnit1>.TryGetComponents([NotNullWhen(true)] out None? unit1, [NotNullWhen(true)] out TUnit1? unit2)
        {
            throw new NotSupportedException();
        }

        public static PerCompositeBuilder<TUnit1, TUnit2, TUnit2Builder> Create(TUnit1 unit1)
        {
            return new PerCompositeBuilder<TUnit1, TUnit2, TUnit2Builder>(unit1);
        }
    }

    public class PerCompositeBuilder<TUnit1, TUnit2, TUnit3, TUnitBuilder> : ICompositeUnit<TUnit1, TUnit2>,
        ICompositeUnitBuilder<PerCompositeBuilder<TUnit1, TUnit2, TUnit3, TUnitBuilder>, IntermediateComposedUnit<TUnit1, TUnit2>, TUnit3>
        where TUnitBuilder : ICompositeUnitBuilder<TUnitBuilder, IntermediateComposedUnit<TUnit1, TUnit2>, TUnit3>
    {
        private PerCompositeBuilder(IntermediateComposedUnit<TUnit1, TUnit2> unit)
        {
            Per = TUnitBuilder.Create(unit);
        }

        public TUnitBuilder Per { get; }

        public static implicit operator PerCompositeBuilder<TUnit1, TUnit2, TUnit3, TUnitBuilder>(IntermediateComposedUnit<TUnit1, TUnit2> unit)
        {
            return new PerCompositeBuilder<TUnit1, TUnit2, TUnit3, TUnitBuilder>(unit);
        }

        

        /// <inheritdoc />
        public static ICompositeUnit<TUnit1, TUnit2> CreateFrom(TUnit1 unit1, TUnit2 unit2)
        {
            return new PerCompositeBuilder<TUnit1, TUnit2, TUnit3, TUnitBuilder>(
                (IntermediateComposedUnit<TUnit1, TUnit2>)IntermediateComposedUnit<TUnit1, TUnit2>.CreateFrom(unit1, unit2));
        }

        bool ICompositeUnit<TUnit1, TUnit2>.TryGetComponents([NotNullWhen(true)] out TUnit1? unit1, [NotNullWhen(true)] out TUnit2? unit2)
        {
            throw new NotSupportedException();
        }

        static PerCompositeBuilder<TUnit1, TUnit2, TUnit3, TUnitBuilder> ICompositeUnitBuilder<PerCompositeBuilder<TUnit1, TUnit2, TUnit3, TUnitBuilder>, IntermediateComposedUnit<TUnit1, TUnit2>, TUnit3>.Create(IntermediateComposedUnit<TUnit1, TUnit2> unit1)
        {
            return new PerCompositeBuilder<TUnit1, TUnit2, TUnit3, TUnitBuilder>(unit1);
        }
    }
}
