using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;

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
        IDivisionOperators<TSelf, TSelf, Ratio<TValue>>,
        IAdditionOperators<TSelf, TDelta, TSelf>,
        ISubtractionOperators<TSelf, TDelta, TSelf>,
        IEquatable<TSelf>,
        IComparable<TSelf>,
        ISpanFormattable,
        ISpanParsable<TSelf>
        where TSelf : struct, IQuantity<TSelf, TValue, TUnit, TDelta, TDeltaUnit>
        where TDelta : struct, IQuantity<TDelta, TValue, TDeltaUnit, TDelta, TDeltaUnit>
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
    /// Represents a quantity with a value and a unit
    /// </summary>
    /// <typeparam name="TValue"></typeparam>
    public interface IQuantityWithUnit<out TValue>
        where TValue : struct, IFloatingPoint<TValue>
    {
        /// <summary>
        /// The value of the quantity
        /// </summary>
        TValue Value { get; }

        /// <summary>
        /// The unit of the quantity
        /// </summary>
        IUnit Unit { get; }
    }

    /// <summary>
    ///  Represents a quantity with a value and a unit
    /// </summary>
    /// <typeparam name="TValue"></typeparam>
    public interface IQuantity<out TValue> : IQuantity, IQuantityWithUnit<TValue>
        where TValue : struct, IFloatingPoint<TValue>
    {
        /// <summary>
        ///     The value of the quantity
        /// </summary>
        new TValue Value { get; }

        /// <summary>
        ///     The unit of the quantity
        /// </summary>
        [Obsolete("Use the IUnit property on IQuantityWithUnit<TValue> or TUnit typed Unit property instead.")]
        new string Unit { get; }

        /// <summary>
        /// Converts this quantity to the specified unit.
        /// </summary>
        /// <param name="unit">The unit to convert the quantity to.</param>
        /// <returns>A quantity expressed in the specified unit.</returns>
        IQuantity<TValue> ConvertTo(IUnit unit);

    }

    /// <summary>
    ///  Represents a quantity with a value and a unit
    /// </summary>
    public interface IQuantity
    {
        /// <summary>
        /// Creates a quantity from a value and its unit.   
        /// </summary>
        /// <typeparam name="TValue">The floating-point type used to represent the quantity's value.</typeparam>
        /// <param name="value">The numeric value of the quantity.</param>
        /// <param name="unit">The unit associated with the value.</param>
        /// <returns>A quantity representing the specified value in the specified unit.</returns>
        public static abstract IQuantity<TValue> Create<TValue>(TValue value, IUnit unit) where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>;

        /// <summary>
        /// Enumerates all known units for this quantity, including both declared and derived units. 
        /// Ordered by least to most complex, with declared units first, followed by derived units.
        /// </summary>
        /// <returns></returns>
        public static abstract IEnumerable<IUnit> EnumerateUnits();

        /// <summary>
        /// Tries to parse a unit of the given quantity from the given string representation.
        /// </summary>
        /// <param name="s">The string representation of the unit.</param>
        /// <param name="provider">An optional format provider.</param>
        /// <param name="unit">The parsed unit, if successful.</param>
        /// <returns>True if the unit was successfully parsed; otherwise, false.</returns>
        public static abstract bool TryParseUnit(string s, IFormatProvider? provider, out IUnit? unit);

        /// <summary>
        /// Tries to parse a quantity of the given type from the given string representation.
        /// </summary>
        /// <typeparam name="TValue">The floating-point type used to represent the quantity's value.</typeparam>
        /// <param name="s">The string representation of the quantity.</param>
        /// <param name="provider">An optional format provider.</param>
        /// <param name="quantity">The parsed quantity, if successful.</param>
        /// <returns>True if the quantity was successfully parsed; otherwise, false.</returns>
        public static abstract bool TryParse<TValue>(string s, IFormatProvider? provider, out IQuantity<TValue>? quantity) where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>;
    }
}