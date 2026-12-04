using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Permittivity is a measure of how much electric field is 'permitted' to pass through a material.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Permittivity : IQuantity<Permittivity, double, PermittivityUnit>,
        IMultiplyOperators<Permittivity, ElectricFieldStrength, ElectricDisplacementField>
    {

        /// <summary>
        /// Multiplies a permittivity by an electric field strength resulting in electric displacement field (D = eps*E).
        /// </summary>
        public static ElectricDisplacementField operator *(Permittivity left, ElectricFieldStrength right)
        {
            return ElectricDisplacementField.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricDisplacementFieldUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electric field strength by a permittivity resulting in electric displacement field (D = E*eps).
        /// </summary>
        public static ElectricDisplacementField operator *(ElectricFieldStrength left, Permittivity right)
        {
            return ElectricDisplacementField.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricDisplacementFieldUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Permittivity is a measure of how much electric field is 'permitted' to pass through a material.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Permittivity<TValue> : IQuantity<Permittivity<TValue>, TValue, PermittivityUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies a permittivity by an electric field strength resulting in electric displacement field (D = eps*E).
        /// </summary>
        public static ElectricDisplacementField<TValue> operator *(Permittivity<TValue> left, ElectricFieldStrength<TValue> right)
        {
            return ElectricDisplacementField<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricDisplacementFieldUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electric field strength by a permittivity resulting in electric displacement field (D = E*eps).
        /// </summary>
        public static ElectricDisplacementField<TValue> operator *(ElectricFieldStrength<TValue> left, Permittivity<TValue> right)
        {
            return ElectricDisplacementField<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricDisplacementFieldUnit.BaseUnit);
        }
    }
}