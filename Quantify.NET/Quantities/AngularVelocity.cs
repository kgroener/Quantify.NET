using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Attributes;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Angular velocity is the rate of change of angular displacement with respect to time.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct AngularVelocity : IQuantity<AngularVelocity, double, AngularVelocityUnit>,
        IDivisionOperators<AngularVelocity, Time, AngularAcceleration>,
        IMultiplyOperators<AngularVelocity, Time, Angle>,
        IMultiplyOperators<AngularVelocity, MomentOfInertia, AngularMomentum>,
        IMultiplyOperators<AngularVelocity, Torque, Power>
    {
        /// <summary>
        /// Divides an angular velocity by a time to get the angular acceleration (α = ω / t).
        /// </summary>
        public static AngularAcceleration operator /(AngularVelocity left, Time right)
        {
            if (left.Unit.TryGetComponents(out AngleUnit? angle, out TimeUnit? time))
            {
                return AngularAcceleration.Of(left.Value / right.ConvertTo(time).Value, AngularAccelerationUnit.CreateFrom(angle, time).Simplify());
            }

            return AngularAcceleration.Of(
                left.ConvertTo(AngularVelocityUnit.SIBaseUnit).Value / right.ConvertTo(TimeUnit.SIBaseUnit).Value,
                AngularAccelerationUnit.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies an angular velocity by a time to get the angle (θ = ω·t).
        /// </summary>
        public static Angle operator *(AngularVelocity left, Time right)
        {
            if (left.Unit.TryGetComponents(out AngleUnit? angle, out TimeUnit? time))
            {
                return Angle.Of(left.Value * right.ConvertTo(time).Value, angle);
            }

            return Angle.Of(
                left.ConvertTo(AngularVelocityUnit.SIBaseUnit).Value * right.ConvertTo(TimeUnit.SIBaseUnit).Value,
                AngleUnit.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies a time by an angular velocity to get the angle (θ = ω·t).
        /// </summary>
        public static Angle operator *(Time left, AngularVelocity right) => right * left;

        /// <summary>
        /// Multiplies an angular velocity by a moment of inertia to get the angular momentum (L = I·ω).
        /// </summary>
        public static AngularMomentum operator *(AngularVelocity left, MomentOfInertia right)
        {
            if (left.Unit.TryGetComponents(out AngleUnit? _, out TimeUnit? time) &&
                right.Unit.TryGetComponents(out MassUnit? mass, out LengthUnit? length))
            {
                var radiansPerTime = left.ConvertTo(AngularVelocityUnit.CreateFrom(AngleUnit.Radian, time)).Value;
                return AngularMomentum.Of(radiansPerTime * right.Value, AngularMomentumUnit.CreateFrom(mass, length, time).Simplify());
            }

            return AngularMomentum.Of(
                left.ConvertTo(AngularVelocityUnit.SIBaseUnit).Value * right.ConvertTo(MomentOfInertiaUnit.SIBaseUnit).Value,
                AngularMomentumUnit.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies a moment of inertia by an angular velocity to get the angular momentum (L = I·ω).
        /// </summary>
        public static AngularMomentum operator *(MomentOfInertia left, AngularVelocity right) => right * left;

        /// <summary>
        /// Multiplies an angular velocity by a torque to get the power (P = τ·ω).
        /// </summary>
        public static Power operator *(AngularVelocity left, Torque right)
        {
            return Power.Of(
                left.ConvertTo(AngularVelocityUnit.SIBaseUnit).Value * right.ConvertTo(TorqueUnit.BaseUnit).Value,
                PowerUnit.Watt);
        }

        /// <summary>
        /// Multiplies a torque by an angular velocity to get the power (P = τ·ω).
        /// </summary>
        public static Power operator *(Torque left, AngularVelocity right) => right * left;
    }

    /// <summary>
    /// Angular velocity is the rate of change of angular displacement with respect to time.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct AngularVelocity<TValue> : IQuantity<AngularVelocity<TValue>, TValue, AngularVelocityUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Divides an angular velocity by a time to get the angular acceleration (α = ω / t).
        /// </summary>
        public static AngularAcceleration<TValue> operator /(AngularVelocity<TValue> left, Time<TValue> right)
        {
            if (left.Unit.TryGetComponents(out AngleUnit? angle, out TimeUnit? time))
            {
                return AngularAcceleration<TValue>.Of(left.Value / right.ConvertTo(time).Value, AngularAccelerationUnit.CreateFrom(angle, time).Simplify());
            }

            return AngularAcceleration<TValue>.Of(
                left.ConvertTo(AngularVelocityUnit.SIBaseUnit).Value / right.ConvertTo(TimeUnit.SIBaseUnit).Value,
                AngularAccelerationUnit.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies an angular velocity by a time to get the angle (θ = ω·t).
        /// </summary>
        public static Angle<TValue> operator *(AngularVelocity<TValue> left, Time<TValue> right)
        {
            if (left.Unit.TryGetComponents(out AngleUnit? angle, out TimeUnit? time))
            {
                return Angle<TValue>.Of(left.Value * right.ConvertTo(time).Value, angle);
            }

            return Angle<TValue>.Of(
                left.ConvertTo(AngularVelocityUnit.SIBaseUnit).Value * right.ConvertTo(TimeUnit.SIBaseUnit).Value,
                AngleUnit.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies a time by an angular velocity to get the angle (θ = ω·t).
        /// </summary>
        public static Angle<TValue> operator *(Time<TValue> left, AngularVelocity<TValue> right) => right * left;

        /// <summary>
        /// Multiplies an angular velocity by a moment of inertia to get the angular momentum (L = I·ω).
        /// </summary>
        public static AngularMomentum<TValue> operator *(AngularVelocity<TValue> left, MomentOfInertia<TValue> right)
        {
            if (left.Unit.TryGetComponents(out AngleUnit? _, out TimeUnit? time) &&
                right.Unit.TryGetComponents(out MassUnit? mass, out LengthUnit? length))
            {
                var radiansPerTime = left.ConvertTo(AngularVelocityUnit.CreateFrom(AngleUnit.Radian, time)).Value;
                return AngularMomentum<TValue>.Of(radiansPerTime * right.Value, AngularMomentumUnit.CreateFrom(mass, length, time).Simplify());
            }

            return AngularMomentum<TValue>.Of(
                left.ConvertTo(AngularVelocityUnit.SIBaseUnit).Value * right.ConvertTo(MomentOfInertiaUnit.SIBaseUnit).Value,
                AngularMomentumUnit.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies a moment of inertia by an angular velocity to get the angular momentum (L = I·ω).
        /// </summary>
        public static AngularMomentum<TValue> operator *(MomentOfInertia<TValue> left, AngularVelocity<TValue> right) => right * left;

        /// <summary>
        /// Multiplies an angular velocity by a torque to get the power (P = τ·ω).
        /// </summary>
        public static Power<TValue> operator *(AngularVelocity<TValue> left, Torque<TValue> right)
        {
            return Power<TValue>.Of(
                left.ConvertTo(AngularVelocityUnit.SIBaseUnit).Value * right.ConvertTo(TorqueUnit.BaseUnit).Value,
                PowerUnit.Watt);
        }

        /// <summary>
        /// Multiplies a torque by an angular velocity to get the power (P = τ·ω).
        /// </summary>
        public static Power<TValue> operator *(Torque<TValue> left, AngularVelocity<TValue> right) => right * left;
    }
}
