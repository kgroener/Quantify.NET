using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Weight is the force exerted on an object due to gravity. Not to be confused with mass, which is the amount of matter in an object.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Weight : IQuantity<Weight, double, WeightUnit>,
        IDivisionOperators<Weight, Acceleration, Mass>,
        IDivisionOperators<Weight, Mass, Acceleration>
    {
       

        /// <summary>
        /// Divides a weight by a mass resulting in gravitational acceleration (g = W/m).
        /// </summary>
        public static Acceleration operator /(Weight left, Mass right)
        {
            if (((ICompositeUnit<MassUnit, AccelerationUnit>)left.Unit).TryGetComponents(out MassUnit? rightUnit, out AccelerationUnit? resultUnit))
            {
                return Acceleration.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Acceleration.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AccelerationUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a weight by a gravitational acceleration resulting in mass (m = W/g).
        /// </summary>
        public static Mass operator /(Weight left, Acceleration right)
        {
            if (((ICompositeUnit<MassUnit, AccelerationUnit>)left.Unit).TryGetComponents(out MassUnit? resultUnit, out AccelerationUnit? rightUnit))
            {
                return Mass.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Mass.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MassUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Weight is the force exerted on an object due to gravity. Not to be confused with mass, which is the amount of matter in an object.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Weight<TValue> : IQuantity<Weight<TValue>, TValue, WeightUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
       

        /// <summary>
        /// Divides a weight by a mass resulting in gravitational acceleration (g = W/m).
        /// </summary>
        public static Acceleration<TValue> operator /(Weight<TValue> left, Mass<TValue> right)
        {
            if (((ICompositeUnit<MassUnit, AccelerationUnit>)left.Unit).TryGetComponents(out MassUnit? rightUnit, out AccelerationUnit? resultUnit))
            {
                return Acceleration<TValue>.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Acceleration<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AccelerationUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a weight by a gravitational acceleration resulting in mass (m = W/g).
        /// </summary>
        public static Mass<TValue> operator /(Weight<TValue> left, Acceleration<TValue> right)
        {
            if (((ICompositeUnit<MassUnit, AccelerationUnit>)left.Unit).TryGetComponents(out MassUnit? resultUnit, out AccelerationUnit? rightUnit))
            {
                return Mass<TValue>.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Mass<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MassUnit.BaseUnit);
        }
    }
}
