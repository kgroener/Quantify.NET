using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using CompositeFrequencyUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.AngleUnit,
    Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.AngleUnit,
        Quantify.NET.Quantities.Units.FrequencyUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Frequency is the number of occurrences of a repeating event per unit of time.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record FrequencyUnit :
                                         ICompositeUnit<None, TimeUnit>,
                                         ICompositeUnit<AngleUnit, TimeUnit>, AngleUnit.IStaticAngleUnits<CompositeFrequencyUnitBuilder>
    {
        public static TimeUnit.CompositeUnitBuilder<None, FrequencyUnit> Per { get; } = TimeUnit.CompositeUnitBuilder<None, FrequencyUnit>.Create(None.SIBaseUnit);
        public static FrequencyUnit CyclePerSecond { get; } = new("cps", "cycle per second", 1, false);

        [Prefixable]
        public static FrequencyUnit Hertz { get; } = new("Hz", "hertz", 1, true);
        public static FrequencyUnit RevolutionsPerMinute { get; } = new("rpm", "revolutions per minute", 1 / 60d, false);

        /// <inheritdoc />
        static ICompositeUnit<AngleUnit, TimeUnit> ICompositeUnit<AngleUnit, TimeUnit>.CreateFrom(AngleUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out AngleUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<AngleUnit, TimeUnit>(out unit1, out unit2);
        }

        static ICompositeUnit<None, TimeUnit> ICompositeUnit<None, TimeUnit>.CreateFrom(None unit1, TimeUnit unit2)
        {
            return CreateFrom(unit2);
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

        public static FrequencyUnit CreateFrom(TimeUnit time)
        {
            var abbreviation = $"{time.Abbreviation}⁻¹";
            return GetOrAdd(abbreviation, abr => new FrequencyUnit(abr, $"per {time.Name}", 1 / time.FactorToBase, false));
        }

        public static FrequencyUnit CreateFrom(AngleUnit angle, TimeUnit time)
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

        public sealed partial class CompositeUnitBuilder<TUnitIn, TCompositeUnit> :
            AngleUnit.IPrefixableAngleUnits<CompositeFrequencyUnitBuilder>
        {
            /// <inheritdoc />
            public CompositeFrequencyUnitBuilder Radian => AngleUnit.Radian.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeFrequencyUnitBuilder Degree => AngleUnit.Degree.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeFrequencyUnitBuilder Grad => AngleUnit.Grad.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableFrequencyUnits<out TCompositeUnit> : AngleUnit.IPrefixableAngleUnits<CompositeFrequencyUnitBuilder>
        {
        }
    }
}