using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    public sealed class Frequency : Quantity<Frequency, FrequencyUnit>, IQuantityMetadata<Frequency, FrequencyUnit>
    {
        public Frequency(double value, FrequencyUnit unit) : base(value, unit)
        {
        }

        public static Dimensions Dimensions { get; } = new(time: -1);

        public static Frequency Create(double value, FrequencyUnit unit)
        {
            return new Frequency(value, unit);
        }
    }
}
