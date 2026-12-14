using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Power is the rate at which work is done or energy is transferred.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Power : IQuantity<Power, double, PowerUnit>,
        IDivisionOperators<Power, SolidAngle, RadiantIntensity>,
        IDivisionOperators<Power, Torque, AngularVelocity>,
        IDivisionOperators<Power, AngularVelocity, Torque>,
        IDivisionOperators<Power, ElectricPotentialDifference, ElectricCurrent>,
        IDivisionOperators<Power, ElectricCurrent, ElectricPotentialDifference>,
        IDivisionOperators<Power, Force, Velocity>,
        IDivisionOperators<Power, Velocity, Force>,
        IMultiplyOperators<Power, Time, Energy>
    {
        /// <summary>
        /// Multiplies the power by time resulting in energy
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Energy operator *(Power left, Time right)
        {
            if (ArithmeticHelper.TryGetEnergyUnit(left.Unit, right.Unit, out EnergyUnit? product))
            {
                return Energy.Of(left.Value * right.Value, product);
            }

            if (left.Unit.TryGetComponents(out EnergyUnit? energy, out TimeUnit? time))
            {
                right = right.ConvertTo(time);
                return Energy.Of(left.Value * right.Value, energy);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Energy.Of(leftBase.Value * rightBase.Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Divides the power by electric potential difference resulting in electric current
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricCurrent operator /(Power left, ElectricPotentialDifference right)
        {
            if (left.Unit.TryGetComponents(out ElectricPotentialDifferenceUnit? electricPotential, out ElectricCurrentUnit? electricCurrent))
            {
                right = right.ConvertTo(electricPotential);

                return ElectricCurrent.Of(left.Value / right.Value, electricCurrent);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricCurrent.Of(leftBase.Value / rightBase.Value, ElectricCurrentUnit.BaseUnit);
        }

        /// <summary>
        /// Divides the power by electric current resulting in electric potential difference
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricPotentialDifference operator /(Power left, ElectricCurrent right)
        {
            if (left.Unit.TryGetComponents(out ElectricPotentialDifferenceUnit? electricPotential, out ElectricCurrentUnit? electricCurrent))
            {
                right = right.ConvertTo(electricCurrent);
                return ElectricPotentialDifference.Of(left.Value / right.Value, electricPotential);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricPotentialDifference.Of(leftBase.Value / rightBase.Value, ElectricPotentialDifferenceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides the power by force resulting in velocity
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Velocity operator /(Power left, Force right)
        {
            if (left.Unit.TryGetComponents(out ForceUnit? force, out VelocityUnit? velocity))
            {
                right = right.ConvertTo(force);
                return Velocity.Of(left.Value / right.Value, velocity);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Velocity.Of(leftBase.Value / rightBase.Value, VelocityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides the power by velocity resulting in force
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Force operator /(Power left, Velocity right)
        {
            if (left.Unit.TryGetComponents(out ForceUnit? force, out VelocityUnit? velocity))
            {
                right = right.ConvertTo(velocity);
                return Force.Of(left.Value / right.Value, force);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Force.Of(leftBase.Value / rightBase.Value, ForceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a time by a power resulting in energy (W = t*P).
        /// </summary>
        public static Energy operator *(Time left, Power right)
        {
            if (ArithmeticHelper.TryGetEnergyUnit(right.Unit, left.Unit, out EnergyUnit? product))
            {
                return Energy.Of(left.Value * right.Value, product);
            }

            if (((ICompositeUnit<EnergyUnit, TimeUnit>)right.Unit).TryGetComponents(out EnergyUnit? resultUnit, out TimeUnit? leftUnit))
            {
                return Energy.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Energy.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a power by an angular velocity resulting in torque (tau = P/omega).
        /// </summary>
        public static Torque operator /(Power left, AngularVelocity right)
        {
            return Torque.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, TorqueUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a power by a torque resulting in angular velocity (omega = P/tau).
        /// </summary>
        public static AngularVelocity operator /(Power left, Torque right)
        {
            return AngularVelocity.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AngularVelocityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a radiant power by a solid angle resulting in radiant intensity (W/sr).
        /// </summary>
        public static RadiantIntensity operator /(Power left, SolidAngle right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return RadiantIntensity.Of(left.Value / right.Value, RadiantIntensityUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return RadiantIntensity.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, RadiantIntensityUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Power is the rate at which work is done or energy is transferred.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Power<TValue> : IQuantity<Power<TValue>, TValue, PowerUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Multiplies the power by time resulting in energy
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Energy<TValue> operator *(Power<TValue> left, Time<TValue> right)
        {
            if (ArithmeticHelper.TryGetEnergyUnit(left.Unit, right.Unit, out EnergyUnit? product))
            {
                return Energy<TValue>.Of(left.Value * right.Value, product);
            }

            if (left.Unit.TryGetComponents(out EnergyUnit? energy, out TimeUnit? time))
            {
                right = right.ConvertTo(time);
                return Energy<TValue>.Of(left.Value * right.Value, energy);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Energy<TValue>.Of(leftBase.Value * rightBase.Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Divides the power by electric potential difference resulting in electric current
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricCurrent<TValue> operator /(Power<TValue> left, ElectricPotentialDifference<TValue> right)
        {
            if (left.Unit.TryGetComponents(out ElectricPotentialDifferenceUnit? electricPotential, out ElectricCurrentUnit? electricCurrent))
            {
                right = right.ConvertTo(electricPotential);

                return ElectricCurrent<TValue>.Of(left.Value / right.Value, electricCurrent);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricCurrent<TValue>.Of(leftBase.Value / rightBase.Value, ElectricCurrentUnit.BaseUnit);
        }

        /// <summary>
        /// Divides the power by electric current resulting in electric potential difference
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricPotentialDifference<TValue> operator /(Power<TValue> left, ElectricCurrent<TValue> right)
        {
            if (left.Unit.TryGetComponents(out ElectricPotentialDifferenceUnit? electricPotential, out ElectricCurrentUnit? electricCurrent))
            {
                right = right.ConvertTo(electricCurrent);
                return ElectricPotentialDifference<TValue>.Of(left.Value / right.Value, electricPotential);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricPotentialDifference<TValue>.Of(leftBase.Value / rightBase.Value, ElectricPotentialDifferenceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides the power by force resulting in velocity
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Velocity<TValue> operator /(Power<TValue> left, Force<TValue> right)
        {
            if (left.Unit.TryGetComponents(out ForceUnit? force, out VelocityUnit? velocity))
            {
                right = right.ConvertTo(force);
                return Velocity<TValue>.Of(left.Value / right.Value, velocity);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Velocity<TValue>.Of(leftBase.Value / rightBase.Value, VelocityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides the power by velocity resulting in force
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Force<TValue> operator /(Power<TValue> left, Velocity<TValue> right)
        {
            if (left.Unit.TryGetComponents(out ForceUnit? force, out VelocityUnit? velocity))
            {
                right = right.ConvertTo(velocity);
                return Force<TValue>.Of(left.Value / right.Value, force);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Force<TValue>.Of(leftBase.Value / rightBase.Value, ForceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a time by a power resulting in energy (W = t*P).
        /// </summary>
        public static Energy<TValue> operator *(Time<TValue> left, Power<TValue> right)
        {
            if (ArithmeticHelper.TryGetEnergyUnit(right.Unit, left.Unit, out EnergyUnit? product))
            {
                return Energy<TValue>.Of(left.Value * right.Value, product);
            }

            if (((ICompositeUnit<EnergyUnit, TimeUnit>)right.Unit).TryGetComponents(out EnergyUnit? resultUnit, out TimeUnit? leftUnit))
            {
                return Energy<TValue>.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Energy<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a power by an angular velocity resulting in torque (tau = P/omega).
        /// </summary>
        public static Torque<TValue> operator /(Power<TValue> left, AngularVelocity<TValue> right)
        {
            return Torque<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, TorqueUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a power by a torque resulting in angular velocity (omega = P/tau).
        /// </summary>
        public static AngularVelocity<TValue> operator /(Power<TValue> left, Torque<TValue> right)
        {
            return AngularVelocity<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AngularVelocityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a radiant power by a solid angle resulting in radiant intensity (W/sr).
        /// </summary>
        public static RadiantIntensity<TValue> operator /(Power<TValue> left, SolidAngle<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return RadiantIntensity<TValue>.Of(left.Value / right.Value, RadiantIntensityUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return RadiantIntensity<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, RadiantIntensityUnit.BaseUnit);
        }
    }
}
