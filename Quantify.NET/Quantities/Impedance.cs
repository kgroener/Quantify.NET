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
    public readonly partial struct Impedance : IQuantity<Impedance, double, ImpedanceUnit>
    {
    }
}
