using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Capacitance is the ability of a body to store an electrical charge.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Capacitance : IQuantity<Capacitance, double, CapacitanceUnit>,
        IMultiplyOperators<Capacitance, ElectricPotential, ElectricCharge>
    {
        /// <summary>
        /// Multiplies the capacitance by an electric potential resulting in an electric charge
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricCharge operator *(Capacitance left, ElectricPotential right)
        {
            if (left.Unit.TryGetComponents(out var electricCharge, out var electricPotential))
            {
                right = right.ConvertTo(electricPotential);
                return ElectricCharge.Of(left.Value * right.Value, electricCharge);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricCharge.Of(leftBase.Value * rightBase.Value, ElectricChargeUnit.BaseUnit);
        }
    }
}
