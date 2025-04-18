using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    /// <summary>
    ///     Represents a cubed unit builder
    /// </summary>
    /// <typeparam name="TUnit"></typeparam>
    /// <typeparam name="TCompositeUnit"></typeparam>
    public class CubedUnitBuilder<TUnit, TCompositeUnit> : CubedUnitBuilder<None, TUnit, TCompositeUnit>
        where TCompositeUnit : ICompositeUnit<None, TUnit>
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="CubedUnitBuilder{TUnit, TCompositeUnit}" /> class.
        /// </summary>
        /// <param name="unit"></param>
        public CubedUnitBuilder(TUnit unit) : base(None.Unit, unit)
        {
        }

        /// <summary>
        ///     Creates a new instance of <see cref="CubedUnitBuilder{TUnit, TCompositeUnit}" /> from the given unit.
        /// </summary>
        /// <param name="unit"></param>
        /// <returns></returns>
        public static ICompositeUnit<None, TUnit> Create(TUnit unit)
        {
            return new CubedUnitBuilder<TUnit, TCompositeUnit>(unit);
        }

        /// <summary>
        ///     Implicitly converts the specified unit to a cubed unit builder.
        /// </summary>
        /// <param name="unit"></param>
        public static implicit operator CubedUnitBuilder<TUnit, TCompositeUnit>(TUnit unit)
        {
            return new CubedUnitBuilder<TUnit, TCompositeUnit>(unit);
        }
    }

    /// <summary>
    ///     Represents a cubed unit builder
    /// </summary>
    /// <typeparam name="TUnit1"></typeparam>
    /// <typeparam name="TUnit2"></typeparam>
    /// <typeparam name="TCompositeUnit"></typeparam>
    public class CubedUnitBuilder<TUnit1, TUnit2, TCompositeUnit> : ICompositeUnit<TUnit1, TUnit2>
        where TCompositeUnit : ICompositeUnit<TUnit1, TUnit2>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CubedUnitBuilder{TUnit1, TUnit2, TCompositeUnit}"/> class.
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        protected CubedUnitBuilder(TUnit1 unit1, TUnit2 unit2)
        {
            Cubed = (TCompositeUnit)TCompositeUnit.CreateFrom(unit1, unit2);
        }

        /// <summary>
        /// Gets the cubed unit
        /// </summary>
        public TCompositeUnit Cubed { get; }

        /// <summary>
        /// Creates a new instance of <see cref="CubedUnitBuilder{TUnit1, TUnit2, TCompositeUnit}"/> from the given units.
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <returns></returns>
        public static ICompositeUnit<TUnit1, TUnit2> CreateFrom(TUnit1 unit1, TUnit2 unit2)
        {
            return new CubedUnitBuilder<TUnit1, TUnit2, TCompositeUnit>(unit1, unit2);
        }

        bool ICompositeUnit<TUnit1, TUnit2>.TryGetComponents([NotNullWhen(true)] out TUnit1? unit1, [NotNullWhen(true)] out TUnit2? unit2)
        {
            throw new NotSupportedException();
        }
    }

    /// <summary>
    ///     Represents a cubed unit builder
    /// </summary>
    /// <typeparam name="TUnit1"></typeparam>
    /// <typeparam name="TUnit2"></typeparam>
    /// <typeparam name="TUnit3"></typeparam>
    /// <typeparam name="TCompositeUnit"></typeparam>
    public class CubedUnitBuilder<TUnit1, TUnit2, TUnit3, TCompositeUnit> : ICompositeUnit<TUnit1, TUnit2, TUnit3>
        where TCompositeUnit : ICompositeUnit<TUnit1, TUnit2, TUnit3>
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="CubedUnitBuilder{TUnit1, TUnit2, TCompositeUnit}" /> class.
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <param name="unit3"></param>
        protected CubedUnitBuilder(TUnit1 unit1, TUnit2 unit2, TUnit3 unit3)
        {
            Cubed = (TCompositeUnit)TCompositeUnit.CreateFrom(unit1, unit2, unit3);
        }

        /// <summary>
        ///     Gets the cubed unit
        /// </summary>
        public TCompositeUnit Cubed { get; }

        /// <summary>
        ///     Creates a new instance of <see cref="CubedUnitBuilder{TUnit1, TUnit2, TUnit3, TCompositeUnit}" /> from the given
        ///     units.
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <param name="unit3"></param>
        /// <returns></returns>
        public static ICompositeUnit<TUnit1, TUnit2, TUnit3> CreateFrom(TUnit1 unit1, TUnit2 unit2, TUnit3 unit3)
        {
            return new CubedUnitBuilder<TUnit1, TUnit2, TUnit3, TCompositeUnit>(unit1, unit2, unit3);
        }

        bool ICompositeUnit<TUnit1, TUnit2, TUnit3>.TryGetComponents([NotNullWhen(true)] out TUnit1? unit1, [NotNullWhen(true)] out TUnit2? unit2, [NotNullWhen(true)] out TUnit3? unit3)
        {
            throw new NotSupportedException();
        }

        /// <inheritdoc />
        public static ICompositeUnit<IntermediateComposedUnit<TUnit1, TUnit2>, TUnit3> CreateFrom(IntermediateComposedUnit<TUnit1, TUnit2> unit1, TUnit3 unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<TUnit1, TUnit2>? unit1, [NotNullWhen(true)] out TUnit3? unit2)
        {
            throw new NotSupportedException();
        }
    }

    /// <summary>
    /// A builder for creating cubed units
    /// </summary>
    /// <typeparam name="TUnit1"></typeparam>
    /// <typeparam name="TUnit2"></typeparam>
    /// <typeparam name="TUnit3"></typeparam>
    /// <typeparam name="TUnit4"></typeparam>
    /// <typeparam name="TCompositeUnit"></typeparam>
    public class CubedUnitBuilder<TUnit1, TUnit2, TUnit3, TUnit4, TCompositeUnit> : ICompositeUnit<TUnit1, TUnit2, TUnit3, TUnit4>
        where TCompositeUnit : ICompositeUnit<TUnit1, TUnit2, TUnit3, TUnit4>
    {
        /// <summary>
        /// Creates a new instance of <see cref="CubedUnitBuilder{TUnit1, TUnit2, TCompositeUnit}"/>
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <param name="unit3"></param>
        /// <param name="unit4"></param>
        protected CubedUnitBuilder(TUnit1 unit1, TUnit2 unit2, TUnit3 unit3, TUnit4 unit4)
        {
            Cubed = (TCompositeUnit)TCompositeUnit.CreateFrom(unit1, unit2, unit3, unit4);
        }

        /// <summary>
        /// The cubed unit
        /// </summary>
        public TCompositeUnit Cubed { get; }

        /// <summary>
        /// Creates a new instance of <see cref="CubedUnitBuilder{TUnit1, TUnit2, TCompositeUnit}"/>
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <param name="unit3"></param>
        /// <param name="unit4"></param>
        /// <returns></returns>
        public static ICompositeUnit<TUnit1, TUnit2, TUnit3, TUnit4> CreateFrom(TUnit1 unit1, TUnit2 unit2, TUnit3 unit3, TUnit4 unit4)
        {
            return new CubedUnitBuilder<TUnit1, TUnit2, TUnit3, TUnit4, TCompositeUnit>(unit1, unit2, unit3, unit4);
        }

        /// <inheritdoc/>
        public static ICompositeUnit<IntermediateComposedUnit<TUnit1, TUnit2, TUnit3>, TUnit4> CreateFrom(IntermediateComposedUnit<TUnit1, TUnit2, TUnit3> unit1, TUnit4 unit2)
        {
            return new CubedUnitBuilder<TUnit1, TUnit2, TUnit3, TUnit4, TCompositeUnit>(unit1.Unit1, unit1.Unit2, unit1.Unit3, unit2);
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
