using System;
using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Units.Base;

namespace Quantify.NET.Quantities.Units
{
    public sealed record TimeUnit : Unit<Time, TimeUnit>, IQuantityUnit<TimeUnit>, IParsable<TimeUnit>
    {
        /// <inheritdoc />
        public TimeUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        /// <inheritdoc />
        protected override TimeUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new TimeUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        public static TimeUnit Second { get; } = new("s", "second", 1d, true);
        public static TimeUnit Minute { get; } = new("m", "minute", 60d, false);
        public static TimeUnit Hour { get; } = new("h", "hour", 3600d, false);
        public static TimeUnit Day { get; } = new("h", "hour", 86400d, false);
        public static TimeUnit Week { get; } = new("wk", "week", 604800d, false);
        public static TimeUnit Month { get; } = new("mo", "month", 2628000, false);
        public static TimeUnit Year { get; } = new("yr", "year", 31536000, false);
        public static TimeUnit Fortnight { get; } = new("fn", "fortnight", 1209600, false);
        public static TimeUnit Century { get; } = new("century", "century", 3153600000, false);

        /// <inheritdoc />
        public static TimeUnit BaseUnit { get; } = Second;

        /// <inheritdoc />
        public static TimeUnit[] Units { get; } = GenerateUnits();

        /// <inheritdoc />
        public static new TimeUnit Parse(string s, IFormatProvider provider)
        {
            return ParseInternal(s, provider);
        }

        /// <inheritdoc />
        public static bool TryParse(string s, IFormatProvider provider, out TimeUnit result)
        {
            return TryParseInternal(s, provider, out result);
        }
    }
}
