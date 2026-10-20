using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents a volume concentration measurement, typically used to express the ratio of a solute's volume to the
    /// total volume of a solution.
    /// </summary>
    /// <remarks>Volume concentration is commonly used in scientific and engineering contexts to quantify the
    /// proportion of one substance within a mixture. This struct provides type safety and unit support for volume
    /// concentration values.</remarks>
    [GeneratedQuantity]
    public readonly partial struct VolumeConcentration : IQuantity<VolumeConcentration, double, VolumeConcentrationUnit>,
        IMultiplyOperators<VolumeConcentration, Volume, Volume>
    {

        /// <summary>
        /// Multiplies a volume fraction by a total volume resulting in the component volume (V_i = phi_i*V).
        /// </summary>
        public static Volume operator *(VolumeConcentration left, Volume right)
        {
            if (((ICompositeUnit<VolumeUnit, VolumeUnit>)left.Unit).TryGetComponents(out VolumeUnit? resultUnit, out VolumeUnit? rightUnit))
            {
                return Volume.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Volume.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, VolumeUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Represents a volume concentration measurement, typically used to express the ratio of a solute's volume to the
    /// total volume of a solution.
    /// </summary>
    /// <remarks>Volume concentration is commonly used in scientific and engineering contexts to quantify the
    /// proportion of one substance within a mixture. This struct provides type safety and unit support for volume
    /// concentration values.</remarks>
    [GeneratedQuantity]
    public readonly partial struct VolumeConcentration<TValue> : IQuantity<VolumeConcentration<TValue>, TValue, VolumeConcentrationUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies a volume fraction by a total volume resulting in the component volume (V_i = phi_i*V).
        /// </summary>
        public static Volume<TValue> operator *(VolumeConcentration<TValue> left, Volume<TValue> right)
        {
            if (((ICompositeUnit<VolumeUnit, VolumeUnit>)left.Unit).TryGetComponents(out VolumeUnit? resultUnit, out VolumeUnit? rightUnit))
            {
                return Volume<TValue>.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Volume<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, VolumeUnit.BaseUnit);
        }
    }
}
