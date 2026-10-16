using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Impulse is the integral of force with respect to time, representing the change in momentum of an object.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Impulse : IQuantity<Impulse, double, ImpulseUnit>,
        IDivisionOperators<Impulse, Velocity, Mass>,
        IDivisionOperators<Impulse, Mass, Velocity>,
        IDivisionOperators<Impulse, Force, Time>,
        IDivisionOperators<Impulse, Time, Force>
    {

        /// <summary>
        /// Divides an impulse by a time resulting in average force (F = J/t).
        /// </summary>
        public static Force operator /(Impulse left, Time right)
        {
            if (((ICompositeUnit<ForceUnit, TimeUnit>)left.Unit).TryGetComponents(out ForceUnit? resultUnit, out TimeUnit? rightUnit))
            {
                return Force.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Force.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ForceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an impulse by a force resulting in time (t = J/F).
        /// </summary>
        public static Time operator /(Impulse left, Force right)
        {
            if (((ICompositeUnit<ForceUnit, TimeUnit>)left.Unit).TryGetComponents(out ForceUnit? rightUnit, out TimeUnit? resultUnit))
            {
                return Time.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Time.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, TimeUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an impulse by a mass resulting in change of velocity (dv = J/m).
        /// </summary>
        public static Velocity operator /(Impulse left, Mass right)
        {
            return Velocity.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, VelocityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an impulse by a change of velocity resulting in mass (m = J/dv).
        /// </summary>
        public static Mass operator /(Impulse left, Velocity right)
        {
            return Mass.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MassUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Impulse is the integral of force with respect to time, representing the change in momentum of an object.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Impulse<TValue> : IQuantity<Impulse<TValue>, TValue, ImpulseUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Divides an impulse by a time resulting in average force (F = J/t).
        /// </summary>
        public static Force<TValue> operator /(Impulse<TValue> left, Time<TValue> right)
        {
            if (((ICompositeUnit<ForceUnit, TimeUnit>)left.Unit).TryGetComponents(out ForceUnit? resultUnit, out TimeUnit? rightUnit))
            {
                return Force<TValue>.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Force<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ForceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an impulse by a force resulting in time (t = J/F).
        /// </summary>
        public static Time<TValue> operator /(Impulse<TValue> left, Force<TValue> right)
        {
            if (((ICompositeUnit<ForceUnit, TimeUnit>)left.Unit).TryGetComponents(out ForceUnit? rightUnit, out TimeUnit? resultUnit))
            {
                return Time<TValue>.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Time<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, TimeUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an impulse by a mass resulting in change of velocity (dv = J/m).
        /// </summary>
        public static Velocity<TValue> operator /(Impulse<TValue> left, Mass<TValue> right)
        {
            return Velocity<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, VelocityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an impulse by a change of velocity resulting in mass (m = J/dv).
        /// </summary>
        public static Mass<TValue> operator /(Impulse<TValue> left, Velocity<TValue> right)
        {
            return Mass<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MassUnit.BaseUnit);
        }
    }
}
