using System;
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
        public static AngularFrequencyUnit RevolutionsPerMinute { get; } = new("rpm", "revolutions per minute", Math.PI / 30d, false);

        /// <inheritdoc />
        public static AngularFrequencyUnit SIBaseUnit => Radian.Per.Second;
        /// <inheritdoc />
        public static AngularFrequencyUnit BaseUnit => Radian.Per.Second;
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
        public static CompositeAngularFrequencyUnitBuilder Radian => AngleUnit.Radian;

        /// <inheritdoc />
        public static CompositeAngularFrequencyUnitBuilder Degree => AngleUnit.Degree;

        /// <inheritdoc />
        public static CompositeAngularFrequencyUnitBuilder Arcminute => AngleUnit.Arcminute;

        /// <inheritdoc />
        public static CompositeAngularFrequencyUnitBuilder Arcsecond => AngleUnit.Arcsecond;

        /// <inheritdoc />
        public static CompositeAngularFrequencyUnitBuilder Grad => AngleUnit.Grad;

        /// <inheritdoc />
        public static CompositeAngularFrequencyUnitBuilder Turn => AngleUnit.Turn;

        /// <inheritdoc />
        public static CompositeAngularFrequencyUnitBuilder Revolution => AngleUnit.Revolution;

        /// <inheritdoc />
        public static CompositeAngularFrequencyUnitBuilder HourAngle => AngleUnit.HourAngle;

        /// <inheritdoc />
        public static CompositeAngularFrequencyUnitBuilder Point => AngleUnit.Point;

        /// <inheritdoc />
        public static CompositeAngularFrequencyUnitBuilder BinaryDegree => AngleUnit.BinaryDegree;

        /// <inheritdoc />
        public static CompositeAngularFrequencyUnitBuilder Quadrant => AngleUnit.Quadrant;

        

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
            var abbreviation = $"{angle.Abbreviation}.{time.Abbreviation}⁻¹";
            return GetOrAdd(
                abbreviation,
                abr => new AngularFrequencyUnit(
                    abr,
                    $"{angle.Name} per {time.Name}",
                    angle.FactorToBase / time.FactorToBase,
                    false));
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

        partial interface IPrefixableFrequencyUnits<out TCompositeUnit> : AngleUnit.IPrefixableAngleUnits<CompositeAngularFrequencyUnitBuilder>
        {
        }
    }
}