using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Velocity is the rate of change of the position of an object with respect to a frame of reference.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Velocity : IQuantity<Velocity, double, VelocityUnit>,
        IDivisionOperators<Velocity, Acceleration, Time>,
        IDivisionOperators<Velocity, Time, Acceleration>,
        IMultiplyOperators<Velocity, Time, Length>
    {
        

        /// <summary>
        /// Multiplies a velocity by a time resulting in length (s = v*t).
        /// </summary>
        public static Length operator *(Velocity left, Time right)
        {
            if (((ICompositeUnit<LengthUnit, TimeUnit>)left.Unit).TryGetComponents(out LengthUnit? resultUnit, out TimeUnit? rightUnit))
            {
                return Length.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Length.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, LengthUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a time by a velocity resulting in length (s = t*v).
        /// </summary>
        public static Length operator *(Time left, Velocity right)
        {
            if (((ICompositeUnit<LengthUnit, TimeUnit>)right.Unit).TryGetComponents(out LengthUnit? resultUnit, out TimeUnit? leftUnit))
            {
                return Length.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Length.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, LengthUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a velocity by a time resulting in acceleration (a = v/t).
        /// </summary>
        public static Acceleration operator /(Velocity left, Time right)
        {
            return Acceleration.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AccelerationUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a velocity by an acceleration resulting in time (t = v/a).
        /// </summary>
        public static Time operator /(Velocity left, Acceleration right)
        {
            return Time.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, TimeUnit.BaseUnit);
        }
    }
}
