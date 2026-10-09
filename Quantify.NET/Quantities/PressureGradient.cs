using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Pressure gradient is the change of pressure per unit of length.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct PressureGradient : IQuantity<PressureGradient, double, PressureGradientUnit>,
        IMultiplyOperators<PressureGradient, Length, Pressure>
    {

        /// <summary>
        /// Multiplies a pressure gradient by a length resulting in pressure (Pa/m * m = Pa).
        /// </summary>
        public static Pressure operator *(PressureGradient left, Length right)
        {
            return Pressure.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, PressureUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a length by a pressure gradient resulting in pressure (m * Pa/m = Pa).
        /// </summary>
        public static Pressure operator *(Length left, PressureGradient right)
        {
            return Pressure.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, PressureUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a pressure by a pressure gradient resulting in length (m = Pa / (Pa/m)).
        /// </summary>
        public static Length operator /(Pressure left, PressureGradient right)
        {
            return Length.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, LengthUnit.BaseUnit);
        }
    }
}
