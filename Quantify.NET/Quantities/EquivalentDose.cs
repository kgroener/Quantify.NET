using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Equivalent dose is a measure of the biological effect of ionizing radiation.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct EquivalentDose : IQuantity<EquivalentDose, double, EquivalentDoseUnit>,
        IMultiplyOperators<EquivalentDose, Mass, Energy>
    {

        /// <summary>
        /// Multiplies an equivalent dose by a mass resulting in (weighted) energy (Sv * kg = J).
        /// </summary>
        public static Energy operator *(EquivalentDose left, Mass right)
        {
            if (((ICompositeUnit<EnergyUnit, MassUnit>)left.Unit).TryGetComponents(out EnergyUnit? resultUnit, out MassUnit? rightUnit))
            {
                return Energy.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Energy.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a mass by an equivalent dose resulting in (weighted) energy (kg * Sv = J).
        /// </summary>
        public static Energy operator *(Mass left, EquivalentDose right)
        {
            if (((ICompositeUnit<EnergyUnit, MassUnit>)right.Unit).TryGetComponents(out EnergyUnit? resultUnit, out MassUnit? leftUnit))
            {
                return Energy.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Energy.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Equivalent dose is a measure of the biological effect of ionizing radiation.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct EquivalentDose<TValue> : IQuantity<EquivalentDose<TValue>, TValue, EquivalentDoseUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies an equivalent dose by a mass resulting in (weighted) energy (Sv * kg = J).
        /// </summary>
        public static Energy<TValue> operator *(EquivalentDose<TValue> left, Mass<TValue> right)
        {
            if (((ICompositeUnit<EnergyUnit, MassUnit>)left.Unit).TryGetComponents(out EnergyUnit? resultUnit, out MassUnit? rightUnit))
            {
                return Energy<TValue>.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Energy<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a mass by an equivalent dose resulting in (weighted) energy (kg * Sv = J).
        /// </summary>
        public static Energy<TValue> operator *(Mass<TValue> left, EquivalentDose<TValue> right)
        {
            if (((ICompositeUnit<EnergyUnit, MassUnit>)right.Unit).TryGetComponents(out EnergyUnit? resultUnit, out MassUnit? leftUnit))
            {
                return Energy<TValue>.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Energy<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }
    }
}
