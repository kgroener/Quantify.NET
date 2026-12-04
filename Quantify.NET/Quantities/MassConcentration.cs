using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents a Mass concentration measurement, typically used to express the ratio of a solute's Mass to the
    /// total Mass of a solution.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct MassConcentration : IQuantity<MassConcentration, double, MassConcentrationUnit>,
        IMultiplyOperators<MassConcentration, Mass, Mass>
    {

        /// <summary>
        /// Multiplies a mass fraction by a total mass resulting in the component mass (m_i = w_i*m).
        /// </summary>
        public static Mass operator *(MassConcentration left, Mass right)
        {
            if (((ICompositeUnit<MassUnit, MassUnit>)left.Unit).TryGetComponents(out MassUnit? resultUnit, out MassUnit? rightUnit))
            {
                return Mass.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Mass.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MassUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Represents a Mass concentration measurement, typically used to express the ratio of a solute's Mass to the
    /// total Mass of a solution.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct MassConcentration<TValue> : IQuantity<MassConcentration<TValue>, TValue, MassConcentrationUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies a mass fraction by a total mass resulting in the component mass (m_i = w_i*m).
        /// </summary>
        public static Mass<TValue> operator *(MassConcentration<TValue> left, Mass<TValue> right)
        {
            if (((ICompositeUnit<MassUnit, MassUnit>)left.Unit).TryGetComponents(out MassUnit? resultUnit, out MassUnit? rightUnit))
            {
                return Mass<TValue>.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Mass<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MassUnit.BaseUnit);
        }
    }
}
