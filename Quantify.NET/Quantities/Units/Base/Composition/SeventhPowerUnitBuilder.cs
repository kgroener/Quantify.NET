using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;
using System;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    /// <summary>
    /// Represents a unit raised to the seventh power.
    /// </summary>
    /// <typeparam name="TUnit1"></typeparam>
    /// <typeparam name="TUnit2"></typeparam>
    /// <typeparam name="TCompositeUnit"></typeparam>
    public class SeventhPowerUnitBuilder<TUnit1, TUnit2, TCompositeUnit> : ICompositeUnit<TUnit1, TUnit2>
        where TCompositeUnit : ICompositeUnit<TUnit1, TUnit2>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SeventhPowerUnitBuilder{TUnit1, TUnit2, TCompositeUnit}"/> class.
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        protected SeventhPowerUnitBuilder(TUnit1 unit1, TUnit2 unit2)
        {
            ToTheSeventhPower = (TCompositeUnit)TCompositeUnit.CreateFrom(unit1, unit2);
        }

        /// <summary>
        /// Gets the unit raised to the seventh power.
        /// </summary>
        public TCompositeUnit ToTheSeventhPower { get; }

        /// <summary>
        /// Creates a new instance of <see cref="SeventhPowerUnitBuilder{TUnit1, TUnit2, TCompositeUnit}"/> from the given units.
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <returns></returns>
        public static ICompositeUnit<TUnit1, TUnit2> CreateFrom(TUnit1 unit1, TUnit2 unit2)
        {
            return new SeventhPowerUnitBuilder<TUnit1, TUnit2, TCompositeUnit>(unit1, unit2);
        }

        bool ICompositeUnit<TUnit1, TUnit2>.TryGetComponents([NotNullWhen(true)] out TUnit1? unit1, [NotNullWhen(true)] out TUnit2? unit2)
        {
            throw new NotSupportedException();
        }

    }

    /// <summary>
    /// Represents a unit raised to the seventh power.
    /// </summary>
    /// <typeparam name="TUnit"></typeparam>
    /// <typeparam name="TCompositeUnit"></typeparam>
    public class SeventhPowerUnitBuilder<TUnit, TCompositeUnit> : SeventhPowerUnitBuilder<None, TUnit, TCompositeUnit>
        where TCompositeUnit : ICompositeUnit<None, TUnit>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SeventhPowerUnitBuilder{TUnit, TCompositeUnit}"/> class.
        /// </summary>
        /// <param name="unit2"></param>
        protected SeventhPowerUnitBuilder(TUnit unit2) : base(None.Unit, unit2)
        {
        }

        /// <summary>
        /// Creates a new instance of <see cref="SeventhPowerUnitBuilder{TUnit, TCompositeUnit}"/> from the given unit.
        /// </summary>
        /// <param name="unit"></param>
        public static implicit operator SeventhPowerUnitBuilder<TUnit, TCompositeUnit>(TUnit unit)
        {
            return new SeventhPowerUnitBuilder<TUnit, TCompositeUnit>(unit);
        }

    }
}
