using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Magnetic field strength is a measure of the intensity of a magnetic field, defined as the amount of magnetomotive force per unit length of a magnetic circuit.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct MagneticFieldStrength : IQuantity<MagneticFieldStrength, double, MagneticFieldStrengthUnit>,
        IMultiplyOperators<MagneticFieldStrength, Length, ElectricCurrent>
    {

        /// <summary>
        /// Multiplies a magnetic field strength by a length resulting in electric current (Ampere law, A/m * m = A).
        /// </summary>
        public static ElectricCurrent operator *(MagneticFieldStrength left, Length right)
        {
            return ElectricCurrent.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricCurrentUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a length by a magnetic field strength resulting in electric current (Ampere law, m * A/m = A).
        /// </summary>
        public static ElectricCurrent operator *(Length left, MagneticFieldStrength right)
        {
            return ElectricCurrent.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricCurrentUnit.BaseUnit);
        }
    }
}
