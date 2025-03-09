using System;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Time is the indefinite continued progress of existence and events that occur in an apparently irreversible succession from the past, through the present, into the future.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record TimeUnit
    {
        [Prefixable]
        public static TimeUnit Second { get; } = new("s", "second", 1d, true);

        [UnitAlias("min")]
        public static TimeUnit Minute { get; } = new("m", "minute", 60d, false);
        public static TimeUnit Hour { get; } = new("h", "hour", 3600d, false);
        public static TimeUnit Day { get; } = new("d", "day", 86400d, false);
        public static TimeUnit Week { get; } = new("wk", "week", 604800d, false);
        public static TimeUnit Month { get; } = new("mo", "month", 2628000, false);
        public static TimeUnit Year { get; } = new("yr", "year", 31536000, false);
        public static TimeUnit Fortnight { get; } = new("fn", "fortnight", 1209600, false);
        public static TimeUnit Century { get; } = new("century", "century", 3153600000, false);

        /// <inheritdoc />
        public static TimeUnit SIBaseUnit { get; } = Second;
        public static Dimensions Dimensions { get; } = new(1);
    }
}
