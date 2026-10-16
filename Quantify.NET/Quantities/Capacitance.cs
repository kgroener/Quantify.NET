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
        IMultiplyOperators<Capacitance, ElectricPotential, ElectricCharge>,
        IMultiplyOperators<Capacitance, ElectricalResistance, Time>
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

        /// <summary>
        /// Multiplies an electric potential by a capacitance resulting in an electric charge (Q = C·V).
        /// </summary>
        public static ElectricCharge operator *(ElectricPotential left, Capacitance right) => right * left;

        /// <summary>
        /// Multiplies a capacitance by an electrical resistance resulting in the RC time constant (τ = R·C, F·Ω = s).
        /// </summary>
        public static Time operator *(Capacitance left, ElectricalResistance right)
        {
            return Time.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, TimeUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electrical resistance by a capacitance resulting in the RC time constant (τ = R·C).
        /// </summary>
        public static Time operator *(ElectricalResistance left, Capacitance right) => right * left;
    }

    /// <summary>
    /// Capacitance is the ability of a body to store an electrical charge.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Capacitance<TValue> : IQuantity<Capacitance<TValue>, TValue, CapacitanceUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Multiplies the capacitance by an electric potential resulting in an electric charge
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricCharge<TValue> operator *(Capacitance<TValue> left, ElectricPotential<TValue> right)
        {
            if (left.Unit.TryGetComponents(out var electricCharge, out var electricPotential))
            {
                right = right.ConvertTo(electricPotential);
                return ElectricCharge<TValue>.Of(left.Value * right.Value, electricCharge);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricCharge<TValue>.Of(leftBase.Value * rightBase.Value, ElectricChargeUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electric potential by a capacitance resulting in an electric charge (Q = C·V).
        /// </summary>
        public static ElectricCharge<TValue> operator *(ElectricPotential<TValue> left, Capacitance<TValue> right) => right * left;

        /// <summary>
        /// Multiplies a capacitance by an electrical resistance resulting in the RC time constant (τ = R·C, F·Ω = s).
        /// </summary>
        public static Time<TValue> operator *(Capacitance<TValue> left, ElectricalResistance<TValue> right)
        {
            return Time<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, TimeUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electrical resistance by a capacitance resulting in the RC time constant (τ = R·C).
        /// </summary>
        public static Time<TValue> operator *(ElectricalResistance<TValue> left, Capacitance<TValue> right) => right * left;
    }
}
