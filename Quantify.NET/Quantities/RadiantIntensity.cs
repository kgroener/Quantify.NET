using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Radiant intensity is the radiant flux emitted per unit of solid angle.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct RadiantIntensity : IQuantity<RadiantIntensity, double, RadiantIntensityUnit>,
        IMultiplyOperators<RadiantIntensity, SolidAngle, Power>
    {

        /// <summary>
        /// Multiplies a radiant intensity by a solid angle resulting in radiant power (W = W/sr * sr).
        /// </summary>
        public static Power operator *(RadiantIntensity left, SolidAngle right)
        {
            if (((ICompositeUnit<PowerUnit, SolidAngleUnit>)left.Unit).TryGetComponents(out PowerUnit? resultUnit, out SolidAngleUnit? rightUnit))
            {
                return Power.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Power.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, PowerUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a solid angle by a radiant intensity resulting in radiant power (W = sr * W/sr).
        /// </summary>
        public static Power operator *(SolidAngle left, RadiantIntensity right)
        {
            if (((ICompositeUnit<PowerUnit, SolidAngleUnit>)right.Unit).TryGetComponents(out PowerUnit? resultUnit, out SolidAngleUnit? leftUnit))
            {
                return Power.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Power.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, PowerUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a radiant power by a radiant intensity resulting in solid angle (sr = W / (W/sr)).
        /// </summary>
        public static SolidAngle operator /(Power left, RadiantIntensity right)
        {
            return SolidAngle.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, SolidAngleUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a radiant intensity by an area resulting in radiance (W/(sr*m^2)).
        /// </summary>
        public static Radiance operator /(RadiantIntensity left, Area right)
        {
            return Radiance.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, RadianceUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Radiant intensity is the radiant flux emitted per unit of solid angle.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct RadiantIntensity<TValue> : IQuantity<RadiantIntensity<TValue>, TValue, RadiantIntensityUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies a radiant intensity by a solid angle resulting in radiant power (W = W/sr * sr).
        /// </summary>
        public static Power<TValue> operator *(RadiantIntensity<TValue> left, SolidAngle<TValue> right)
        {
            if (((ICompositeUnit<PowerUnit, SolidAngleUnit>)left.Unit).TryGetComponents(out PowerUnit? resultUnit, out SolidAngleUnit? rightUnit))
            {
                return Power<TValue>.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Power<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, PowerUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a solid angle by a radiant intensity resulting in radiant power (W = sr * W/sr).
        /// </summary>
        public static Power<TValue> operator *(SolidAngle<TValue> left, RadiantIntensity<TValue> right)
        {
            if (((ICompositeUnit<PowerUnit, SolidAngleUnit>)right.Unit).TryGetComponents(out PowerUnit? resultUnit, out SolidAngleUnit? leftUnit))
            {
                return Power<TValue>.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Power<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, PowerUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a radiant power by a radiant intensity resulting in solid angle (sr = W / (W/sr)).
        /// </summary>
        public static SolidAngle<TValue> operator /(Power<TValue> left, RadiantIntensity<TValue> right)
        {
            return SolidAngle<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, SolidAngleUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a radiant intensity by an area resulting in radiance (W/(sr*m^2)).
        /// </summary>
        public static Radiance<TValue> operator /(RadiantIntensity<TValue> left, Area<TValue> right)
        {
            return Radiance<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, RadianceUnit.BaseUnit);
        }
    }
}
