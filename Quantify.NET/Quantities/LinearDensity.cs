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
    /// Represents a unit of linear density, defined as mass per unit length.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct LinearDensity : IQuantity<LinearDensity, double, LinearDensityUnit>,
        IMultiplyOperators<LinearDensity, Length, Mass>
    {

        /// <summary>
        /// Multiplies a linear density by a length resulting in mass (m = lambda*L).
        /// </summary>
        public static Mass operator *(LinearDensity left, Length right)
        {
            if (((ICompositeUnit<MassUnit, LengthUnit>)left.Unit).TryGetComponents(out MassUnit? resultUnit, out LengthUnit? rightUnit))
            {
                return Mass.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Mass.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MassUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a length by a linear density resulting in mass (m = L*lambda).
        /// </summary>
        public static Mass operator *(Length left, LinearDensity right)
        {
            if (((ICompositeUnit<MassUnit, LengthUnit>)right.Unit).TryGetComponents(out MassUnit? resultUnit, out LengthUnit? leftUnit))
            {
                return Mass.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Mass.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MassUnit.BaseUnit);
        }
    }
}
