using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents the electrical impedance, a measure of opposition to alternating current in a circuit.
    /// </summary>
    /// <remarks>Impedance is a complex quantity that combines resistance and reactance, and is typically
    /// measured in ohms (Ω). This type provides functionality for working with impedance values, including unit
    /// conversions and arithmetic operations.</remarks>
    [GeneratedQuantity]
    public readonly partial struct Impedance : IQuantity<Impedance, double, ImpedanceUnit>,
        IMultiplyOperators<Impedance, ElectricCurrent, ElectricPotentialDifference>
    {

        /// <summary>
        /// Multiplies an impedance magnitude by an electric current amplitude resulting in voltage amplitude (|V| = |Z|*|I|).
        /// </summary>
        public static ElectricPotentialDifference operator *(Impedance left, ElectricCurrent right)
        {
            return ElectricPotentialDifference.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricPotentialDifferenceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electric current amplitude by an impedance magnitude resulting in voltage amplitude (|V| = |I|*|Z|).
        /// </summary>
        public static ElectricPotentialDifference operator *(ElectricCurrent left, Impedance right)
        {
            return ElectricPotentialDifference.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricPotentialDifferenceUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Represents the electrical impedance, a measure of opposition to alternating current in a circuit.
    /// </summary>
    /// <remarks>Impedance is a complex quantity that combines resistance and reactance, and is typically
    /// measured in ohms (Ω). This type provides functionality for working with impedance values, including unit
    /// conversions and arithmetic operations.</remarks>
    [GeneratedQuantity]
    public readonly partial struct Impedance<TValue> : IQuantity<Impedance<TValue>, TValue, ImpedanceUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies an impedance magnitude by an electric current amplitude resulting in voltage amplitude (|V| = |Z|*|I|).
        /// </summary>
        public static ElectricPotentialDifference<TValue> operator *(Impedance<TValue> left, ElectricCurrent<TValue> right)
        {
            return ElectricPotentialDifference<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricPotentialDifferenceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electric current amplitude by an impedance magnitude resulting in voltage amplitude (|V| = |I|*|Z|).
        /// </summary>
        public static ElectricPotentialDifference<TValue> operator *(ElectricCurrent<TValue> left, Impedance<TValue> right)
        {
            return ElectricPotentialDifference<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricPotentialDifferenceUnit.BaseUnit);
        }
    }
}
