using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Numerics;

using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Volume flow is the movement of a volume per unit of time.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct VolumeFlow : IQuantity<VolumeFlow, double, VolumeFlowUnit>,
        IMultiplyOperators<VolumeFlow, Pressure, Power>,
        IDivisionOperators<VolumeFlow, Area, Velocity>,
        IMultiplyOperators<VolumeFlow, Density, MassFlow>,
        IMultiplyOperators<VolumeFlow, Time, Volume>
    {

        /// <summary>
        /// Multiplies a volume flow by a time resulting in volume (V = Q*t).
        /// </summary>
        public static Volume operator *(VolumeFlow left, Time right)
        {
            if (((ICompositeUnit<VolumeUnit, TimeUnit>)left.Unit).TryGetComponents(out VolumeUnit? resultUnit, out TimeUnit? rightUnit))
            {
                return Volume.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Volume.Of(left.ConvertTo(VolumeFlowUnit.SIBaseUnit).Value * right.ConvertToBaseUnit().Value, VolumeUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a time by a volume flow resulting in volume (V = t*Q).
        /// </summary>
        public static Volume operator *(Time left, VolumeFlow right)
        {
            if (((ICompositeUnit<VolumeUnit, TimeUnit>)right.Unit).TryGetComponents(out VolumeUnit? resultUnit, out TimeUnit? leftUnit))
            {
                return Volume.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Volume.Of(left.ConvertToBaseUnit().Value * right.ConvertTo(VolumeFlowUnit.SIBaseUnit).Value, VolumeUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a volume flow by a density resulting in mass flow (q = Q*rho).
        /// </summary>
        public static MassFlow operator *(VolumeFlow left, Density right)
        {
            return MassFlow.Of(left.ConvertTo(VolumeFlowUnit.SIBaseUnit).Value * right.ConvertToBaseUnit().Value, MassFlowUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a density by a volume flow resulting in mass flow (q = rho*Q).
        /// </summary>
        public static MassFlow operator *(Density left, VolumeFlow right)
        {
            return MassFlow.Of(left.ConvertToBaseUnit().Value * right.ConvertTo(VolumeFlowUnit.SIBaseUnit).Value, MassFlowUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a volume flow by a cross-sectional area resulting in mean flow velocity (v = Q/A).
        /// </summary>
        public static Velocity operator /(VolumeFlow left, Area right)
        {
            return Velocity.Of(left.ConvertTo(VolumeFlowUnit.SIBaseUnit).Value / right.ConvertToBaseUnit().Value, VelocityUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a volume flow by a pressure resulting in hydraulic power (P = Q*p).
        /// </summary>
        public static Power operator *(VolumeFlow left, Pressure right)
        {
            return Power.Of(left.ConvertTo(VolumeFlowUnit.SIBaseUnit).Value * right.ConvertToBaseUnit().Value, PowerUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a pressure by a volume flow resulting in hydraulic power (P = p*Q).
        /// </summary>
        public static Power operator *(Pressure left, VolumeFlow right)
        {
            return Power.Of(left.ConvertToBaseUnit().Value * right.ConvertTo(VolumeFlowUnit.SIBaseUnit).Value, PowerUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Volume flow is the movement of a volume per unit of time.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct VolumeFlow<TValue> : IQuantity<VolumeFlow<TValue>, TValue, VolumeFlowUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies a volume flow by a time resulting in volume (V = Q*t).
        /// </summary>
        public static Volume<TValue> operator *(VolumeFlow<TValue> left, Time<TValue> right)
        {
            if (((ICompositeUnit<VolumeUnit, TimeUnit>)left.Unit).TryGetComponents(out VolumeUnit? resultUnit, out TimeUnit? rightUnit))
            {
                return Volume<TValue>.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Volume<TValue>.Of(left.ConvertTo(VolumeFlowUnit.SIBaseUnit).Value * right.ConvertToBaseUnit().Value, VolumeUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a time by a volume flow resulting in volume (V = t*Q).
        /// </summary>
        public static Volume<TValue> operator *(Time<TValue> left, VolumeFlow<TValue> right)
        {
            if (((ICompositeUnit<VolumeUnit, TimeUnit>)right.Unit).TryGetComponents(out VolumeUnit? resultUnit, out TimeUnit? leftUnit))
            {
                return Volume<TValue>.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Volume<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertTo(VolumeFlowUnit.SIBaseUnit).Value, VolumeUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a volume flow by a density resulting in mass flow (q = Q*rho).
        /// </summary>
        public static MassFlow<TValue> operator *(VolumeFlow<TValue> left, Density<TValue> right)
        {
            return MassFlow<TValue>.Of(left.ConvertTo(VolumeFlowUnit.SIBaseUnit).Value * right.ConvertToBaseUnit().Value, MassFlowUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a density by a volume flow resulting in mass flow (q = rho*Q).
        /// </summary>
        public static MassFlow<TValue> operator *(Density<TValue> left, VolumeFlow<TValue> right)
        {
            return MassFlow<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertTo(VolumeFlowUnit.SIBaseUnit).Value, MassFlowUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a volume flow by a cross-sectional area resulting in mean flow velocity (v = Q/A).
        /// </summary>
        public static Velocity<TValue> operator /(VolumeFlow<TValue> left, Area<TValue> right)
        {
            return Velocity<TValue>.Of(left.ConvertTo(VolumeFlowUnit.SIBaseUnit).Value / right.ConvertToBaseUnit().Value, VelocityUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a volume flow by a pressure resulting in hydraulic power (P = Q*p).
        /// </summary>
        public static Power<TValue> operator *(VolumeFlow<TValue> left, Pressure<TValue> right)
        {
            return Power<TValue>.Of(left.ConvertTo(VolumeFlowUnit.SIBaseUnit).Value * right.ConvertToBaseUnit().Value, PowerUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a pressure by a volume flow resulting in hydraulic power (P = p*Q).
        /// </summary>
        public static Power<TValue> operator *(Pressure<TValue> left, VolumeFlow<TValue> right)
        {
            return Power<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertTo(VolumeFlowUnit.SIBaseUnit).Value, PowerUnit.BaseUnit);
        }
    }
}
