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

    /// <summary>
    /// Normal volume flow is the movement of a normal volume (a volume specified at normal conditions, 0 °C and 1 atm) per unit of time.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct NormalVolumeFlow : IQuantity<NormalVolumeFlow, double, VolumeFlowUnit<NormalConditions>>,
        IMultiplyOperators<NormalVolumeFlow, Time, NormalVolume>
    {
        /// <summary>
        /// Multiplies a normal volume flow by a time resulting in normal volume (V = Q*t).
        /// </summary>
        public static NormalVolume operator *(NormalVolumeFlow left, Time right)
        {
            if (left.Unit.TryGetComponents(out VolumeUnit<NormalConditions>? resultUnit, out TimeUnit? rightUnit))
            {
                return NormalVolume.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit);
            }

            return NormalVolume.Of(left.ConvertToSIUnit().Value * right.ConvertToSIUnit().Value, VolumeUnit<NormalConditions>.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies a time by a normal volume flow resulting in normal volume (V = t*Q).
        /// </summary>
        public static NormalVolume operator *(Time left, NormalVolumeFlow right)
        {
            if (right.Unit.TryGetComponents(out VolumeUnit<NormalConditions>? resultUnit, out TimeUnit? leftUnit))
            {
                return NormalVolume.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit);
            }

            return NormalVolume.Of(left.ConvertToSIUnit().Value * right.ConvertToSIUnit().Value, VolumeUnit<NormalConditions>.SIBaseUnit);
        }

        /// <summary>
        /// Converts a normal volume flow to the standard volume flow of the same (ideal) gas flow (Qₛ = Qₙ · (pₙ / pₛ) · (Tₛ / Tₙ)).
        /// </summary>
        public static explicit operator StandardVolumeFlow(NormalVolumeFlow volumeFlow)
        {
            return StandardVolumeFlow.Of(volumeFlow.Value * UnitConditions.GetVolumeRatio<NormalConditions, StandardConditions>(), volumeFlow.Unit.BaseForm.Standard());
        }
    }

    /// <summary>
    /// Normal volume flow is the movement of a normal volume (a volume specified at normal conditions, 0 °C and 1 atm) per unit of time.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct NormalVolumeFlow<TValue> : IQuantity<NormalVolumeFlow<TValue>, TValue, VolumeFlowUnit<NormalConditions>>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Multiplies a normal volume flow by a time resulting in normal volume (V = Q*t).
        /// </summary>
        public static NormalVolume<TValue> operator *(NormalVolumeFlow<TValue> left, Time<TValue> right)
        {
            if (left.Unit.TryGetComponents(out VolumeUnit<NormalConditions>? resultUnit, out TimeUnit? rightUnit))
            {
                return NormalVolume<TValue>.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit);
            }

            return NormalVolume<TValue>.Of(left.ConvertToSIUnit().Value * right.ConvertToSIUnit().Value, VolumeUnit<NormalConditions>.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies a time by a normal volume flow resulting in normal volume (V = t*Q).
        /// </summary>
        public static NormalVolume<TValue> operator *(Time<TValue> left, NormalVolumeFlow<TValue> right)
        {
            if (right.Unit.TryGetComponents(out VolumeUnit<NormalConditions>? resultUnit, out TimeUnit? leftUnit))
            {
                return NormalVolume<TValue>.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit);
            }

            return NormalVolume<TValue>.Of(left.ConvertToSIUnit().Value * right.ConvertToSIUnit().Value, VolumeUnit<NormalConditions>.SIBaseUnit);
        }

        /// <summary>
        /// Converts a normal volume flow to the standard volume flow of the same (ideal) gas flow (Qₛ = Qₙ · (pₙ / pₛ) · (Tₛ / Tₙ)).
        /// </summary>
        public static explicit operator StandardVolumeFlow<TValue>(NormalVolumeFlow<TValue> volumeFlow)
        {
            return StandardVolumeFlow<TValue>.Of(volumeFlow.Value * TValue.CreateChecked(UnitConditions.GetVolumeRatio<NormalConditions, StandardConditions>()), volumeFlow.Unit.BaseForm.Standard());
        }
    }

    /// <summary>
    /// Standard volume flow is the movement of a standard volume (a volume specified at standard conditions, 20 °C and 1 atm) per unit of time.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct StandardVolumeFlow : IQuantity<StandardVolumeFlow, double, VolumeFlowUnit<StandardConditions>>,
        IMultiplyOperators<StandardVolumeFlow, Time, StandardVolume>
    {
        /// <summary>
        /// Multiplies a standard volume flow by a time resulting in standard volume (V = Q*t).
        /// </summary>
        public static StandardVolume operator *(StandardVolumeFlow left, Time right)
        {
            if (left.Unit.TryGetComponents(out VolumeUnit<StandardConditions>? resultUnit, out TimeUnit? rightUnit))
            {
                return StandardVolume.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit);
            }

            return StandardVolume.Of(left.ConvertToSIUnit().Value * right.ConvertToSIUnit().Value, VolumeUnit<StandardConditions>.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies a time by a standard volume flow resulting in standard volume (V = t*Q).
        /// </summary>
        public static StandardVolume operator *(Time left, StandardVolumeFlow right)
        {
            if (right.Unit.TryGetComponents(out VolumeUnit<StandardConditions>? resultUnit, out TimeUnit? leftUnit))
            {
                return StandardVolume.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit);
            }

            return StandardVolume.Of(left.ConvertToSIUnit().Value * right.ConvertToSIUnit().Value, VolumeUnit<StandardConditions>.SIBaseUnit);
        }

        /// <summary>
        /// Converts a standard volume flow to the normal volume flow of the same (ideal) gas flow (Qₙ = Qₛ · (pₛ / pₙ) · (Tₙ / Tₛ)).
        /// </summary>
        public static explicit operator NormalVolumeFlow(StandardVolumeFlow volumeFlow)
        {
            return NormalVolumeFlow.Of(volumeFlow.Value * UnitConditions.GetVolumeRatio<StandardConditions, NormalConditions>(), volumeFlow.Unit.BaseForm.Normal());
        }
    }

    /// <summary>
    /// Standard volume flow is the movement of a standard volume (a volume specified at standard conditions, 20 °C and 1 atm) per unit of time.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct StandardVolumeFlow<TValue> : IQuantity<StandardVolumeFlow<TValue>, TValue, VolumeFlowUnit<StandardConditions>>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Multiplies a standard volume flow by a time resulting in standard volume (V = Q*t).
        /// </summary>
        public static StandardVolume<TValue> operator *(StandardVolumeFlow<TValue> left, Time<TValue> right)
        {
            if (left.Unit.TryGetComponents(out VolumeUnit<StandardConditions>? resultUnit, out TimeUnit? rightUnit))
            {
                return StandardVolume<TValue>.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit);
            }

            return StandardVolume<TValue>.Of(left.ConvertToSIUnit().Value * right.ConvertToSIUnit().Value, VolumeUnit<StandardConditions>.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies a time by a standard volume flow resulting in standard volume (V = t*Q).
        /// </summary>
        public static StandardVolume<TValue> operator *(Time<TValue> left, StandardVolumeFlow<TValue> right)
        {
            if (right.Unit.TryGetComponents(out VolumeUnit<StandardConditions>? resultUnit, out TimeUnit? leftUnit))
            {
                return StandardVolume<TValue>.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit);
            }

            return StandardVolume<TValue>.Of(left.ConvertToSIUnit().Value * right.ConvertToSIUnit().Value, VolumeUnit<StandardConditions>.SIBaseUnit);
        }

        /// <summary>
        /// Converts a standard volume flow to the normal volume flow of the same (ideal) gas flow (Qₙ = Qₛ · (pₛ / pₙ) · (Tₙ / Tₛ)).
        /// </summary>
        public static explicit operator NormalVolumeFlow<TValue>(StandardVolumeFlow<TValue> volumeFlow)
        {
            return NormalVolumeFlow<TValue>.Of(volumeFlow.Value * TValue.CreateChecked(UnitConditions.GetVolumeRatio<StandardConditions, NormalConditions>()), volumeFlow.Unit.BaseForm.Normal());
        }
    }

    /// <summary>
    /// Standard volume flow is the movement of a standard volume (a volume specified at standard conditions, 20 °C and 1 atm) per unit of time.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct VolumeFlow<TValue, TConditions> : IQuantity<VolumeFlow<TValue, TConditions>, TValue, VolumeFlowUnit<TConditions>>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
        where TConditions : IUnitConditions<TConditions>
    {
        /// <summary>
        /// Converts this volume flow to the normal volume flow of the same (ideal) gas flow (Qₙ = Q · (p / pₙ) · (Tₙ / T)).
        /// </summary>
        public static explicit operator NormalVolumeFlow<TValue>(VolumeFlow<TValue, TConditions> volumeFlow)
        {
            return NormalVolumeFlow<TValue>.Of(volumeFlow.Value * TValue.CreateChecked(UnitConditions.GetVolumeRatio<TConditions, NormalConditions>()), volumeFlow.Unit.BaseForm.Normal());
        }

        /// <summary>
        /// Converts this volume flow to the standard volume flow of the same (ideal) gas flow (Qₛ = Q · (p / pₛ) · (Tₛ / T)).
        /// </summary>
        public static explicit operator StandardVolumeFlow<TValue>(VolumeFlow<TValue, TConditions> volumeFlow)
        {
            return StandardVolumeFlow<TValue>.Of(volumeFlow.Value * TValue.CreateChecked(UnitConditions.GetVolumeRatio<TConditions, StandardConditions>()), volumeFlow.Unit.BaseForm.Standard());
        }
    }
}
