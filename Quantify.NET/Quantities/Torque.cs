using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Torque is a measure of the force that can cause an object to rotate about an axis.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Torque : IQuantity<Torque, double, TorqueUnit>,
        IDivisionOperators<Torque, Force, Length>,
        IDivisionOperators<Torque, Length, Force>,
        IMultiplyOperators<Torque, Angle, Energy>
    {

        /// <summary>
        /// Multiplies a torque by a rotation angle resulting in work (W = tau*theta, theta in radians).
        /// </summary>
        public static Energy operator *(Torque left, Angle right)
        {
            return Energy.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a rotation angle by a torque resulting in work (W = theta*tau, theta in radians).
        /// </summary>
        public static Energy operator *(Angle left, Torque right)
        {
            return Energy.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a torque by a lever arm length resulting in force (F = tau/r).
        /// </summary>
        public static Force operator /(Torque left, Length right)
        {
            if (((ICompositeUnit<ForceUnit, LengthUnit>)left.Unit).TryGetComponents(out ForceUnit? resultUnit, out LengthUnit? rightUnit))
            {
                return Force.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Force.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ForceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a torque by a force resulting in lever arm length (r = tau/F).
        /// </summary>
        public static Length operator /(Torque left, Force right)
        {
            if (((ICompositeUnit<ForceUnit, LengthUnit>)left.Unit).TryGetComponents(out ForceUnit? rightUnit, out LengthUnit? resultUnit))
            {
                return Length.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Length.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, LengthUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Torque is a measure of the force that can cause an object to rotate about an axis.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Torque<TValue> : IQuantity<Torque<TValue>, TValue, TorqueUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies a torque by a rotation angle resulting in work (W = tau*theta, theta in radians).
        /// </summary>
        public static Energy<TValue> operator *(Torque<TValue> left, Angle<TValue> right)
        {
            return Energy<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a rotation angle by a torque resulting in work (W = theta*tau, theta in radians).
        /// </summary>
        public static Energy<TValue> operator *(Angle<TValue> left, Torque<TValue> right)
        {
            return Energy<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a torque by a lever arm length resulting in force (F = tau/r).
        /// </summary>
        public static Force<TValue> operator /(Torque<TValue> left, Length<TValue> right)
        {
            if (((ICompositeUnit<ForceUnit, LengthUnit>)left.Unit).TryGetComponents(out ForceUnit? resultUnit, out LengthUnit? rightUnit))
            {
                return Force<TValue>.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Force<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ForceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a torque by a force resulting in lever arm length (r = tau/F).
        /// </summary>
        public static Length<TValue> operator /(Torque<TValue> left, Force<TValue> right)
        {
            if (((ICompositeUnit<ForceUnit, LengthUnit>)left.Unit).TryGetComponents(out ForceUnit? rightUnit, out LengthUnit? resultUnit))
            {
                return Length<TValue>.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Length<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, LengthUnit.BaseUnit);
        }
    }
}
