using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Angular momentum is the product of the moment of inertia and the angular velocity of an object.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct AngularMomentum : IQuantity<AngularMomentum, double, AngularMomentumUnit>,
        IDivisionOperators<AngularMomentum, MomentOfInertia, AngularVelocity>,
        IDivisionOperators<AngularMomentum, AngularVelocity, MomentOfInertia>
    {
        /// <summary>
        /// Divides an angular momentum by a moment of inertia to get the angular velocity (ω = L / I).
        /// </summary>
        public static AngularVelocity operator /(AngularMomentum left, MomentOfInertia right)
        {
            var result = AngularVelocity.Of(
                left.ConvertTo(AngularMomentumUnit.SIBaseUnit).Value / right.ConvertTo(MomentOfInertiaUnit.SIBaseUnit).Value,
                AngularVelocityUnit.SIBaseUnit);

            return left.Unit.TryGetComponents(out MassUnit? _, out LengthUnit? _, out TimeUnit? time)
                ? result.ConvertTo(AngularVelocityUnit.CreateFrom(AngleUnit.Radian, time))
                : result;
        }

        /// <summary>
        /// Divides an angular momentum by an angular velocity to get the moment of inertia (I = L / ω).
        /// </summary>
        public static MomentOfInertia operator /(AngularMomentum left, AngularVelocity right)
        {
            var result = MomentOfInertia.Of(
                left.ConvertTo(AngularMomentumUnit.SIBaseUnit).Value / right.ConvertTo(AngularVelocityUnit.SIBaseUnit).Value,
                MomentOfInertiaUnit.SIBaseUnit);

            return left.Unit.TryGetComponents(out MassUnit? mass, out LengthUnit? length, out TimeUnit? _)
                ? result.ConvertTo(MomentOfInertiaUnit.CreateFrom(mass, length))
                : result;
        }
    }

    /// <summary>
    /// Angular momentum is the product of the moment of inertia and the angular velocity of an object.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct AngularMomentum<TValue> : IQuantity<AngularMomentum<TValue>, TValue, AngularMomentumUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Divides an angular momentum by a moment of inertia to get the angular velocity (ω = L / I).
        /// </summary>
        public static AngularVelocity<TValue> operator /(AngularMomentum<TValue> left, MomentOfInertia<TValue> right)
        {
            var result = AngularVelocity<TValue>.Of(
                left.ConvertTo(AngularMomentumUnit.SIBaseUnit).Value / right.ConvertTo(MomentOfInertiaUnit.SIBaseUnit).Value,
                AngularVelocityUnit.SIBaseUnit);

            return left.Unit.TryGetComponents(out MassUnit? _, out LengthUnit? _, out TimeUnit? time)
                ? result.ConvertTo(AngularVelocityUnit.CreateFrom(AngleUnit.Radian, time))
                : result;
        }

        /// <summary>
        /// Divides an angular momentum by an angular velocity to get the moment of inertia (I = L / ω).
        /// </summary>
        public static MomentOfInertia<TValue> operator /(AngularMomentum<TValue> left, AngularVelocity<TValue> right)
        {
            var result = MomentOfInertia<TValue>.Of(
                left.ConvertTo(AngularMomentumUnit.SIBaseUnit).Value / right.ConvertTo(AngularVelocityUnit.SIBaseUnit).Value,
                MomentOfInertiaUnit.SIBaseUnit);

            return left.Unit.TryGetComponents(out MassUnit? mass, out LengthUnit? length, out TimeUnit? _)
                ? result.ConvertTo(MomentOfInertiaUnit.CreateFrom(mass, length))
                : result;
        }
    }
}
