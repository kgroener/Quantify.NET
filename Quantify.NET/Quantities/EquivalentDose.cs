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
            return Energy.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a mass by an equivalent dose resulting in (weighted) energy (kg * Sv = J).
        /// </summary>
        public static Energy operator *(Mass left, EquivalentDose right)
        {
            return Energy.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }
    }
}
