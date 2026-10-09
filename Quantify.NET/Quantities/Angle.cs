using Quantify.NET.Quantities.Base;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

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
}
