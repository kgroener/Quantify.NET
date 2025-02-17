using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents the quantity of time, a measure of the duration of events and the intervals between them. The SI unit is the second (s).
    /// </summary>
    public sealed class Time : Quantity<Time, TimeUnit>, IQuantityMetadata<Time, TimeUnit>
    {
        /// <inheritdoc />
        public Time(double value, TimeUnit unit) : base(value, unit)
        {
        }

        /// <inheritdoc />
        public static TimeUnit[] Units => TimeUnit.Units;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new()
        {
            Time = 1,
        };

        public static Time Create(double value, TimeUnit unit)
        {
            return new Time(value, unit);
        }
    }
}
