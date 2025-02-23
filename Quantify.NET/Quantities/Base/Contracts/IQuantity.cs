using Quantify.NET.Quantities.Units.Base.Contracts;
using System;

namespace Quantify.NET.Quantities.Base.Contracts
{
    public interface IQuantity<TSelf, TUnit> : IQuantity, IFormattable
        where TSelf : IQuantity<TSelf, TUnit>,
        IQuantityMetadata<TSelf, TUnit>
        where TUnit : IUnit<TUnit, TSelf>,
        IUnitMetadata<TUnit>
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

    public interface IQuantity
    {
        /// <summary>
        ///     The value of the quantity
        /// </summary>
        double Value { get; }

        /// <summary>
        ///     The unit of the quantity
        /// </summary>
        string Unit { get; }
    }  
}