using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Permeability is a measure of how easily a material allows magnetic field lines to pass through it.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Permeability : IQuantity<Permeability, double, PermeabilityUnit>,
        IMultiplyOperators<Permeability, MagneticFieldStrength, MagneticFluxDensity>
    {

        /// <summary>
        /// Multiplies a permeability by a magnetic field strength resulting in magnetic flux density (B = mu*H).
        /// </summary>
        public static MagneticFluxDensity operator *(Permeability left, MagneticFieldStrength right)
        {
            return MagneticFluxDensity.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MagneticFluxDensityUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a magnetic field strength by a permeability resulting in magnetic flux density (B = H*mu).
        /// </summary>
        public static MagneticFluxDensity operator *(MagneticFieldStrength left, Permeability right)
        {
            return MagneticFluxDensity.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MagneticFluxDensityUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Permeability is a measure of how easily a material allows magnetic field lines to pass through it.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Permeability<TValue> : IQuantity<Permeability<TValue>, TValue, PermeabilityUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies a permeability by a magnetic field strength resulting in magnetic flux density (B = mu*H).
        /// </summary>
        public static MagneticFluxDensity<TValue> operator *(Permeability<TValue> left, MagneticFieldStrength<TValue> right)
        {
            return MagneticFluxDensity<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MagneticFluxDensityUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a magnetic field strength by a permeability resulting in magnetic flux density (B = H*mu).
        /// </summary>
        public static MagneticFluxDensity<TValue> operator *(MagneticFieldStrength<TValue> left, Permeability<TValue> right)
        {
            return MagneticFluxDensity<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MagneticFluxDensityUnit.BaseUnit);
        }
    }
}