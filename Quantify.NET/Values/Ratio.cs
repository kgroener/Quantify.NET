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
        [SetsRequiredMembers]
        public Ratio(T value)
        {
            Value = value;
        }

        public T Value { get; init; }

        public static implicit operator T(Ratio<TQuantity, T> ratio)
        {
            return ratio.Value;
        }

        public static implicit operator Ratio<T>(Ratio<TQuantity, T> ratio)
        {
            return new Ratio<T>(ratio.Value);
        }
    }

    public readonly record struct Ratio<T>
        where T : struct, IFloatingPoint<T>
    {
        [SetsRequiredMembers]
        public Ratio(T value)
        {
            Value = value;
        }

        public T Value { get; init; }

        public static implicit operator T(Ratio<T> ratio)
        {
            return ratio.Value;
        }
    }
}
