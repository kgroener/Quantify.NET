using System;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Values
{
    /// <summary>
    ///     Represents a ratio between two of the same quantity
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="TQuantity"></typeparam>
    [Obsolete("Use the Quantify.NET.Quantities.Ratio<T> quantity instead.")]
    public readonly record struct Ratio<TQuantity, T>
        where T : struct, IFloatingPoint<T>, IPowerFunctions<T>
        where TQuantity : IQuantity<T>
    {
        /// <summary>
        ///   Creates a new ratio
        /// </summary>
        /// <param name="value"></param>
        [SetsRequiredMembers]
        public Ratio(T value)
        {
            Value = value;
        }

        /// <summary>
        ///    The value of the ratio
        /// </summary>
        public T Value { get; init; }

        /// <summary>
        ///    Implicitly converts the ratio to the value
        /// </summary>
        /// <param name="ratio"></param>

        public static implicit operator T(Ratio<TQuantity, T> ratio)
        {
            return ratio.Value;
        }

        /// <summary>
        ///   Implicitly converts the value to a ratio of unspecified quantity
        /// </summary>
        /// <param name="ratio"></param>
        public static implicit operator Ratio<T>(Ratio<TQuantity, T> ratio)
        {
            return new Ratio<T>(ratio.Value);
        }

        /// <summary>
        ///   Implicitly converts a <see cref="Quantities.Ratio{T}"/> quantity to a unitless ratio, by converting it to the base ratio unit
        /// </summary>
        /// <param name="ratio"></param>
        public static implicit operator Ratio<TQuantity, T>(Quantities.Ratio<T> ratio)
        {
            return new Ratio<TQuantity, T>(ratio.ConvertTo(RatioUnit.BaseUnit).Value);
        }
    }

    /// <summary>
    ///    Represents a ratio
    /// </summary>
    /// <typeparam name="T"></typeparam>
    [Obsolete("Use the Quantify.NET.Quantities.Ratio<T> quantity instead.")]
    public readonly record struct Ratio<T>
        where T : struct, IFloatingPoint<T>, IPowerFunctions<T>
    {
        /// <summary>
        ///   Creates a new ratio
        /// </summary>
        /// <param name="value"></param>
        [SetsRequiredMembers]
        public Ratio(T value)
        {
            Value = value;
        }

        /// <summary>
        ///   The value of the ratio
        /// </summary>
        public T Value { get; init; }

        /// <summary>
        ///  Implicitly converts the ratio to the value
        /// </summary>
        /// <param name="ratio"></param>
        public static implicit operator T(Ratio<T> ratio)
        {
            return ratio.Value;
        }

        /// <summary>
        ///   Implicitly converts a <see cref="Quantities.Ratio{T}"/> quantity to a unitless ratio, by converting it to the base ratio unit
        /// </summary>
        /// <param name="ratio"></param>
        public static implicit operator Ratio<T>(Quantities.Ratio<T> ratio)
        {
            return new Ratio<T>(ratio.ConvertTo(RatioUnit.BaseUnit).Value);
        }
    }
}
