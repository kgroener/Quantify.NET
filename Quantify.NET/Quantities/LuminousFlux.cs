using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Numerics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Quantify.NET.Attributes;
using System.Threading.Tasks;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents a measurement of luminous flux, which quantifies the total amount of visible light emitted by a
    /// source.
    /// </summary>
    /// <remarks>Luminous flux is typically measured in lumens (lm) and is used to describe the perceived
    /// power of light. This struct provides type safety and unit association for luminous flux values in calculations
    /// and conversions.</remarks>
    [GeneratedQuantity]

    public readonly partial struct LuminousFlux : IQuantity<LuminousFlux, double, Units.LuminousFluxUnit>
    {

        /// <summary>
        /// Divides a luminous flux by an area resulting in illuminance (lx = lm/m^2).
        /// </summary>
        public static Illuminance operator /(LuminousFlux left, Area right)
        {
            return Illuminance.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, IlluminanceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a luminous flux by a solid angle resulting in luminous intensity (cd = lm/sr).
        /// </summary>
        public static LuminousIntensity operator /(LuminousFlux left, SolidAngle right)
        {
            if (((ICompositeUnit<LuminousIntensityUnit, SolidAngleUnit>)left.Unit).TryGetComponents(out LuminousIntensityUnit? resultUnit, out SolidAngleUnit? rightUnit))
            {
                return LuminousIntensity.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return LuminousIntensity.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, LuminousIntensityUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Represents a measurement of luminous flux, which quantifies the total amount of visible light emitted by a
    /// source.
    /// </summary>
    /// <remarks>Luminous flux is typically measured in lumens (lm) and is used to describe the perceived
    /// power of light. This struct provides type safety and unit association for luminous flux values in calculations
    /// and conversions.</remarks>
    [GeneratedQuantity]

    public readonly partial struct LuminousFlux<TValue> : IQuantity<LuminousFlux<TValue>, TValue, Units.LuminousFluxUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Divides a luminous flux by an area resulting in illuminance (lx = lm/m^2).
        /// </summary>
        public static Illuminance<TValue> operator /(LuminousFlux<TValue> left, Area<TValue> right)
        {
            return Illuminance<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, IlluminanceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a luminous flux by a solid angle resulting in luminous intensity (cd = lm/sr).
        /// </summary>
        public static LuminousIntensity<TValue> operator /(LuminousFlux<TValue> left, SolidAngle<TValue> right)
        {
            if (((ICompositeUnit<LuminousIntensityUnit, SolidAngleUnit>)left.Unit).TryGetComponents(out LuminousIntensityUnit? resultUnit, out SolidAngleUnit? rightUnit))
            {
                return LuminousIntensity<TValue>.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return LuminousIntensity<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, LuminousIntensityUnit.BaseUnit);
        }
    }
}
