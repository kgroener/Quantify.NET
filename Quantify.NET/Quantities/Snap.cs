using System.Numerics;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Attributes;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Snap is the fourth time derivative of position.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Snap : IQuantity<Snap, double, SnapUnit>,
        IDivisionOperators<Snap, Time, Crackle>,
        IMultiplyOperators<Snap, Time, Jerk>
    {

        /// <summary>
        /// Multiplies a snap by a time resulting in jerk (m/s^4 * s = m/s^3).
        /// </summary>
        public static Jerk operator *(Snap left, Time right)
        {
            return Jerk.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, JerkUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a time by a snap resulting in jerk (s * m/s^4 = m/s^3).
        /// </summary>
        public static Jerk operator *(Time left, Snap right)
        {
            return Jerk.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, JerkUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a snap by a time resulting in crackle (m/s^4 / s = m/s^5).
        /// </summary>
        public static Crackle operator /(Snap left, Time right)
        {
            return Crackle.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, CrackleUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Snap is the fourth time derivative of position.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Snap<TValue> : IQuantity<Snap<TValue>, TValue, SnapUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies a snap by a time resulting in jerk (m/s^4 * s = m/s^3).
        /// </summary>
        public static Jerk<TValue> operator *(Snap<TValue> left, Time<TValue> right)
        {
            return Jerk<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, JerkUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a time by a snap resulting in jerk (s * m/s^4 = m/s^3).
        /// </summary>
        public static Jerk<TValue> operator *(Time<TValue> left, Snap<TValue> right)
        {
            return Jerk<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, JerkUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a snap by a time resulting in crackle (m/s^4 / s = m/s^5).
        /// </summary>
        public static Crackle<TValue> operator /(Snap<TValue> left, Time<TValue> right)
        {
            return Crackle<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, CrackleUnit.BaseUnit);
        }
    }
}
