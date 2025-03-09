using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System;
using System.Diagnostics.CodeAnalysis;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    /// <summary>
    /// Represents a cubed unit builder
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
    /// Represents a cubed unit builder
    /// </summary>
    /// <typeparam name="TUnit"></typeparam>
    /// <typeparam name="TCompositeUnit"></typeparam>
    public class CubedUnitBuilder<TUnit, TCompositeUnit> : CubedUnitBuilder<None, TUnit, TCompositeUnit>
        where TCompositeUnit : ICompositeUnit<None, TUnit>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CubedUnitBuilder{TUnit, TCompositeUnit}"/> class.
        /// </summary>
        /// <param name="unit"></param>
        public CubedUnitBuilder(TUnit unit) : base(None.Unit, unit)
        {
        }

        /// <summary>
        /// Creates a new instance of <see cref="CubedUnitBuilder{TUnit, TCompositeUnit}"/> from the given unit.
        /// </summary>
        /// <param name="unit"></param>
        /// <returns></returns>
        public static ICompositeUnit<None, TUnit> Create(TUnit unit)
        {
            return new CubedUnitBuilder<TUnit, TCompositeUnit>(unit);
        }

        /// <summary>
        /// Implicitly converts the specified unit to a cubed unit builder.
        /// </summary>
        /// <param name="unit"></param>

        public static implicit operator CubedUnitBuilder<TUnit, TCompositeUnit>(TUnit unit)
        {
            return new CubedUnitBuilder<TUnit, TCompositeUnit>(unit);
        }
    }
}
