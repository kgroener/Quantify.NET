using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Magnetic moment represents the strength and orientation of a magnetic source.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct MagneticMoment : IQuantity<MagneticMoment, double, MagneticMomentUnit>,
        IMultiplyOperators<MagneticMoment, MagneticFluxDensity, Torque>,
        IDivisionOperators<MagneticMoment, ElectricCurrent, Area>,
        IDivisionOperators<MagneticMoment, Area, ElectricCurrent>
    {

        /// <summary>
        /// Divides a magnetic moment by an area resulting in electric current (I = m/A).
        /// </summary>
        public static ElectricCurrent operator /(MagneticMoment left, Area right)
        {
            if (((ICompositeUnit<ElectricCurrentUnit, AreaUnit>)left.Unit).TryGetComponents(out ElectricCurrentUnit? resultUnit, out AreaUnit? rightUnit))
            {
                return ElectricCurrent.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return ElectricCurrent.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricCurrentUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a magnetic moment by an electric current resulting in area (A = m/I).
        /// </summary>
        public static Area operator /(MagneticMoment left, ElectricCurrent right)
        {
            if (((ICompositeUnit<ElectricCurrentUnit, AreaUnit>)left.Unit).TryGetComponents(out ElectricCurrentUnit? rightUnit, out AreaUnit? resultUnit))
            {
                return Area.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Area.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AreaUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a magnetic moment by a magnetic flux density resulting in maximum torque magnitude (tau = m*B).
        /// </summary>
        public static Torque operator *(MagneticMoment left, MagneticFluxDensity right)
        {
            return Torque.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, TorqueUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a magnetic flux density by a magnetic moment resulting in maximum torque magnitude (tau = B*m).
        /// </summary>
        public static Torque operator *(MagneticFluxDensity left, MagneticMoment right)
        {
            return Torque.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, TorqueUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a magnetic moment by a volume resulting in magnetization (M = m/V).
        /// </summary>
        public static Magnetization operator /(MagneticMoment left, Volume right)
        {
            return Magnetization.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MagnetizationUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Magnetic moment represents the strength and orientation of a magnetic source.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct MagneticMoment<TValue> : IQuantity<MagneticMoment<TValue>, TValue, MagneticMomentUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Divides a magnetic moment by an area resulting in electric current (I = m/A).
        /// </summary>
        public static ElectricCurrent<TValue> operator /(MagneticMoment<TValue> left, Area<TValue> right)
        {
            if (((ICompositeUnit<ElectricCurrentUnit, AreaUnit>)left.Unit).TryGetComponents(out ElectricCurrentUnit? resultUnit, out AreaUnit? rightUnit))
            {
                return ElectricCurrent<TValue>.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return ElectricCurrent<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricCurrentUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a magnetic moment by an electric current resulting in area (A = m/I).
        /// </summary>
        public static Area<TValue> operator /(MagneticMoment<TValue> left, ElectricCurrent<TValue> right)
        {
            if (((ICompositeUnit<ElectricCurrentUnit, AreaUnit>)left.Unit).TryGetComponents(out ElectricCurrentUnit? rightUnit, out AreaUnit? resultUnit))
            {
                return Area<TValue>.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Area<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AreaUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a magnetic moment by a magnetic flux density resulting in maximum torque magnitude (tau = m*B).
        /// </summary>
        public static Torque<TValue> operator *(MagneticMoment<TValue> left, MagneticFluxDensity<TValue> right)
        {
            return Torque<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, TorqueUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a magnetic flux density by a magnetic moment resulting in maximum torque magnitude (tau = B*m).
        /// </summary>
        public static Torque<TValue> operator *(MagneticFluxDensity<TValue> left, MagneticMoment<TValue> right)
        {
            return Torque<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, TorqueUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a magnetic moment by a volume resulting in magnetization (M = m/V).
        /// </summary>
        public static Magnetization<TValue> operator /(MagneticMoment<TValue> left, Volume<TValue> right)
        {
            return Magnetization<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MagnetizationUnit.BaseUnit);
        }
    }
}