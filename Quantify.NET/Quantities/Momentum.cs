using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Momentum is the product of the mass and velocity of an object. 
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Momentum : IQuantity<Momentum, double, MomentumUnit>,
        IDivisionOperators<Momentum, Time, Force>,
        IDivisionOperators<Momentum, Velocity, Mass>,
        IDivisionOperators<Momentum, Mass, Velocity>
    {

        /// <summary>
        /// Divides a momentum by a mass resulting in velocity (v = p/m).
        /// </summary>
        public static Velocity operator /(Momentum left, Mass right)
        {
            return Velocity.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, VelocityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a momentum by a velocity resulting in mass (m = p/v).
        /// </summary>
        public static Mass operator /(Momentum left, Velocity right)
        {
            return Mass.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MassUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a momentum (change) by a time resulting in force (F = dp/dt).
        /// </summary>
        public static Force operator /(Momentum left, Time right)
        {
            return Force.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ForceUnit.BaseUnit);
        }
    }
}