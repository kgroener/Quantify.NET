using System;
using System.Globalization;
using System.Numerics;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Contracts;
using Quantify.NET.Values;

namespace Quantify.NET.Quantities.Base.Contracts
{
    /// <summary>
    ///    Represents a quantity with a value and a unit
    /// </summary>
    /// <typeparam name="TSelf"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <typeparam name="TUnit"></typeparam>
    /// <typeparam name="TDelta"></typeparam>
    /// <typeparam name="TDeltaUnit"></typeparam>
    public interface IQuantity<TSelf, TValue, TUnit, TDelta, TDeltaUnit> :
        IQuantity<TValue>,
        IComparisonOperators<TSelf, TSelf, bool>,
        IMultiplyOperators<TSelf, TValue, TSelf>,
        IDivisionOperators<TSelf, TValue, TSelf>,
        IDivisionOperators<TSelf, TSelf, Ratio<TSelf, TValue>>,
        IAdditionOperators<TSelf, TDelta, TSelf>,
        ISubtractionOperators<TSelf, TDelta, TSelf>,
        IEquatable<TSelf>,
        IComparable<TSelf>,
        ISpanFormattable,
        IParsable<TSelf>
        where TSelf : struct, IQuantity<TSelf, TValue, TUnit, TDelta, TDeltaUnit>
        where TDelta : struct, IQuantity<TDelta, TValue, TDeltaUnit>
        where TUnit : class, IUnit<TUnit>, IUnitMetadata<TUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
        where TDeltaUnit : class, IUnit<TDeltaUnit>, IUnitMetadata<TDeltaUnit>
    {
        /// <summary>
        ///     The unit of this quantity
        /// </summary>
        new TUnit Unit { get; }

        /// <summary>
        /// Create a new quantity with the specified value and unit
        /// </summary>
        /// <param name="value"></param>
        /// <param name="unit"></param>
        /// <returns></returns>
        public static abstract TSelf Of(TValue value, TUnit unit);

        /// <summary>
        ///     Explicitly converts this quantity to the value type
        /// </summary>
        /// <param name="self"></param>
        public static abstract explicit operator TValue(TSelf self);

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
        ///     Checks if this quantity has the same value to the other when converted to the same unit.
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        bool IsSameAs(TSelf other);

        /// <summary>
        ///     Converts the quantity to a string using the specified format
        /// </summary>
        /// <param name="format"></param>
        /// <returns></returns>
        string ToString(string? format);

        /// <summary>
        ///     Converts the quantity to a string using the specified culture
        /// </summary>
        /// <param name="culture"></param>
        /// <returns></returns>
        string ToString(CultureInfo culture);

        /// <summary>
        ///     Converts the quantity to a string using the specified format and culture
        /// </summary>
        /// <param name="format"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        string ToString(string? format, CultureInfo culture);
    }

    /// <summary>
    ///   Represents a quantity with a value and a unit
    /// </summary>
    /// <typeparam name="TSelf"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <typeparam name="TUnit"></typeparam>
    public interface IQuantity<TSelf, TValue, TUnit> : IQuantity<TSelf, TValue, TUnit, TSelf, TUnit>
        where TSelf : struct, IQuantity<TSelf, TValue, TUnit>
        where TUnit : class, IUnit<TUnit>, IUnitMetadata<TUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
    }

    /// <summary>
    ///  Represents a quantity with a value and a unit
    /// </summary>
    /// <typeparam name="TValue"></typeparam>
    public interface IQuantity<out TValue>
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