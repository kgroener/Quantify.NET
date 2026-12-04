using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;
using System;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    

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
    /// <typeparam name="TUnit1"></typeparam>
    /// <typeparam name="TUnit2"></typeparam>
    /// <typeparam name="TUnit3"></typeparam>
    /// <typeparam name="TCompositeUnit"></typeparam>
    public class SquaredUnitBuilder<TUnit1, TUnit2, TUnit3, TCompositeUnit> : ICompositeUnit<TUnit1, TUnit2, TUnit3>
        where TCompositeUnit : ICompositeUnit<TUnit1, TUnit2, TUnit3>
    {
        /// <summary>
        /// Creates a new instance of <see cref="SquaredUnitBuilder{TUnit1, TUnit2, TCompositeUnit}"/>
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <param name="unit3"></param>
        protected SquaredUnitBuilder(TUnit1 unit1, TUnit2 unit2, TUnit3 unit3)
        {
            Squared = (TCompositeUnit)TCompositeUnit.CreateFrom(unit1, unit2, unit3);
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
        /// <param name="unit3"></param>
        /// <returns></returns>
        public static ICompositeUnit<TUnit1, TUnit2, TUnit3> CreateFrom(TUnit1 unit1, TUnit2 unit2, TUnit3 unit3)
        {
            return new SquaredUnitBuilder<TUnit1, TUnit2, TUnit3, TCompositeUnit>(unit1, unit2, unit3);
        }

        /// <inheritdoc/>
        public static ICompositeUnit<IntermediateComposedUnit<TUnit1, TUnit2>, TUnit3> CreateFrom(IntermediateComposedUnit<TUnit1, TUnit2> unit1, TUnit3 unit2)
        {
            return new SquaredUnitBuilder<TUnit1, TUnit2, TUnit3, TCompositeUnit>(unit1.Unit1, unit1.Unit2, unit2);
        }

        bool ICompositeUnit<TUnit1, TUnit2, TUnit3>.TryGetComponents([NotNullWhen(true)] out TUnit1? unit1, [NotNullWhen(true)] out TUnit2? unit2, [NotNullWhen(true)] out TUnit3? unit3)
        {
            throw new NotImplementedException();
        }

        bool ICompositeUnit<IntermediateComposedUnit<TUnit1, TUnit2>, TUnit3>.TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<TUnit1, TUnit2>? unit1, [NotNullWhen(true)] out TUnit3? unit2)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// A builder for creating squared units
    /// </summary>
    /// <typeparam name="TUnit1"></typeparam>
    /// <typeparam name="TUnit2"></typeparam>
    /// <typeparam name="TUnit3"></typeparam>
    /// <typeparam name="TUnit4"></typeparam>
    /// <typeparam name="TCompositeUnit"></typeparam>
    public class SquaredUnitBuilder<TUnit1, TUnit2, TUnit3, TUnit4, TCompositeUnit> : ICompositeUnit<TUnit1, TUnit2, TUnit3, TUnit4>
        where TCompositeUnit : ICompositeUnit<TUnit1, TUnit2, TUnit3, TUnit4>
    {
        /// <summary>
        /// Creates a new instance of <see cref="SquaredUnitBuilder{TUnit1, TUnit2, TCompositeUnit}"/>
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <param name="unit3"></param>
        /// <param name="unit4"></param>
        protected SquaredUnitBuilder(TUnit1 unit1, TUnit2 unit2, TUnit3 unit3, TUnit4 unit4)
        {
            Squared = (TCompositeUnit)TCompositeUnit.CreateFrom(unit1, unit2, unit3, unit4);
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
        /// <param name="unit3"></param>
        /// <param name="unit4"></param>
        /// <returns></returns>
        public static ICompositeUnit<TUnit1, TUnit2, TUnit3, TUnit4> CreateFrom(TUnit1 unit1, TUnit2 unit2, TUnit3 unit3, TUnit4 unit4)
        {
            return new SquaredUnitBuilder<TUnit1, TUnit2, TUnit3, TUnit4, TCompositeUnit>(unit1, unit2, unit3, unit4);
        }

        /// <inheritdoc/>
        public static ICompositeUnit<IntermediateComposedUnit<TUnit1, TUnit2, TUnit3>, TUnit4> CreateFrom(IntermediateComposedUnit<TUnit1, TUnit2, TUnit3> unit1, TUnit4 unit2)
        {
            return new SquaredUnitBuilder<TUnit1, TUnit2, TUnit3, TUnit4, TCompositeUnit>(unit1.Unit1, unit1.Unit2, unit1.Unit3, unit2);
        }

        bool ICompositeUnit<TUnit1, TUnit2, TUnit3, TUnit4>.TryGetComponents([NotNullWhen(true)] out TUnit1? unit1, [NotNullWhen(true)] out TUnit2? unit2, [NotNullWhen(true)] out TUnit3? unit3, [NotNullWhen(true)] out TUnit4? unit4)
        {
            throw new NotImplementedException();
        }

        bool ICompositeUnit<IntermediateComposedUnit<TUnit1, TUnit2, TUnit3>, TUnit4>.TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<TUnit1, TUnit2, TUnit3>? unit1, [NotNullWhen(true)] out TUnit4? unit2)
        {
            throw new NotImplementedException();
        }
    }
}
