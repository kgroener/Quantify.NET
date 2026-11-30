using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using static Quantify.NET.Quantities.Units.AngleUnit;
using CompositeAngularAccelerationUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.AngleUnit,
    Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.AngleUnit, Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
            Quantify.NET.Quantities.Units.AngleUnit,
            Quantify.NET.Quantities.Units.TimeUnit,
            Quantify.NET.Quantities.Units.AngularAccelerationUnit>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Angular acceleration is the rate of change of angular velocity with respect to time.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record AngularAccelerationUnit :
        ICompositeUnit<AngleUnit, TimeUnit>,
        IStaticAngleUnits<CompositeAngularAccelerationUnitBuilder>
    {
        /// <inheritdoc />
        public static CompositeAngularAccelerationUnitBuilder Arcminute { get; } = AngleUnit.Arcminute;
        /// <inheritdoc />
        public static CompositeAngularAccelerationUnitBuilder Arcsecond { get; } = AngleUnit.Arcsecond;
        /// <inheritdoc />
        public static CompositeAngularAccelerationUnitBuilder BinaryDegree { get; } = AngleUnit.BinaryDegree;
        /// <inheritdoc />
        public static CompositeAngularAccelerationUnitBuilder Degree { get; } = AngleUnit.Degree;
        /// <inheritdoc />
        public static CompositeAngularAccelerationUnitBuilder Grad { get; } = AngleUnit.Grad;
        /// <inheritdoc />
        public static CompositeAngularAccelerationUnitBuilder HourAngle { get; } = AngleUnit.HourAngle;
        /// <inheritdoc />
        public static CompositeAngularAccelerationUnitBuilder Point { get; } = AngleUnit.Point;
        /// <inheritdoc />
        public static CompositeAngularAccelerationUnitBuilder Quadrant { get; } = AngleUnit.Quadrant;
        /// <inheritdoc />
        public static CompositeAngularAccelerationUnitBuilder Radian { get; } = AngleUnit.Radian;
        /// <inheritdoc />
        public static CompositeAngularAccelerationUnitBuilder Turn { get; } = AngleUnit.Turn;
        /// <inheritdoc />
        public static CompositeAngularAccelerationUnitBuilder Revolution { get; } = AngleUnit.Revolution;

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
        public static AngularAccelerationUnit SIBaseUnit { get; } = Radian.Per.Second.Squared;

        /// <inheritdoc/>
        public static AngularAccelerationUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(other: 1, time: -2);

        /// <summary>
        /// Creates a new instance of <see cref="AngularAccelerationUnit"/> from the given angle and time units.
        /// </summary>
        /// <param name="angle"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static AngularAccelerationUnit CreateFrom(AngleUnit angle, TimeUnit time)
        {
            return GetOrAddComposite(angle, time, static (angleUnit, timeUnit) =>
            {
                var abbreviation = $"{angleUnit.Abbreviation}.{timeUnit.Abbreviation}⁻²";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(angleUnit).Per(timeUnit, 2).Build(unitName => new AngularAccelerationUnit(
                        abr,
                        unitName,
                        angleUnit.FactorToBase / (timeUnit.FactorToBase * timeUnit.FactorToBase),
                        false)));
            });
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            IAngleUnits<CompositeAngularAccelerationUnitBuilder>

        {
            /// <inheritdoc />
            public CompositeAngularAccelerationUnitBuilder Arcminute => AngleUnit.Arcminute.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAngularAccelerationUnitBuilder Arcsecond => AngleUnit.Arcsecond.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAngularAccelerationUnitBuilder Turn => AngleUnit.Turn.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAngularAccelerationUnitBuilder Revolution => AngleUnit.Revolution.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAngularAccelerationUnitBuilder HourAngle => AngleUnit.HourAngle.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAngularAccelerationUnitBuilder Point => AngleUnit.Point.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAngularAccelerationUnitBuilder BinaryDegree => AngleUnit.BinaryDegree.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAngularAccelerationUnitBuilder Quadrant => AngleUnit.Quadrant.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAngularAccelerationUnitBuilder Radian => AngleUnit.Radian.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAngularAccelerationUnitBuilder Degree => AngleUnit.Degree.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAngularAccelerationUnitBuilder Grad => AngleUnit.Grad.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableAngularAccelerationUnits<out TCompositeUnit> :
            IPrefixableAngleUnits<CompositeAngularAccelerationUnitBuilder>
        {

        }
    }
}