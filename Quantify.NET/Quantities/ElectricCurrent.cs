using Quantify.NET.Quantities.Base;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    ///     Represents the quantity of electric current, the rate of flow of electrical charge per unit time. The SI unit is
    ///     the ampere (A).
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricCurrent : IQuantity<ElectricCurrent, double, ElectricCurrentUnit>,
        IDivisionOperators<ElectricCurrent, Length, MagneticFieldStrength>,
        IDivisionOperators<ElectricCurrent, Area, ElectricCurrentDensity>,
                                                     IMultiplyOperators<ElectricCurrent, Time, ElectricCharge>,
        IMultiplyOperators<ElectricCurrent, ElectricPotentialDifference, Power>,
        IDivisionOperators<ElectricCurrent, ElectricPotentialDifference, ElectricalConductance>
    {
        /// <summary>
        ///     Multiplies the electric current by time resulting in an electric charge
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricCharge operator *(ElectricCurrent left, Time right)
        {
            return ElectricCharge.Of(left.Value * right.Value, ElectricChargeUnit.CreateFrom(left.Unit, right.Unit).Simplify());
        }

        /// <summary>
        ///    Multiplies the electric current by electric potential difference resulting in power
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Power operator *(ElectricCurrent left, ElectricPotentialDifference right)
        {
            return Power.Of(left.Value * right.Value, PowerUnit.CreateFrom(right.Unit, left.Unit).Simplify());
        }

        /// <summary>
        ///   Divides the electric current by electric potential difference resulting in electrical conductance
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricalConductance operator /(ElectricCurrent  left, ElectricPotentialDifference right)
        {
            var baseLeft = left.ConvertToBaseUnit();
            var baseRight = right.ConvertToBaseUnit();

            return ElectricalConductance.Of(baseLeft.Value / baseRight.Value, ElectricalConductanceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric current by an area resulting in electric current density (J = I/A).
        /// </summary>
        public static ElectricCurrentDensity operator /(ElectricCurrent left, Area right)
        {
            if (right.Unit.Abbreviation.IndexOf('.') < 0)
            {
                return ElectricCurrentDensity.Of(left.Value / right.Value, ElectricCurrentDensityUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return ElectricCurrentDensity.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricCurrentDensityUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a time by an electric current resulting in electric charge (Q = t*I).
        /// </summary>
        public static ElectricCharge operator *(Time left, ElectricCurrent right)
        {
            return ElectricCharge.Of(left.Value * right.Value, ElectricChargeUnit.CreateFrom(right.Unit, left.Unit).Simplify());
        }

        /// <summary>
        /// Divides an electric current by a length resulting in magnetic field strength (A/m).
        /// </summary>
        public static MagneticFieldStrength operator /(ElectricCurrent left, Length right)
        {
            if (right.Unit.Abbreviation.IndexOf('.') < 0)
            {
                return MagneticFieldStrength.Of(left.Value / right.Value, MagneticFieldStrengthUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return MagneticFieldStrength.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MagneticFieldStrengthUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electric current by a loop area resulting in magnetic moment (m = I*A).
        /// </summary>
        public static MagneticMoment operator *(ElectricCurrent left, Area right)
        {
            return MagneticMoment.Of(left.Value * right.Value, MagneticMomentUnit.CreateFrom(left.Unit, right.Unit).Simplify());
        }

        /// <summary>
        /// Divides a magnetomotive force by a magnetic flux resulting in reluctance (R = F/Phi).
        /// </summary>
        public static MagneticReluctance operator /(ElectricCurrent left, MagneticFlux right)
        {
            return MagneticReluctance.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MagneticReluctanceUnit.BaseUnit);
        }
    }
}
