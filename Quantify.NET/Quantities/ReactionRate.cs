using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Reaction rate is the amount of substance converted per unit of volume per unit of time.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ReactionRate : IQuantity<ReactionRate, double, ReactionRateUnit>,
        IMultiplyOperators<ReactionRate, Time, MolarConcentration>
    {

        /// <summary>
        /// Multiplies a reaction rate by a time resulting in molar concentration change (mol/(m^3*s) * s = mol/m^3).
        /// </summary>
        public static MolarConcentration operator *(ReactionRate left, Time right)
        {
            return MolarConcentration.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MolarConcentrationUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a time by a reaction rate resulting in molar concentration change (s * mol/(m^3*s) = mol/m^3).
        /// </summary>
        public static MolarConcentration operator *(Time left, ReactionRate right)
        {
            return MolarConcentration.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MolarConcentrationUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Reaction rate is the amount of substance converted per unit of volume per unit of time.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ReactionRate<TValue> : IQuantity<ReactionRate<TValue>, TValue, ReactionRateUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies a reaction rate by a time resulting in molar concentration change (mol/(m^3*s) * s = mol/m^3).
        /// </summary>
        public static MolarConcentration<TValue> operator *(ReactionRate<TValue> left, Time<TValue> right)
        {
            return MolarConcentration<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MolarConcentrationUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a time by a reaction rate resulting in molar concentration change (s * mol/(m^3*s) = mol/m^3).
        /// </summary>
        public static MolarConcentration<TValue> operator *(Time<TValue> left, ReactionRate<TValue> right)
        {
            return MolarConcentration<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MolarConcentrationUnit.BaseUnit);
        }
    }
}
