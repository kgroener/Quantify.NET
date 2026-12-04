using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents a quantity of jerk, which is the rate of change of acceleration over time.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Jerk : IQuantity<Jerk, double, JerkUnit>,
        IDivisionOperators<Jerk, Time, Snap>,
        IMultiplyOperators<Jerk, Time, Acceleration>
    {

        /// <summary>
        /// Multiplies a jerk by a time resulting in acceleration (a = j*t).
        /// </summary>
        public static Acceleration operator *(Jerk left, Time right)
        {
            return Acceleration.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, AccelerationUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a time by a jerk resulting in acceleration (a = t*j).
        /// </summary>
        public static Acceleration operator *(Time left, Jerk right)
        {
            return Acceleration.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, AccelerationUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a jerk by a time resulting in snap (s = j/t).
        /// </summary>
        public static Snap operator /(Jerk left, Time right)
        {
            return Snap.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, SnapUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an acceleration by a jerk resulting in time (t = a/j).
        /// </summary>
        public static Time operator /(Acceleration left, Jerk right)
        {
            return Time.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, TimeUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Represents a quantity of jerk, which is the rate of change of acceleration over time.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Jerk<TValue> : IQuantity<Jerk<TValue>, TValue, JerkUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies a jerk by a time resulting in acceleration (a = j*t).
        /// </summary>
        public static Acceleration<TValue> operator *(Jerk<TValue> left, Time<TValue> right)
        {
            return Acceleration<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, AccelerationUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a time by a jerk resulting in acceleration (a = t*j).
        /// </summary>
        public static Acceleration<TValue> operator *(Time<TValue> left, Jerk<TValue> right)
        {
            return Acceleration<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, AccelerationUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a jerk by a time resulting in snap (s = j/t).
        /// </summary>
        public static Snap<TValue> operator /(Jerk<TValue> left, Time<TValue> right)
        {
            return Snap<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, SnapUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an acceleration by a jerk resulting in time (t = a/j).
        /// </summary>
        public static Time<TValue> operator /(Acceleration<TValue> left, Jerk<TValue> right)
        {
            return Time<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, TimeUnit.BaseUnit);
        }
    }
}
