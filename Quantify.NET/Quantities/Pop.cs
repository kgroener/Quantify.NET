using System.Numerics;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Attributes;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Pop is the sixth time derivative of position.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Pop : IQuantity<Pop, double, PopUnit>,
        IMultiplyOperators<Pop, Time, Crackle>
    {

        /// <summary>
        /// Multiplies a pop by a time resulting in crackle (m/s^6 * s = m/s^5).
        /// </summary>
        public static Crackle operator *(Pop left, Time right)
        {
            return Crackle.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, CrackleUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a time by a pop resulting in crackle (s * m/s^6 = m/s^5).
        /// </summary>
        public static Crackle operator *(Time left, Pop right)
        {
            return Crackle.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, CrackleUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Pop is the sixth time derivative of position.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Pop<TValue> : IQuantity<Pop<TValue>, TValue, PopUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies a pop by a time resulting in crackle (m/s^6 * s = m/s^5).
        /// </summary>
        public static Crackle<TValue> operator *(Pop<TValue> left, Time<TValue> right)
        {
            return Crackle<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, CrackleUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a time by a pop resulting in crackle (s * m/s^6 = m/s^5).
        /// </summary>
        public static Crackle<TValue> operator *(Time<TValue> left, Pop<TValue> right)
        {
            return Crackle<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, CrackleUnit.BaseUnit);
        }
    }
}
