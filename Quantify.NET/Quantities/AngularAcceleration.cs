using Quantify.NET.Quantities.Base;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Angular acceleration is the rate of change of angular velocity with respect to time.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct AngularAcceleration : IQuantity<AngularAcceleration, double, AngularAccelerationUnit>,
        IMultiplyOperators<AngularAcceleration, Time, AngularVelocity>
    {
        /// <summary>
        /// Multiplies an angular acceleration by a time to get the angular velocity (ω = α·t).
        /// </summary>
        public static AngularVelocity operator *(AngularAcceleration left, Time right)
        {
            if (left.Unit.TryGetComponents(out AngleUnit? angle, out TimeUnit? time))
            {
                return AngularVelocity.Of(left.Value * right.ConvertTo(time).Value, AngularVelocityUnit.CreateFrom(angle, time).Simplify());
            }

            return AngularVelocity.Of(
                left.ConvertTo(AngularAccelerationUnit.SIBaseUnit).Value * right.ConvertTo(TimeUnit.SIBaseUnit).Value,
                AngularVelocityUnit.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies a time by an angular acceleration to get the angular velocity (ω = α·t).
        /// </summary>
        public static AngularVelocity operator *(Time left, AngularAcceleration right) => right * left;
    }

    /// <summary>
    /// Angular acceleration is the rate of change of angular velocity with respect to time.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct AngularAcceleration<TValue> : IQuantity<AngularAcceleration<TValue>, TValue, AngularAccelerationUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Multiplies an angular acceleration by a time to get the angular velocity (ω = α·t).
        /// </summary>
        public static AngularVelocity<TValue> operator *(AngularAcceleration<TValue> left, Time<TValue> right)
        {
            if (left.Unit.TryGetComponents(out AngleUnit? angle, out TimeUnit? time))
            {
                return AngularVelocity<TValue>.Of(left.Value * right.ConvertTo(time).Value, AngularVelocityUnit.CreateFrom(angle, time).Simplify());
            }

            return AngularVelocity<TValue>.Of(
                left.ConvertTo(AngularAccelerationUnit.SIBaseUnit).Value * right.ConvertTo(TimeUnit.SIBaseUnit).Value,
                AngularVelocityUnit.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies a time by an angular acceleration to get the angular velocity (ω = α·t).
        /// </summary>
        public static AngularVelocity<TValue> operator *(Time<TValue> left, AngularAcceleration<TValue> right) => right * left;
    }
}
