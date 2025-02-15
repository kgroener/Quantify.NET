using System;
using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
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

        /// <inheritdoc />
        public static Time Parse(string s, IFormatProvider provider)
        {
            return ParseInternal(s, provider);
        }

        /// <inheritdoc />
        public static bool TryParse(string s, IFormatProvider provider, out Time result)
        {
            return TryParseInternal(s, provider, out result);
        }
    }
}
