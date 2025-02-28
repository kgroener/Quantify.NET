using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents the quantity of length, the extent of something along its greatest dimension or the extent of space between two points. The SI unit is the meter (m).
    /// </summary>
    public class Length : Quantity<Length, LengthUnit>, 
        IQuantityMetadata<Length, LengthUnit>,
        IDivisionOperators<Length, Time, Velocity>,
        IMultiplyOperators<Length, Length, Area>
    {
        public Length(double value, LengthUnit unit) : base(value, unit)
        {
        }

        public static Dimensions Dimensions { get; } = new(length: 1);

        public static Length Create(double value, LengthUnit unit)
        {
            return new Length(value, unit);
        }

        public static Area operator *(Length left, Length right)
        {
            var unit = left.Unit;
            var convertedRight = right.ConvertTo(unit);

            return Area.Create(left.Value * convertedRight.Value, AreaUnit.Create(unit));
        }

        public static Velocity operator /(Length left, Time right)
        {
            return Velocity.Create(left.Value / right.Value, VelocityUnit.Create(left.Unit, right.Unit));
        }
    }
}
