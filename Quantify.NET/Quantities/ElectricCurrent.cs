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
            return ElectricCharge.Of(left.Value * right.Value, ElectricChargeUnit.CreateFrom(left.Unit, right.Unit));
        }

        /// <summary>
        ///    Multiplies the electric current by electric potential difference resulting in power
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Power operator *(ElectricCurrent left, ElectricPotentialDifference right)
        {
            return Power.Of(left.Value * right.Value, PowerUnit.CreateFrom(right.Unit, left.Unit));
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
            return ElectricCurrentDensity.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricCurrentDensityUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a time by an electric current resulting in electric charge (Q = t*I).
        /// </summary>
        public static ElectricCharge operator *(Time left, ElectricCurrent right)
        {
            return ElectricCharge.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricChargeUnit.BaseUnit);
        }
    }
}
