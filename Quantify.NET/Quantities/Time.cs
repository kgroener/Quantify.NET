using System;
using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    public class Time : Quantity<Time, TimeUnit>, IContainUnits<Time, TimeUnit>, IQuantityDimensions, IParsable<Time>
    {
        /// <inheritdoc />
        public Time(double value, TimeUnit unit) : base(value, unit)
        {
        }

        /// <inheritdoc />
        public static TimeUnit[] Units => TimeUnit.Units;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new Dimensions()
        {
            Time = 1
        };

        /// <inheritdoc />
        public static Time Parse(string s, IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc />
        public static bool TryParse(string s, IFormatProvider provider, out Time result)
        {
            throw new NotImplementedException();
        }
    }
}
