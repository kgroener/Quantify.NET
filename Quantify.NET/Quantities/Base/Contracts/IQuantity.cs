using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Globalization;
using System.Numerics;

namespace Quantify.NET.Quantities.Base.Contracts
{
    public interface IQuantity<TSelf, TValue, TUnit> :
        IQuantity<TValue>,
        IEqualityOperators<TSelf, TSelf, bool>,
        IComparisonOperators<TSelf, TSelf, bool>,
        IComparable<TSelf>,
        IFormattable,
        IParsable<TSelf>
        where TSelf : struct, IQuantity<TSelf, TValue, TUnit>
        where TUnit : Unit<TUnit, TValue>, IUnitMetadata<TUnit>
        where TValue : struct, IFloatingPoint<TValue>
    {

        new TUnit Unit { get; }

        /// <summary>
        /// Create a new quantity with the specified value and unit
        /// </summary>
        /// <param name="value"></param>
        /// <param name="unit"></param>
        /// <returns></returns>
        public static abstract TSelf Create(TValue value, TUnit unit);

        /// <summary>
        ///     Converts this quantity to the specified unit
        /// </summary>
        /// <param name="unit"></param>
        /// <returns></returns>
        TSelf ConvertTo(TUnit unit);

        /// <summary>
        /// Converts the quantity to the base unit of the quantity.
        /// </summary>
        /// <returns></returns>
        TSelf ConvertToBaseUnit();

        /// <summary>
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool Equals(TSelf other);

        /// <summary>
        ///     Checks if this quantity has the same value to the other when converted to the same unit.
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        bool IsSameAs(TSelf other);


        string ToString(string format);
        string ToString(CultureInfo culture);
        string ToString(string format, CultureInfo culture);
    }

    public interface IQuantity<TValue>
        where TValue : struct, IFloatingPoint<TValue>
    {
        /// <summary>
        ///     The value of the quantity
        /// </summary>
        TValue Value { get; }

        /// <summary>
        ///     The unit of the quantity
        /// </summary>
        string Unit { get; }
    }
}