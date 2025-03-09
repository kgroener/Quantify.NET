using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;
using System;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    /// <summary>
    /// A builder for creating squared units
    /// </summary>
    /// <typeparam name="TUnit1"></typeparam>
    /// <typeparam name="TUnit2"></typeparam>
    /// <typeparam name="TCompositeUnit"></typeparam>
    public class SquaredUnitBuilder<TUnit1, TUnit2, TCompositeUnit> : ICompositeUnit<TUnit1, TUnit2>
        where TCompositeUnit : ICompositeUnit<TUnit1, TUnit2>
    {
        /// <summary>
        /// Creates a new instance of <see cref="SquaredUnitBuilder{TUnit1, TUnit2, TCompositeUnit}"/>
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        protected SquaredUnitBuilder(TUnit1 unit1, TUnit2 unit2)
        {
            Squared = (TCompositeUnit)TCompositeUnit.CreateFrom(unit1, unit2);
        }

        /// <summary>
        /// The squared unit
        /// </summary>
        public TCompositeUnit Squared { get; }

        /// <summary>
        /// Creates a new instance of <see cref="SquaredUnitBuilder{TUnit1, TUnit2, TCompositeUnit}"/>
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <returns></returns>
        public static ICompositeUnit<TUnit1, TUnit2> CreateFrom(TUnit1 unit1, TUnit2 unit2)
        {
            return new SquaredUnitBuilder<TUnit1, TUnit2, TCompositeUnit>(unit1, unit2);
        }

        bool ICompositeUnit<TUnit1, TUnit2>.TryGetComponents([NotNullWhen(true)] out TUnit1? unit1, [NotNullWhen(true)] out TUnit2? unit2)
        {
            throw new NotSupportedException();
        }

    }

    /// <summary>
    /// A builder for creating squared units
    /// </summary>
    /// <typeparam name="TUnit"></typeparam>
    /// <typeparam name="TCompositeUnit"></typeparam>
    public class SquaredUnitBuilder<TUnit, TCompositeUnit> : SquaredUnitBuilder<None, TUnit, TCompositeUnit>
        where TCompositeUnit : ICompositeUnit<None, TUnit>
    {
        /// <summary>
        /// Creates a new instance of <see cref="SquaredUnitBuilder{TUnit, TCompositeUnit}"/>
        /// </summary>
        /// <param name="unit2"></param>
        protected SquaredUnitBuilder(TUnit unit2) : base(None.Unit, unit2)
        {
        }

        /// <summary>
        /// Creates a new instance of <see cref="SquaredUnitBuilder{TUnit, TCompositeUnit}"/>
        /// </summary>
        /// <param name="unit"></param>
        public static implicit operator SquaredUnitBuilder<TUnit, TCompositeUnit>(TUnit unit)
        {
            return new SquaredUnitBuilder<TUnit, TCompositeUnit>(unit);
        }

    }
}
