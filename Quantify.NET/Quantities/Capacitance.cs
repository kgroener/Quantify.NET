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
        IDivisionOperators<Capacitance, ElectricCharge, ElectricPotential>,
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
                return electricCharge.WithValue(left.Value * right.Value);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricChargeUnit.SIBaseUnit.WithValue(leftBase.Value * rightBase.Value);
        }

        /// <summary>
        /// Divides the capacitance by an electric charge resulting in an electric potential
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        /// <exception cref="System.NotImplementedException"></exception>
        public static ElectricPotential operator /(Capacitance left, ElectricCharge right)
        {
            if (left.Unit.TryGetComponents(out var electricCharge, out var electricPotential))
            {
                right = right.ConvertTo(electricCharge);
                return electricPotential.WithValue(left.Value / right.Value);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricPotentialUnit.SIBaseUnit.WithValue(leftBase.Value / rightBase.Value);
        }
    }
}
