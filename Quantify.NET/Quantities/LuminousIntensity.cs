using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents the quantity of luminous intensity, the amount of light emitted in a given direction. The SI unit is the candela (cd).
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct LuminousIntensity : IQuantity<LuminousIntensity, double, LuminousIntensityUnit>,
        IMultiplyOperators<LuminousIntensity, SolidAngle, LuminousFlux>
    {
        

        /// <summary>
        /// Multiplies a luminous intensity by a solid angle resulting in luminous flux (lm = cd*sr).
        /// </summary>
        public static LuminousFlux operator *(LuminousIntensity left, SolidAngle right)
        {
            return LuminousFlux.Of(left.Value * right.Value, LuminousFluxUnit.CreateFrom(left.Unit, right.Unit).Simplify());
        }

        /// <summary>
        /// Multiplies a solid angle by a luminous intensity resulting in luminous flux (lm = sr*cd).
        /// </summary>
        public static LuminousFlux operator *(SolidAngle left, LuminousIntensity right)
        {
            return LuminousFlux.Of(left.Value * right.Value, LuminousFluxUnit.CreateFrom(right.Unit, left.Unit).Simplify());
        }

        /// <summary>
        /// Divides a luminous flux by a luminous intensity resulting in solid angle (sr = lm/cd).
        /// </summary>
        public static SolidAngle operator /(LuminousFlux left, LuminousIntensity right)
        {
            if (((ICompositeUnit<LuminousIntensityUnit, SolidAngleUnit>)left.Unit).TryGetComponents(out LuminousIntensityUnit? rightUnit, out SolidAngleUnit? resultUnit))
            {
                return SolidAngle.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return SolidAngle.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, SolidAngleUnit.BaseUnit);
        }
    }
}
