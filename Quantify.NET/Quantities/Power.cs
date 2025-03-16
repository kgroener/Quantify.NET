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
        IDivisionOperators<Power, ElectricPotentialDifference, ElectricCurrent>,
        IDivisionOperators<Power, ElectricCurrent, ElectricPotentialDifference>,
        IDivisionOperators<Power, Force, Velocity>,
        IDivisionOperators<Power, Velocity, Force>,
        IMultiplyOperators<Power, Time, Energy>,
        IDivisionOperators<Power, Energy, Time>
    {
        /// <summary>
        /// Multiplies the power by time resulting in energy
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Energy operator *(Power left, Time right)
        {
            if (left.Unit.TryGetComponents(out EnergyUnit? energy, out TimeUnit? time))
            {
                right = right.ConvertTo(time);
                return energy.WithValue(left.Value * right.Value);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return EnergyUnit.BaseUnit.WithValue(leftBase.Value * rightBase.Value);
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

                return electricCurrent.WithValue(left.Value / right.Value);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricCurrentUnit.BaseUnit.WithValue(leftBase.Value / rightBase.Value);
        }

        /// <summary>
        /// Divides the power by electric current resulting in electric potential difference
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        /// <exception cref="System.NotImplementedException"></exception>
        public static ElectricPotentialDifference operator /(Power left, ElectricCurrent right)
        {
            if (left.Unit.TryGetComponents(out ElectricPotentialDifferenceUnit? electricPotential, out ElectricCurrentUnit? electricCurrent))
            {
                right = right.ConvertTo(electricCurrent);
                return electricPotential.WithValue(left.Value / right.Value);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricPotentialDifferenceUnit.BaseUnit.WithValue(leftBase.Value / rightBase.Value);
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
                return velocity.WithValue(left.Value / right.Value);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return VelocityUnit.BaseUnit.WithValue(leftBase.Value / rightBase.Value);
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
                return force.WithValue(left.Value / right.Value);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ForceUnit.BaseUnit.WithValue(leftBase.Value / rightBase.Value);
        }

        /// <summary>
        /// Divides the energy by time resulting in power
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Time operator /(Power left, Energy right)
        {
            if (left.Unit.TryGetComponents(out EnergyUnit? energy, out TimeUnit? time))
            {
                right = right.ConvertTo(energy);
                return time.WithValue(left.Value / right.Value);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return TimeUnit.BaseUnit.WithValue(leftBase.Value / rightBase.Value);
        }
    }
}
