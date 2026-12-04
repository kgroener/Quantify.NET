using Quantify.NET.Quantities.Base;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Magnetic flux is the measure of the quantity of magnetism, taking into account the strength and the extent of a magnetic field.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct MagneticFlux : IQuantity<MagneticFlux, double, MagneticFluxUnit>,
        IDivisionOperators<MagneticFlux, Time, ElectricPotentialDifference>,
        IDivisionOperators<MagneticFlux, MagneticFluxDensity, Area>,
        IDivisionOperators<MagneticFlux, Area, MagneticFluxDensity>,
        IDivisionOperators<MagneticFlux, ElectricCurrent, Inductance>
    {

        /// <summary>
        /// Divides a magnetic flux by an electric current resulting in inductance (L = Phi/I).
        /// </summary>
        public static Inductance operator /(MagneticFlux left, ElectricCurrent right)
        {
            return Inductance.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, InductanceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a magnetic flux by an area resulting in magnetic flux density (T = Wb/m^2).
        /// </summary>
        public static MagneticFluxDensity operator /(MagneticFlux left, Area right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return MagneticFluxDensity.Of(left.Value / right.Value, MagneticFluxDensityUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return MagneticFluxDensity.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MagneticFluxDensityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a magnetic flux by a magnetic flux density resulting in area (m^2 = Wb/T).
        /// </summary>
        public static Area operator /(MagneticFlux left, MagneticFluxDensity right)
        {
            return Area.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AreaUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a magnetic flux (change) by a time resulting in induced electromotive force (Faraday law, V = Wb/s).
        /// </summary>
        public static ElectricPotentialDifference operator /(MagneticFlux left, Time right)
        {
            return ElectricPotentialDifference.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricPotentialDifferenceUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Magnetic flux is the measure of the quantity of magnetism, taking into account the strength and the extent of a magnetic field.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct MagneticFlux<TValue> : IQuantity<MagneticFlux<TValue>, TValue, MagneticFluxUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Divides a magnetic flux by an electric current resulting in inductance (L = Phi/I).
        /// </summary>
        public static Inductance<TValue> operator /(MagneticFlux<TValue> left, ElectricCurrent<TValue> right)
        {
            return Inductance<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, InductanceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a magnetic flux by an area resulting in magnetic flux density (T = Wb/m^2).
        /// </summary>
        public static MagneticFluxDensity<TValue> operator /(MagneticFlux<TValue> left, Area<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return MagneticFluxDensity<TValue>.Of(left.Value / right.Value, MagneticFluxDensityUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return MagneticFluxDensity<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MagneticFluxDensityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a magnetic flux by a magnetic flux density resulting in area (m^2 = Wb/T).
        /// </summary>
        public static Area<TValue> operator /(MagneticFlux<TValue> left, MagneticFluxDensity<TValue> right)
        {
            return Area<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AreaUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a magnetic flux (change) by a time resulting in induced electromotive force (Faraday law, V = Wb/s).
        /// </summary>
        public static ElectricPotentialDifference<TValue> operator /(MagneticFlux<TValue> left, Time<TValue> right)
        {
            return ElectricPotentialDifference<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricPotentialDifferenceUnit.BaseUnit);
        }
    }
}