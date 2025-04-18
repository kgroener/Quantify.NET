using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    ///     Electric potential, not to be confused with <see cref="Voltage" /> or <see cref="ElectricPotentialDifference" />,
    ///     is defined as the amount of energy or work needed per unit of electric charge to move the charge from a reference
    ///     point to a specific point in an electric field.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricPotential : IQuantity<ElectricPotential, double, ElectricPotentialUnit, ElectricPotentialDifference, ElectricPotentialDifferenceUnit>
    {
    }

    /// <summary>
    ///     A difference in <see cref="ElectricPotential" />>
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricPotentialDifference : IQuantity<ElectricPotentialDifference, double, ElectricPotentialDifferenceUnit>,
        IMultiplyOperators<ElectricPotentialDifference, ElectricCurrent, Power>,
        IDivisionOperators<ElectricPotentialDifference, ElectricCurrent, ElectricalResistance>
    {
        /// <summary>
        ///    Multiplies the electric potential difference by electric current resulting in power
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Power operator *(ElectricPotentialDifference left, ElectricCurrent right)
        {
            return Power.Of(left.Value * right.Value, PowerUnit.CreateFrom(left.Unit, right.Unit));
        }

        /// <summary>
        ///   Divides the electric potential difference by electric current resulting in electrical resistance
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricalResistance operator /(ElectricPotentialDifference left, ElectricCurrent right)
        {
            var baseLeft = left.ConvertToBaseUnit();
            var baseRight = right.ConvertToBaseUnit();

            return ElectricalResistance.Of(baseLeft.Value / baseRight.Value, ElectricalResistanceUnit.BaseUnit);
        }

        /// <summary>
        ///     Implicitly converts this quantity to the voltage type
        /// </summary>
        /// <param name="v"></param>
        public static implicit operator Voltage(ElectricPotentialDifference v)
        {
            return new Voltage(v.Value, v.Unit);
        }
    }

    /// <summary>
    ///     Voltage is commonly used to describe an <see cref="ElectricPotentialDifference" />
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Voltage : IQuantity<Voltage, double, ElectricPotentialDifferenceUnit>
    {
        /// <summary>
        ///     Implicitly converts this quantity to the electric potential difference type
        /// </summary>
        /// <param name="v"></param>
        public static implicit operator ElectricPotentialDifference(Voltage v)
        {
            return new ElectricPotentialDifference(v.Value, v.Unit);
        }
    }
}
