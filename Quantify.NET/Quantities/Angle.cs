using Quantify.NET.Quantities.Base;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System.Linq;
using System.Collections.Generic;

namespace Quantify.NET.Quantities
{
    /// <summary>
    ///   The angle is a measurement of rotation of a point about a fixed point.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Angle : IQuantity<Angle, double, AngleUnit>,
                                           IDivisionOperators<Angle, Time, AngularFrequency>,
                                           IDivisionOperators<Angle, AngularFrequency, Time>,
                                           IDivisionOperators<Angle, AngularVelocity, Time>
    {
        /// <inheritdoc />
        public static AngularFrequency operator /(Angle left, Time right)
        {
            return new AngularFrequency(
                left.Value / right.Value,
                AngularFrequencyUnit.CreateFrom(left.Unit, right.Unit).Simplify());
        }

        /// <summary>
        /// Divides an angle by an angular frequency to get the time (t = θ / ω).
        /// </summary>
        public static Time operator /(Angle left, AngularFrequency right)
        {
            if (right.Unit.TryGetComponents(out AngleUnit? angle, out TimeUnit? time))
            {
                return Time.Of(left.ConvertTo(angle).Value / right.Value, time);
            }

            return Time.Of(left.ConvertTo(AngleUnit.SIBaseUnit).Value / right.ConvertTo(AngularFrequencyUnit.SIBaseUnit).Value, TimeUnit.SIBaseUnit);
        }

        /// <summary>
        /// Divides an angle by an angular velocity to get the time (t = θ / ω).
        /// </summary>
        public static Time operator /(Angle left, AngularVelocity right)
        {
            if (right.Unit.TryGetComponents(out AngleUnit? angle, out TimeUnit? time))
            {
                return Time.Of(left.ConvertTo(angle).Value / right.Value, time);
            }

            return Time.Of(left.ConvertTo(AngleUnit.SIBaseUnit).Value / right.ConvertTo(AngularVelocityUnit.SIBaseUnit).Value, TimeUnit.SIBaseUnit);
        }
    }

    /// <summary>
    ///   The angle is a measurement of rotation of a point about a fixed point.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Angle<TValue> : IQuantity<Angle<TValue>, TValue, AngleUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <inheritdoc />
        public static AngularFrequency<TValue> operator /(Angle<TValue> left, Time<TValue> right)
        {
            return new AngularFrequency<TValue>(
                left.Value / right.Value,
                AngularFrequencyUnit.CreateFrom(left.Unit, right.Unit).Simplify());
        }

        /// <summary>
        /// Divides an angle by an angular frequency to get the time (t = θ / ω).
        /// </summary>
        public static Time<TValue> operator /(Angle<TValue> left, AngularFrequency<TValue> right)
        {
            if (right.Unit.TryGetComponents(out AngleUnit? angle, out TimeUnit? time))
            {
                return Time<TValue>.Of(left.ConvertTo(angle).Value / right.Value, time);
            }

            return Time<TValue>.Of(left.ConvertTo(AngleUnit.SIBaseUnit).Value / right.ConvertTo(AngularFrequencyUnit.SIBaseUnit).Value, TimeUnit.SIBaseUnit);
        }

        /// <summary>
        /// Divides an angle by an angular velocity to get the time (t = θ / ω).
        /// </summary>
        public static Time<TValue> operator /(Angle<TValue> left, AngularVelocity<TValue> right)
        {
            if (right.Unit.TryGetComponents(out AngleUnit? angle, out TimeUnit? time))
            {
                return Time<TValue>.Of(left.ConvertTo(angle).Value / right.Value, time);
            }

            return Time<TValue>.Of(left.ConvertTo(AngleUnit.SIBaseUnit).Value / right.ConvertTo(AngularVelocityUnit.SIBaseUnit).Value, TimeUnit.SIBaseUnit);
        }
    }
}
