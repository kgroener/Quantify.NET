using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents the quantity of length, the extent of something along its greatest dimension or the extent of space between two points. The SI unit is the meter (m).
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Length : IQuantity<Length, double, LengthUnit>,
        IDivisionOperators<Length, Time, Velocity>,
        IMultiplyOperators<Length, Length, Area>
    {
        /// <summary>
        /// Multiplies two lengths to get an area.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Area operator *(Length left, Length right)
        {
            var unit = left.Unit;
            var convertedRight = right.ConvertTo(unit);

            return Area.Create(left.Value * convertedRight.Value, AreaUnit.CreateFrom(unit));
        }

        /// <summary>
        /// Divides a length by a time to get a velocity.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Velocity operator /(Length left, Time right)
        {
            return Velocity.Create(left.Value / right.Value, VelocityUnit.CreateFrom(left.Unit, right.Unit));
        }
    }
}
