using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using static Quantify.NET.Quantities.Units.FrequencyUnit;
using CompositeFrequencyUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.AngleUnit,
    Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.AngleUnit,
        Quantify.NET.Quantities.Units.FrequencyUnit>>;

namespace Quantify.NET.Quantities.Units
{
    public sealed record FrequencyUnit : PrefixableUnit<FrequencyUnit, CompositeUnitBuilder<None, FrequencyUnit>, IPrefixableFrequencyUnits<FrequencyUnit>>,
                                         ICompositeUnit<None, TimeUnit>,
                                         IUnitMetadata<FrequencyUnit>,
                                         ICompositeUnit<AngleUnit, TimeUnit>, AngleUnit.IStaticAngleUnits<CompositeFrequencyUnitBuilder>
    {
        private FrequencyUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private FrequencyUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }

        public static TimeUnit.CompositeUnitBuilder<None, FrequencyUnit> Per { get; } = TimeUnit.CompositeUnitBuilder<None, FrequencyUnit>.Create(None.SIBaseUnit);
        public static FrequencyUnit CyclePerSecond { get; } = new("cps", "cycle per second", 1, false);

        public static FrequencyUnit Hertz { get; } = new("Hz", "hertz", 1, true);
        public static FrequencyUnit RevolutionsPerMinute { get; } = new("rpm", "revolutions per minute", 1 / 60d, false);

        /// <inheritdoc />
        static ICompositeUnit<AngleUnit, TimeUnit> ICompositeUnit<AngleUnit, TimeUnit>.Create(AngleUnit unit1, TimeUnit unit2)
        {
            return Create(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out AngleUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<AngleUnit, TimeUnit>(out unit1, out unit2);
        }

        static ICompositeUnit<None, TimeUnit> ICompositeUnit<None, TimeUnit>.Create(None unit1, TimeUnit unit2)
        {
            return Create(unit2);
        }

        bool ICompositeUnit<None, TimeUnit>.TryGetComponents([NotNullWhen(true)] out None? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents(out unit1, out unit2);
        }


        /// <inheritdoc />
        public static CompositeFrequencyUnitBuilder Radian => AngleUnit.Radian;

        /// <inheritdoc />
        public static CompositeFrequencyUnitBuilder Degree => AngleUnit.Degree;

        /// <inheritdoc />
        public static CompositeFrequencyUnitBuilder Arcminute => AngleUnit.Arcminute;

        /// <inheritdoc />
        public static CompositeFrequencyUnitBuilder Arcsecond => AngleUnit.Arcsecond;

        /// <inheritdoc />
        public static CompositeFrequencyUnitBuilder Grad => AngleUnit.Grad;

        /// <inheritdoc />
        public static CompositeFrequencyUnitBuilder Turn => AngleUnit.Turn;

        /// <inheritdoc />
        public static CompositeFrequencyUnitBuilder Revolution => AngleUnit.Revolution;

        /// <inheritdoc />
        public static CompositeFrequencyUnitBuilder HourAngle => AngleUnit.HourAngle;

        /// <inheritdoc />
        public static CompositeFrequencyUnitBuilder Point => AngleUnit.Point;

        /// <inheritdoc />
        public static CompositeFrequencyUnitBuilder BinaryDegree => AngleUnit.BinaryDegree;

        /// <inheritdoc />
        public static CompositeFrequencyUnitBuilder Quadrant => AngleUnit.Quadrant;

        public static FrequencyUnit SIBaseUnit => Per.Second;
        public static Dimensions Dimensions { get; } = new(-1);

        public bool TryGetTimeComponent([NotNullWhen(true)] out TimeUnit? time)
        {
            if (TryGetComponents(out None? _, out time))
            {
                return true;
            }

            return false;
        }

        public static FrequencyUnit Create(TimeUnit time)
        {
            var abbreviation = $"{time.Abbreviation}⁻¹";
            return GetOrAdd(abbreviation, abr => new FrequencyUnit(abr, $"per {time.Name}", 1 / time.FactorToBase, false));
        }

        public static FrequencyUnit Create(AngleUnit angle, TimeUnit time)
        {
            var abbreviation = $"{angle.Abbreviation}.{time.Abbreviation}⁻¹";
            return GetOrAdd(
                abbreviation,
                abr => new FrequencyUnit(
                    abr,
                    $"{angle.Name} per {time.Name}",
                    angle.FactorToBase / (2 * Math.PI) / time.FactorToBase,
                    false));
        }

        protected override FrequencyUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new FrequencyUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        protected override FrequencyUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return new FrequencyUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }

        public class CompositeUnitBuilder<TUnitIn, TCompositeUnit> :
            PrefixedCompositeUnitBuilder<EnergyUnit, IPrefixableFrequencyUnits<TCompositeUnit>>,
            IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableFrequencyUnits<TCompositeUnit>>,
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, TUnitIn, FrequencyUnit>,
            IPrefixableFrequencyUnits<TCompositeUnit>, AngleUnit.IPrefixableAngleUnits<CompositeFrequencyUnitBuilder>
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

            public static CompositeUnitBuilder<TUnitIn, TCompositeUnit> Create(TUnitIn unit1)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(unit1);
            }

            public static implicit operator CompositeUnitBuilder<TUnitIn, TCompositeUnit>(TUnitIn unit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(unit);
            }

            /// <inheritdoc />
            public CompositeFrequencyUnitBuilder Radian => AngleUnit.Radian.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeFrequencyUnitBuilder Degree => AngleUnit.Degree.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeFrequencyUnitBuilder Grad => AngleUnit.Grad.GetPrefixedUnit(_prefix);

            public TCompositeUnit Hertz => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, FrequencyUnit.Hertz.GetPrefixedUnit(_prefix));

            static IPrefixableFrequencyUnits<TCompositeUnit> IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableFrequencyUnits<TCompositeUnit>>.Create(
                MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            public override IPrefixableFrequencyUnits<TCompositeUnit> Create(MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(prefix);
            }
        }

        public interface IPrefixableFrequencyUnits<out TCompositeUnit>
        {
            TCompositeUnit Hertz { get; }
        }
    }
}