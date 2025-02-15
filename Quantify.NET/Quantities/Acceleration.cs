using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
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
