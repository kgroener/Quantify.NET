using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Magnetic flux density is a measure of the strength of a magnetic field over a given area.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct MagneticFluxDensity : IQuantity<MagneticFluxDensity, double, MagneticFluxDensityUnit>,
        IDivisionOperators<MagneticFluxDensity, Permeability, MagneticFieldStrength>,
        IMultiplyOperators<MagneticFluxDensity, Area, MagneticFlux>
    {

        /// <summary>
        /// Multiplies a magnetic flux density by an area resulting in magnetic flux (Wb = T*m^2).
        /// </summary>
        public static MagneticFlux operator *(MagneticFluxDensity left, Area right)
        {
            if (((ICompositeUnit<MagneticFluxUnit, AreaUnit>)left.Unit).TryGetComponents(out MagneticFluxUnit? resultUnit, out AreaUnit? rightUnit))
            {
                return MagneticFlux.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return MagneticFlux.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MagneticFluxUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an area by a magnetic flux density resulting in magnetic flux (Wb = m^2*T).
        /// </summary>
        public static MagneticFlux operator *(Area left, MagneticFluxDensity right)
        {
            if (((ICompositeUnit<MagneticFluxUnit, AreaUnit>)right.Unit).TryGetComponents(out MagneticFluxUnit? resultUnit, out AreaUnit? leftUnit))
            {
                return MagneticFlux.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return MagneticFlux.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MagneticFluxUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a magnetic flux density by a permeability resulting in magnetic field strength (H = B/mu).
        /// </summary>
        public static MagneticFieldStrength operator /(MagneticFluxDensity left, Permeability right)
        {
            return MagneticFieldStrength.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MagneticFieldStrengthUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Magnetic flux density is a measure of the strength of a magnetic field over a given area.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct MagneticFluxDensity<TValue> : IQuantity<MagneticFluxDensity<TValue>, TValue, MagneticFluxDensityUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies a magnetic flux density by an area resulting in magnetic flux (Wb = T*m^2).
        /// </summary>
        public static MagneticFlux<TValue> operator *(MagneticFluxDensity<TValue> left, Area<TValue> right)
        {
            if (((ICompositeUnit<MagneticFluxUnit, AreaUnit>)left.Unit).TryGetComponents(out MagneticFluxUnit? resultUnit, out AreaUnit? rightUnit))
            {
                return MagneticFlux<TValue>.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return MagneticFlux<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MagneticFluxUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an area by a magnetic flux density resulting in magnetic flux (Wb = m^2*T).
        /// </summary>
        public static MagneticFlux<TValue> operator *(Area<TValue> left, MagneticFluxDensity<TValue> right)
        {
            if (((ICompositeUnit<MagneticFluxUnit, AreaUnit>)right.Unit).TryGetComponents(out MagneticFluxUnit? resultUnit, out AreaUnit? leftUnit))
            {
                return MagneticFlux<TValue>.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return MagneticFlux<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MagneticFluxUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a magnetic flux density by a permeability resulting in magnetic field strength (H = B/mu).
        /// </summary>
        public static MagneticFieldStrength<TValue> operator /(MagneticFluxDensity<TValue> left, Permeability<TValue> right)
        {
            return MagneticFieldStrength<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MagneticFieldStrengthUnit.BaseUnit);
        }
    }
}