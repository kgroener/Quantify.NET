using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Magnetic reluctance measures the opposition to magnetic flux in a magnetic circuit.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct MagneticReluctance : IQuantity<MagneticReluctance, double, MagneticReluctanceUnit>,
        IMultiplyOperators<MagneticReluctance, MagneticFlux, ElectricCurrent>
    {

        /// <summary>
        /// Multiplies a reluctance by a magnetic flux resulting in magnetomotive force in ampere-turns (F = R*Phi).
        /// </summary>
        public static ElectricCurrent operator *(MagneticReluctance left, MagneticFlux right)
        {
            return ElectricCurrent.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricCurrentUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a magnetic flux by a reluctance resulting in magnetomotive force in ampere-turns (F = Phi*R).
        /// </summary>
        public static ElectricCurrent operator *(MagneticFlux left, MagneticReluctance right)
        {
            return ElectricCurrent.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricCurrentUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a magnetomotive force by a reluctance resulting in magnetic flux (Phi = F/R).
        /// </summary>
        public static MagneticFlux operator /(ElectricCurrent left, MagneticReluctance right)
        {
            return MagneticFlux.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MagneticFluxUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Magnetic reluctance measures the opposition to magnetic flux in a magnetic circuit.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct MagneticReluctance<TValue> : IQuantity<MagneticReluctance<TValue>, TValue, MagneticReluctanceUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies a reluctance by a magnetic flux resulting in magnetomotive force in ampere-turns (F = R*Phi).
        /// </summary>
        public static ElectricCurrent<TValue> operator *(MagneticReluctance<TValue> left, MagneticFlux<TValue> right)
        {
            return ElectricCurrent<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricCurrentUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a magnetic flux by a reluctance resulting in magnetomotive force in ampere-turns (F = Phi*R).
        /// </summary>
        public static ElectricCurrent<TValue> operator *(MagneticFlux<TValue> left, MagneticReluctance<TValue> right)
        {
            return ElectricCurrent<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricCurrentUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a magnetomotive force by a reluctance resulting in magnetic flux (Phi = F/R).
        /// </summary>
        public static MagneticFlux<TValue> operator /(ElectricCurrent<TValue> left, MagneticReluctance<TValue> right)
        {
            return MagneticFlux<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MagneticFluxUnit.BaseUnit);
        }
    }
}