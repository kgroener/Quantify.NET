using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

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

    /// <summary>
    /// Optical power (diopter) measures the refractive power of a lens; equal to the reciprocal of the focal length in metres.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct OpticalPower<TValue> : IQuantity<OpticalPower<TValue>, TValue, OpticalPowerUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Divides a scalar by an optical power resulting in focal length (f = 1/P, P in dioptres).
        /// </summary>
        public static Length<TValue> operator /(TValue left, OpticalPower<TValue> right)
        {
            return Length<TValue>.Of(left / right.ConvertToBaseUnit().Value, LengthUnit.BaseUnit);
        }
    }
}