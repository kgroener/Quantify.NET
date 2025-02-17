using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents the quantity of length, the extent of something along its greatest dimension or the extent of space between two points. The SI unit is the meter (m).
    /// </summary>
    public class Length : Quantity<Length, LengthUnit>, IQuantityMetadata<Length, LengthUnit>
    {
        public Length(double value, LengthUnit unit) : base(value, unit)
        {
        }

        public static Dimensions Dimensions { get; } = new() { Length = 1 };

        public static LengthUnit[] Units => LengthUnit.Units;

        public static Length Create(double value, LengthUnit unit)
        {
            return new Length(value, unit);
        }
    }
}
