using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Frequency is the number of occurrences of a repeating event per unit of time.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Frequency : IQuantity<Frequency, double, FrequencyUnit>,
        IMultiplyOperators<Frequency, Length, Velocity>
    {

        /// <summary>
        /// Multiplies a frequency by a length (wavelength) resulting in velocity (v = f*lambda).
        /// </summary>
        public static Velocity operator *(Frequency left, Length right)
        {
            return Velocity.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, VelocityUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a length (wavelength) by a frequency resulting in velocity (v = lambda*f).
        /// </summary>
        public static Velocity operator *(Length left, Frequency right)
        {
            return Velocity.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, VelocityUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Frequency is the number of occurrences of a repeating event per unit of time.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Frequency<TValue> : IQuantity<Frequency<TValue>, TValue, FrequencyUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies a frequency by a length (wavelength) resulting in velocity (v = f*lambda).
        /// </summary>
        public static Velocity<TValue> operator *(Frequency<TValue> left, Length<TValue> right)
        {
            return Velocity<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, VelocityUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a length (wavelength) by a frequency resulting in velocity (v = lambda*f).
        /// </summary>
        public static Velocity<TValue> operator *(Length<TValue> left, Frequency<TValue> right)
        {
            return Velocity<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, VelocityUnit.BaseUnit);
        }
    }
}
