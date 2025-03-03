using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Numerics;

namespace Quantify.NET.Quantities.Base.Contracts
{
    public interface IQuantity<TSelf, TUnit> : IQuantity<TSelf, double, TUnit>, IFormattable
        where TSelf : IQuantity<TSelf, TUnit>, IQuantity<TSelf, double, TUnit>, IQuantityMetadata<TSelf, double, TUnit>
        where TUnit : IUnit<TUnit>,
        IUnitMetadata<TUnit>
    {
    }

    public interface IQuantity<TSelf, TValue, TUnit> : IQuantity<TValue>, IFormattable
        where TSelf : IQuantity<TSelf, TValue, TUnit>,
        IQuantityMetadata<TSelf, TValue, TUnit>
        where TUnit : IUnit<TUnit>,
        IUnitMetadata<TUnit>
        where TValue : IFloatingPoint<TValue>
    {
        /// <summary>
        ///     The unit of the quantity
        /// </summary>
        new TUnit Unit { get; }

        /// <summary>
        ///     Converts this quantity to the specified unit
        /// </summary>
        /// <param name="unit"></param>
        /// <returns></returns>
        TSelf ConvertTo(TUnit unit);

        /// <summary>
        ///     Checks if this quantity has the same value to the other when converted to the same unit.
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        bool IsSameAs(TSelf other);
    }

    public interface IQuantity<TValue> : IQuantity
        where TValue : IFloatingPoint<TValue>
    {
        /// <summary>
        ///     The value of the quantity
        /// </summary>
        TValue Value { get; }
    }

    public interface IQuantity
    {
        /// <summary>
        ///     The unit of the quantity
        /// </summary>
        string Unit { get; }
    }
}