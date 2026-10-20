using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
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
            if (((ICompositeUnit<MassUnit, VelocityUnit>)left.Unit).TryGetComponents(out MassUnit? rightUnit, out VelocityUnit? resultUnit))
            {
                return Velocity.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Velocity.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, VelocityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a momentum by a velocity resulting in mass (m = p/v).
        /// </summary>
        public static Mass operator /(Momentum left, Velocity right)
        {
            if (((ICompositeUnit<MassUnit, VelocityUnit>)left.Unit).TryGetComponents(out MassUnit? resultUnit, out VelocityUnit? rightUnit))
            {
                return Mass.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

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

    /// <summary>
    /// Momentum is the product of the mass and velocity of an object. 
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Momentum<TValue> : IQuantity<Momentum<TValue>, TValue, MomentumUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Divides a momentum by a mass resulting in velocity (v = p/m).
        /// </summary>
        public static Velocity<TValue> operator /(Momentum<TValue> left, Mass<TValue> right)
        {
            if (((ICompositeUnit<MassUnit, VelocityUnit>)left.Unit).TryGetComponents(out MassUnit? rightUnit, out VelocityUnit? resultUnit))
            {
                return Velocity<TValue>.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Velocity<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, VelocityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a momentum by a velocity resulting in mass (m = p/v).
        /// </summary>
        public static Mass<TValue> operator /(Momentum<TValue> left, Velocity<TValue> right)
        {
            if (((ICompositeUnit<MassUnit, VelocityUnit>)left.Unit).TryGetComponents(out MassUnit? resultUnit, out VelocityUnit? rightUnit))
            {
                return Mass<TValue>.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Mass<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MassUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a momentum (change) by a time resulting in force (F = dp/dt).
        /// </summary>
        public static Force<TValue> operator /(Momentum<TValue> left, Time<TValue> right)
        {
            return Force<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ForceUnit.BaseUnit);
        }
    }
}