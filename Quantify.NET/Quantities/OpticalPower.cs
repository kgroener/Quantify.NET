using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Optical power (diopter) measures the refractive power of a lens; equal to the reciprocal of the focal length in metres.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct OpticalPower : IQuantity<OpticalPower, double, OpticalPowerUnit>
    {

        /// <summary>
        /// Divides a scalar by an optical power resulting in focal length (f = 1/P, P in dioptres).
        /// </summary>
        public static Length operator /(double left, OpticalPower right)
        {
            return Length.Of(left / right.ConvertToBaseUnit().Value, LengthUnit.BaseUnit);
        }
    }
}