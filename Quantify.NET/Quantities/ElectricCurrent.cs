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
    }
}
