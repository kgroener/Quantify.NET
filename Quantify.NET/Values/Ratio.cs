using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Quantify.NET.Quantities.Base.Contracts;

namespace Quantify.NET.Values
{
    /// <summary>
    ///     Represents a ratio between two of the same quantity
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="TQuantity"></typeparam>
    public readonly record struct Ratio<TQuantity, T>
        where T : struct, IFloatingPoint<T>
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
    }

    /// <summary>
    ///    Represents a ratio
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public readonly record struct Ratio<T>
        where T : struct, IFloatingPoint<T>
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
    }
}
