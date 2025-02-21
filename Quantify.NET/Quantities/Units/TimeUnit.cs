using System;
using Quantify.NET.Attributes;
using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using static Quantify.NET.Quantities.Units.TimeUnit;

namespace Quantify.NET.Quantities.Units
{
    public sealed record TimeUnit : PrefixableUnit<TimeUnit, Time, CompositeUnitBuilder<None, TimeUnit>, IPrefixableTimeUnits<None, TimeUnit>>, IUnitMetadata<TimeUnit>
    {
        /// <inheritdoc />
        private TimeUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private TimeUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }

        /// <inheritdoc />
        protected override TimeUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new TimeUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        /// <inheritdoc />
        protected override TimeUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return new TimeUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }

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
        public static TimeUnit BaseUnit { get; } = Second;

        public sealed class CompositeUnitBuilder<TUnitIn, TCompositeUnit> :
            PrefixedCompositeUnitBuilder<TimeUnit, IPrefixableTimeUnits<TUnitIn, TCompositeUnit>>,
            IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableTimeUnits<TUnitIn, TCompositeUnit>>,
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, TUnitIn, TimeUnit>,
            IPrefixableTimeUnits<TUnitIn, TCompositeUnit>
            where TCompositeUnit : ICompositeUnit<TUnitIn, TimeUnit>
        {
            private readonly TUnitIn _precedingUnit;
            private UnitPrefix _prefix = UnitPrefix.None;

            private CompositeUnitBuilder(TUnitIn precedingUnit)
            {
                _precedingUnit = precedingUnit;
            }

            private CompositeUnitBuilder(UnitPrefix prefix)
            {
                if (typeof(TUnitIn) != typeof(None))
                {
                    throw new InvalidOperationException("Expected a None unit as preceding unit.");
                }

                _prefix = prefix;
            }

            public TCompositeUnit Second => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, TimeUnit.Second.GetPrefixedUnit(_prefix));
            public TCompositeUnit Minute => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, TimeUnit.Minute.GetPrefixedUnit(_prefix));
            public TCompositeUnit Hour => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, TimeUnit.Hour.GetPrefixedUnit(_prefix));
            public TCompositeUnit Day => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, TimeUnit.Day.GetPrefixedUnit(_prefix));
            public TCompositeUnit Week => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, TimeUnit.Week.GetPrefixedUnit(_prefix));
            public TCompositeUnit Month => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, TimeUnit.Month.GetPrefixedUnit(_prefix));
            public TCompositeUnit Year => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, TimeUnit.Year.GetPrefixedUnit(_prefix));
            public TCompositeUnit Fortnight => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, TimeUnit.Fortnight.GetPrefixedUnit(_prefix));
            public TCompositeUnit Century => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, TimeUnit.Century.GetPrefixedUnit(_prefix));

            public static CompositeUnitBuilder<TUnitIn, TCompositeUnit> Create(TUnitIn precedingUnit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(precedingUnit);
            }

            static IPrefixableTimeUnits<TUnitIn, TCompositeUnit> IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableTimeUnits<TUnitIn, TCompositeUnit>>.Create(
                UnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            public override IPrefixableTimeUnits<TUnitIn, TCompositeUnit> Create(UnitPrefix prefix)
            {
                _prefix = prefix;
                return this;
            }
        }

        public interface IPrefixableTimeUnits<TUnitIn, out TCompositeUnit>
            where TCompositeUnit : ICompositeUnit<TUnitIn, TimeUnit>
        {
            TCompositeUnit Second { get; }
        }
    }
}
