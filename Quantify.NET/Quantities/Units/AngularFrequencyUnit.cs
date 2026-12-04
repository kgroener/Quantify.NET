using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using CompositeAngularFrequencyUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.AngleUnit,
    Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.AngleUnit,
        Quantify.NET.Quantities.Units.AngularFrequencyUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Angular frequency is the change of an angle per unit of time.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record AngularFrequencyUnit :
                                         ICompositeUnit<AngleUnit, TimeUnit>, AngleUnit.IStaticAngleUnits<CompositeAngularFrequencyUnitBuilder>
    {
        /// <summary>
        /// The revolutions per minute unit is a unit of angular frequency equal to 1/30 radians per second.
        /// </summary>
        public static AngularFrequencyUnit RevolutionsPerMinute { get; } = new("rpm", "revolutions per minute", Rational128.Pi / 30, false);

        /// <inheritdoc />
        public static CompositeAngularFrequencyUnitBuilder Radian { get; } = AngleUnit.Radian;

        /// <inheritdoc />
        public static CompositeAngularFrequencyUnitBuilder Degree { get; } = AngleUnit.Degree;

        /// <inheritdoc />
        public static CompositeAngularFrequencyUnitBuilder Arcminute { get; } = AngleUnit.Arcminute;

        /// <inheritdoc />
        public static CompositeAngularFrequencyUnitBuilder Arcsecond { get; } = AngleUnit.Arcsecond;

        /// <inheritdoc />
        public static CompositeAngularFrequencyUnitBuilder Grad { get; } = AngleUnit.Grad;

        /// <inheritdoc />
        public static CompositeAngularFrequencyUnitBuilder Turn { get; } = AngleUnit.Turn;

        /// <inheritdoc />
        public static CompositeAngularFrequencyUnitBuilder Revolution { get; } = AngleUnit.Revolution;

        /// <inheritdoc />
        public static CompositeAngularFrequencyUnitBuilder HourAngle { get; } = AngleUnit.HourAngle;

        /// <inheritdoc />
        public static CompositeAngularFrequencyUnitBuilder Point { get; } = AngleUnit.Point;

        /// <inheritdoc />
        public static CompositeAngularFrequencyUnitBuilder BinaryDegree { get; } = AngleUnit.BinaryDegree;

        /// <inheritdoc />
        public static CompositeAngularFrequencyUnitBuilder Quadrant { get; } = AngleUnit.Quadrant;

        /// <inheritdoc />
        public static AngularFrequencyUnit SIBaseUnit { get; } = Radian.Per.Second;
        /// <inheritdoc />
        public static AngularFrequencyUnit BaseUnit { get; } = Radian.Per.Second;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(-1);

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
        /// Creates a new angular frequency unit from the specified angle and time units.
        /// </summary>
        /// <param name="angle"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static AngularFrequencyUnit CreateFrom(AngleUnit angle, TimeUnit time)
        {
            return GetOrAddComposite(angle, time, static (angleUnit, timeUnit) =>
            {
                var abbreviation = $"{angleUnit.Abbreviation}·{timeUnit.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(angleUnit).Per(timeUnit).Build(unitName => new AngularFrequencyUnit(
                        abr,
                        unitName,
                        angleUnit.FactorToBase / timeUnit.FactorToBase,
                        false)));
            });
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            AngleUnit.IPrefixableAngleUnits<CompositeAngularFrequencyUnitBuilder>
        {
            /// <inheritdoc />
            public CompositeAngularFrequencyUnitBuilder Radian => AngleUnit.Radian.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAngularFrequencyUnitBuilder Degree => AngleUnit.Degree.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAngularFrequencyUnitBuilder Grad => AngleUnit.Grad.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixableAngularFrequencyUnits<out TCompositeUnit> : AngleUnit.IPrefixableAngleUnits<CompositeAngularFrequencyUnitBuilder>
        {
        }
    }
}