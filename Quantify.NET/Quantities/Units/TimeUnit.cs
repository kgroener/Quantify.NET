using System;
using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Powers;
using static Quantify.NET.Quantities.Units.TimeUnit;

namespace Quantify.NET.Quantities.Units
{
    public sealed record TimeUnit : PrefixableUnit<TimeUnit, Time, PrefixedTimeUnitBuilder>, IUnitMetadata<TimeUnit>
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

        public sealed class PrefixedTimeUnitBuilder : IPrefixedUnitBuilder<PrefixedTimeUnitBuilder>
        {
            private readonly UnitPrefix _prefix;

            private PrefixedTimeUnitBuilder(UnitPrefix prefix)
            {
                _prefix = prefix;
            }

            public static PrefixedTimeUnitBuilder Create(UnitPrefix prefix)
            {
                return new PrefixedTimeUnitBuilder(prefix);
            }
        }

        public sealed class CompositeUnitBuilder<TUnitIn, TPowerUnitIn, TCompositeUnit> :
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn, TPowerUnitIn, TCompositeUnit>, TUnitIn, TPowerUnitIn, TimeUnit, One>
            where TCompositeUnit : ICompositeUnit<TCompositeUnit, TUnitIn, TPowerUnitIn, TimeUnit, One>
            where TPowerUnitIn : IUnitPower
        {
            private readonly TUnitIn _precedingUnit;

            private CompositeUnitBuilder(TUnitIn precedingUnit)
            {
                _precedingUnit = precedingUnit;
            }

            public TCompositeUnit Second => TCompositeUnit.Create(_precedingUnit, TimeUnit.Second);
            public TCompositeUnit Minute => TCompositeUnit.Create(_precedingUnit, TimeUnit.Minute);
            public TCompositeUnit Hour => TCompositeUnit.Create(_precedingUnit, TimeUnit.Hour);
            public TCompositeUnit Day => TCompositeUnit.Create(_precedingUnit, TimeUnit.Day);
            public TCompositeUnit Week => TCompositeUnit.Create(_precedingUnit, TimeUnit.Week);
            public TCompositeUnit Month => TCompositeUnit.Create(_precedingUnit, TimeUnit.Month);
            public TCompositeUnit Year => TCompositeUnit.Create(_precedingUnit, TimeUnit.Year);
            public TCompositeUnit Fortnight => TCompositeUnit.Create(_precedingUnit, TimeUnit.Fortnight);
            public TCompositeUnit Century => TCompositeUnit.Create(_precedingUnit, TimeUnit.Century);

            public static CompositeUnitBuilder<TUnitIn, TPowerUnitIn, TCompositeUnit> Create(TUnitIn precedingUnit)
            {
                return new CompositeUnitBuilder<TUnitIn, TPowerUnitIn, TCompositeUnit>(precedingUnit);
            }
        }
    }
}
