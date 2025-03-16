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
        /// <inheritdoc />
        public static FrequencyUnit SIBaseUnit { get; } = Per.Second;
        /// <inheritdoc />
        public static FrequencyUnit BaseUnit => Per.Second;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(-1);

        /// <summary>
        /// Starts creating a new frequency unit
        /// </summary>
        public static TimeUnit.CompositeUnitBuilder<None, FrequencyUnit> Per { get; } = TimeUnit.CompositeUnitBuilder<None, FrequencyUnit>.Create(None.SIBaseUnit);

        /// <summary>
        /// The cylce per second unit is a unit of frequency equal to 1 hertz.
        /// </summary>
        public static FrequencyUnit CyclePerSecond { get; } = new("cps", "cycle per second", 1, false);

        /// <summary>
        /// The hertz is the SI unit of frequency, where 1 hertz is equal to 1 occurrence per second.
        /// </summary>
        [Prefixable]
        public static FrequencyUnit Hertz { get; } = new("Hz", "hertz", 1, true);

        /// <summary>
        /// The revolutions per minute unit is a unit of frequency equal to 1/60 hertz.
        /// </summary>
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

        

        /// <inheritdoc />
        public bool TryGetTimeComponent([NotNullWhen(true)] out TimeUnit? time)
        {
            if (TryGetComponents(out None? _, out time))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Creates a new frequency unit from the specified time unit.
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static FrequencyUnit CreateFrom(TimeUnit time)
        {
            var abbreviation = $"{time.Abbreviation}⁻¹";
            return GetOrAdd(abbreviation, abr => new FrequencyUnit(abr, $"per {time.Name}", 1 / time.FactorToBase, false));
        }

        /// <summary>
        /// Creates a new frequency unit from the specified angle and time units.
        /// </summary>
        /// <param name="angle"></param>
        /// <param name="time"></param>
        /// <returns></returns>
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

        public partial class CompositeUnitBuilderBase<TSelf, TUnitIn, TCompositeUnit> :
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