using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Diagnostics.CodeAnalysis;
using static Quantify.NET.Quantities.Units.FrequencyUnit;

namespace Quantify.NET.Quantities.Units
{
    public sealed record FrequencyUnit : PrefixableUnit<FrequencyUnit, CompositeUnitBuilder<None, FrequencyUnit>, IPrefixableFrequencyUnits<FrequencyUnit>>, 
        ICompositeUnit<None, TimeUnit>,
        IUnitMetadata<FrequencyUnit>
    {
        private FrequencyUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private FrequencyUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }

        public static FrequencyUnit Hertz { get; } = new("Hz", "hertz", 1, true);
        public static FrequencyUnit RevolutionsPerMinute { get; } = new("rpm", "revolutions per minute", 1/60d, false);
        public static FrequencyUnit CyclePerSecond { get; } = new("cps", "cycle per second", 1, false);

        public static TimeUnit.CompositeUnitBuilder<None, FrequencyUnit> Per { get; } = TimeUnit.CompositeUnitBuilder<None, FrequencyUnit>.Create(None.SIBaseUnit);

        public static FrequencyUnit SIBaseUnit => Per.Second;
        public static Dimensions Dimensions { get; } = new(time: -1);

        public static FrequencyUnit Create(TimeUnit time)
        {
            return new FrequencyUnit($"{time.Abbreviation}⁻¹", $"per {time.Name}", 1 / time.FactorToBase, false);
        }

        protected override FrequencyUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new FrequencyUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        protected override FrequencyUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return new FrequencyUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }

        static ICompositeUnit<None, TimeUnit> ICompositeUnit<None, TimeUnit>.Create(None unit1, TimeUnit unit2)
        {
            return Create(unit2);
        }

        bool ICompositeUnit<None, TimeUnit>.TryGetComponents([NotNullWhen(true)] out None? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents(out unit1, out unit2);
        }

        public bool TryGetTimeComponent([NotNullWhen(true)] out TimeUnit? time)
        {
            if (TryGetComponents(out None? none, out time))
            {
                return true;
            }

            return false;
        }

        public class CompositeUnitBuilder<TUnitIn, TCompositeUnit> :
            PrefixedCompositeUnitBuilder<EnergyUnit, IPrefixableFrequencyUnits<TCompositeUnit>>,
            IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableFrequencyUnits<TCompositeUnit>>,
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, TUnitIn, FrequencyUnit>,
            IPrefixableFrequencyUnits<TCompositeUnit>
           where TCompositeUnit : ICompositeUnit<TUnitIn, FrequencyUnit>
           where TUnitIn : IUnitMetadata<TUnitIn>
        {
            private readonly MetricUnitPrefix _prefix;
            private readonly TUnitIn _precedingUnit;

            private CompositeUnitBuilder(MetricUnitPrefix prefix)
            {
                if (typeof(TUnitIn) != typeof(None))
                {
                    throw new InvalidOperationException("Expected a None unit as preceding unit.");
                }

                _precedingUnit = default!;
                _prefix = prefix;
            }

            private CompositeUnitBuilder(TUnitIn precedingUnit)
            {
                _precedingUnit = precedingUnit;
            }

            public TCompositeUnit Hertz => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, FrequencyUnit.Hertz.GetPrefixedUnit(_prefix));

            public static CompositeUnitBuilder<TUnitIn, TCompositeUnit> Create(TUnitIn unit1)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(unit1);
            }

            static IPrefixableFrequencyUnits<TCompositeUnit> IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableFrequencyUnits<TCompositeUnit>>.Create(MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            public override IPrefixableFrequencyUnits<TCompositeUnit> Create(MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            public static implicit operator CompositeUnitBuilder<TUnitIn, TCompositeUnit>(TUnitIn unit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(unit);
            }
        }

        public interface IPrefixableFrequencyUnits<TCompositeUnit>
        {
            TCompositeUnit Hertz { get; }
        }
    }
}
