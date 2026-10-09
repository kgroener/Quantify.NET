using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Illuminance is the total luminous flux incident on a surface, per unit area
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Illuminance : IQuantity<Illuminance, double, IlluminanceUnit>,
        IMultiplyOperators<Illuminance, Area, LuminousFlux>
    {

        /// <summary>
        /// Multiplies an illuminance by an area resulting in luminous flux (lm = lx*m^2).
        /// </summary>
        public static LuminousFlux operator *(Illuminance left, Area right)
        {
            return LuminousFlux.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, LuminousFluxUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an area by an illuminance resulting in luminous flux (lm = m^2*lx).
        /// </summary>
        public static LuminousFlux operator *(Area left, Illuminance right)
        {
            return LuminousFlux.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, LuminousFluxUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a luminous flux by an illuminance resulting in area (m^2 = lm/lx).
        /// </summary>
        public static Area operator /(LuminousFlux left, Illuminance right)
        {
            return Area.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AreaUnit.BaseUnit);
        }
    }
}
