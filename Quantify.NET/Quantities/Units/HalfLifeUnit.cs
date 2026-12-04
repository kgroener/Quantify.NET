using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Half-life is the time required for a quantity to reduce to half its initial value.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record HalfLifeUnit
    {
        /// <summary>
        /// The second is the SI unit of time.
        /// </summary>
        [Prefixable]
        public static HalfLifeUnit Second { get; } = new("s", "second", 1, true);

        /// <summary>
        /// The minute is a unit of time equal to 60 seconds.
        /// </summary>
        [UnitAlias("min")]
        public static HalfLifeUnit Minute { get; } = new("m", "minute", 60, false);

        /// <summary>
        /// The hour is a unit of time equal to 3600 seconds or 60 minutes.
        /// </summary>
        public static HalfLifeUnit Hour { get; } = new("h", "hour", 3600, false);

        /// <summary>
        /// The day is a unit of time equal to 86400 seconds or 24 hours.
        /// </summary>
        public static HalfLifeUnit Day { get; } = new("d", "day", 86400, false);

        /// <summary>
        /// The week is a unit of time equal to 604800 seconds or 7 days.
        /// </summary>
        public static HalfLifeUnit Week { get; } = new("wk", "week", 604800, false);

        /// <summary>
        /// The month is a unit of time equal to an average 2628000 seconds or 1/12 of a year.
        /// </summary>
        public static HalfLifeUnit Month { get; } = new("mo", "month", 2628000, false);

        /// <summary>
        /// The year is a unit of time equal to 31536000 seconds or 365 days.
        /// </summary>
        public static HalfLifeUnit Year { get; } = new("yr", "year", 31536000, false);

        /// <summary>
        /// The decade is a unit of time equal to 315360000 seconds or 10 years.
        /// </summary>
        public static HalfLifeUnit Decade { get; } = new("decade", "decade", 315360000, false);

        /// <summary>
        /// The fortnight is a unit of time equal to 1209600 seconds or 2 weeks.
        /// </summary>
        public static HalfLifeUnit Fortnight { get; } = new("fn", "fortnight", 1209600, false);

        /// <summary>
        /// The century is a unit of time equal to 3153600000 seconds or 100 years.
        /// </summary>
        public static HalfLifeUnit Century { get; } = new("century", "century", 3153600000, false);

        /// <inheritdoc />
        public static HalfLifeUnit SIBaseUnit { get; } = Second;
        /// <inheritdoc />
        public static HalfLifeUnit BaseUnit { get; } = SIBaseUnit;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(time: 1);
    }
}
