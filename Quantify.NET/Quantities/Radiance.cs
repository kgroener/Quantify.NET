using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Radiance is the radiant intensity per unit of projected area.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Radiance : IQuantity<Radiance, double, RadianceUnit>,
        IMultiplyOperators<Radiance, Area, RadiantIntensity>
    {

        /// <summary>
        /// Multiplies a radiance by an area resulting in radiant intensity (W/(sr*m^2) * m^2 = W/sr).
        /// </summary>
        public static RadiantIntensity operator *(Radiance left, Area right)
        {
            return RadiantIntensity.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, RadiantIntensityUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an area by a radiance resulting in radiant intensity (m^2 * W/(sr*m^2) = W/sr).
        /// </summary>
        public static RadiantIntensity operator *(Area left, Radiance right)
        {
            return RadiantIntensity.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, RadiantIntensityUnit.BaseUnit);
        }
    }
}
