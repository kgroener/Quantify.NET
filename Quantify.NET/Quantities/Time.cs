using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents the quantity of time, a measure of the duration of events and the intervals between them. The SI unit is the second (s).
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Time : IQuantity<Time, double, TimeUnit>
    {

    }

    /// <summary>
    /// Represents the quantity of time, a measure of the duration of events and the intervals between them. The SI unit is the second (s).
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Time<TValue> : IQuantity<Time<TValue>, TValue, TimeUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Defines an explicit conversion from <see cref="Time{TValue}"/> to <see cref="Time"/> (double). This allows for converting a Time quantity with a generic numeric type to a Time quantity with a double type.
        /// </summary>
        /// <param name="time">The Time quantity to convert.</param>
        public static explicit operator Time(Time<TValue> time)
        {
            return Time.Of(double.CreateChecked(time.Value), time.Unit);
        }

        /// <summary>
        /// Defines an explicit conversion from <see cref="Time"/> (double) to <see cref="Time{TValue}"/>. This allows for converting a Time quantity with a double type to a Time quantity with a generic numeric type.
        /// </summary>
        /// <param name="time">The Time quantity to convert.</param>
        public static explicit operator Time<TValue>(Time time)
        {
            return Time<TValue>.Of(TValue.CreateChecked(time.Value), time.Unit);
        }
    }
}
