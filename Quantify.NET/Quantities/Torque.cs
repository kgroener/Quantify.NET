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
            return Force.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ForceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a torque by a force resulting in lever arm length (r = tau/F).
        /// </summary>
        public static Length operator /(Torque left, Force right)
        {
            return Length.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, LengthUnit.BaseUnit);
        }
    }
}
