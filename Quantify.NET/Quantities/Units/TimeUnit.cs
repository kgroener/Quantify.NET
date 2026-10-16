using Quantify.NET.Numerics;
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
        /// <summary>
        /// The second is the SI unit of time. It is defined as the duration of 9,192,631,770 periods of the radiation corresponding to the transition between the two hyperfine levels of the ground state of the cesium-133 atom.
        /// </summary>
        [Prefixable]
        public static TimeUnit Second { get; } = new("s", "second", 1, true);

        /// <summary>
        /// The minute is a unit of time equal to 60 seconds.
        /// </summary>
        [UnitAlias("min")]
        public static TimeUnit Minute { get; } = new("m", "minute", 60, false);

        /// <summary>
        /// The hour is a unit of time equal to 3600 seconds or 60 minutes.
        /// </summary>
        public static TimeUnit Hour { get; } = new("h", "hour", 3600, false);

        /// <summary>
        /// The day is a unit of time equal to 86400 seconds or 24 hours.
        /// </summary>
        public static TimeUnit Day { get; } = new("d", "day", 86400, false);

        /// <summary>
        /// The week is a unit of time equal to 604800 seconds or 7 days.
        /// </summary>
        public static TimeUnit Week { get; } = new("wk", "week", 604800, false);

        /// <summary>
        /// The month is a unit of time equal to an average 2628000 seconds or 1/12 of a year.
        /// </summary>
        public static TimeUnit Month { get; } = new("mo", "month", 2628000, false);

        /// <summary>
        /// The year is a unit of time equal to 31536000 seconds or 365 days.
        /// </summary>
        public static TimeUnit Year { get; } = new("yr", "year", 31536000, false);

        /// <summary>
        /// The decade is a unit of time equal to 315360000 seconds or 10 years.
        /// </summary>
        public static TimeUnit Decade { get; } = new("decade", "decade", 315360000, false);

        /// <summary>
        /// The fortnight is a unit of time equal to 1209600 seconds or 2 weeks.
        /// </summary>
        public static TimeUnit Fortnight { get; } = new("fn", "fortnight", 1209600, false);

        /// <summary>
        /// The century is a unit of time equal to 3153600000 seconds or 100 years.
        /// </summary>
        public static TimeUnit Century { get; } = new("century", "century", 3153600000, false);

        /// <inheritdoc />
        public static TimeUnit SIBaseUnit { get; } = Second;
        /// <inheritdoc />
        public static TimeUnit BaseUnit { get; } = SIBaseUnit;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(1);
    }
}
