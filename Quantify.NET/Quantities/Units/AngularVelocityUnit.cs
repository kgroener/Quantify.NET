using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;
using static Quantify.NET.Quantities.Units.AngleUnit;
using CompositeAngularVelocityUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.AngleUnit,
    Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.AngleUnit,
            Quantify.NET.Quantities.Units.AngularVelocityUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Angular velocity is the rate of change of angular displacement with respect to time.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record AngularVelocityUnit :
        ICompositeUnit<AngleUnit, TimeUnit>,
        IStaticAngleUnits<CompositeAngularVelocityUnitBuilder>
    {

        /// <inheritdoc />
        public static CompositeAngularVelocityUnitBuilder Arcminute => AngleUnit.Arcminute;
        /// <inheritdoc />
        public static CompositeAngularVelocityUnitBuilder Arcsecond => AngleUnit.Arcsecond;
        /// <inheritdoc />
        public static CompositeAngularVelocityUnitBuilder BinaryDegree => AngleUnit.BinaryDegree;
        /// <inheritdoc />
        public static CompositeAngularVelocityUnitBuilder Degree => AngleUnit.Degree;
        /// <inheritdoc />
        public static CompositeAngularVelocityUnitBuilder Grad => AngleUnit.Grad;
        /// <inheritdoc />
        public static CompositeAngularVelocityUnitBuilder HourAngle => AngleUnit.HourAngle;
        /// <inheritdoc />
        public static CompositeAngularVelocityUnitBuilder Point => AngleUnit.Point;
        /// <inheritdoc />
        public static CompositeAngularVelocityUnitBuilder Quadrant => AngleUnit.Quadrant;
        /// <inheritdoc />
        public static CompositeAngularVelocityUnitBuilder Radian => AngleUnit.Radian;
        /// <inheritdoc />
        public static CompositeAngularVelocityUnitBuilder Turn => AngleUnit.Turn;
        /// <inheritdoc />
        public static CompositeAngularVelocityUnitBuilder Revolution => AngleUnit.Revolution;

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
        public static AngularVelocityUnit SIBaseUnit { get; } = Radian.Per.Second;
        /// <inheritdoc />
        public static AngularVelocityUnit BaseUnit => Radian.Per.Second;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(other: 1, time: -1);

        /// <summary>
        /// Creates a new instance of <see cref="AngularVelocityUnit"/> from the given angle and time units.
        /// </summary>
        /// <param name="angle"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static AngularVelocityUnit CreateFrom(AngleUnit angle, TimeUnit time)
        {
            var abbreviation = $"{angle.Abbreviation}.{time.Abbreviation}⁻¹";
            return GetOrAdd(
                abbreviation,
                abr => new AngularVelocityUnit(
                    abr,
                    $"{angle.Name} per {time.Name}",
                    angle.FactorToBase / time.FactorToBase,
                    false));
        }


        public partial class CompositeUnitBuilderBase<TSelf, TUnitIn, TCompositeUnit> :
            IAngleUnits<CompositeAngularVelocityUnitBuilder>

        {
            /// <inheritdoc />
            public CompositeAngularVelocityUnitBuilder Arcminute => AngleUnit.Arcminute.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAngularVelocityUnitBuilder Arcsecond => AngleUnit.Arcsecond.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAngularVelocityUnitBuilder Turn => AngleUnit.Turn.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAngularVelocityUnitBuilder Revolution => AngleUnit.Revolution.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAngularVelocityUnitBuilder HourAngle => AngleUnit.HourAngle.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAngularVelocityUnitBuilder Point => AngleUnit.Point.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAngularVelocityUnitBuilder BinaryDegree => AngleUnit.BinaryDegree.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAngularVelocityUnitBuilder Quadrant => AngleUnit.Quadrant.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAngularVelocityUnitBuilder Radian => AngleUnit.Radian.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAngularVelocityUnitBuilder Degree => AngleUnit.Degree.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAngularVelocityUnitBuilder Grad => AngleUnit.Grad.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableAngularVelocityUnits<out TCompositeUnit> :
            IPrefixableAngleUnits<CompositeAngularVelocityUnitBuilder>
        {

        }
    }
}
