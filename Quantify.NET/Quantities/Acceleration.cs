using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents the quantity of acceleration, a measure of the rate of change of velocity of an object with respect to time. The SI unit is the meter per second squared (m/s²).
    /// </summary>
    public class Acceleration : Quantity<Acceleration, AccelerationUnit>, IQuantityMetadata<Acceleration, AccelerationUnit>
    {
        public Acceleration(double value, AccelerationUnit unit) : base(value, unit)
        {
        }

        public static Dimensions Dimensions { get; } = new() { Length = 1, Time = -2 };

        public static AccelerationUnit[] Units => AccelerationUnit.Units;

        public static Acceleration Create(double value, AccelerationUnit unit)
        {
            return new Acceleration(value, unit);
        }
    }
}
