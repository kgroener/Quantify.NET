using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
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
        public static CompositeAngularAccelerationUnitBuilder Arcminute => AngleUnit.Arcminute;
        public static CompositeAngularAccelerationUnitBuilder Arcsecond => AngleUnit.Arcsecond;
        public static CompositeAngularAccelerationUnitBuilder BinaryDegree => AngleUnit.BinaryDegree;
        public static CompositeAngularAccelerationUnitBuilder Degree => AngleUnit.Degree;
        public static CompositeAngularAccelerationUnitBuilder Grad => AngleUnit.Grad;
        public static CompositeAngularAccelerationUnitBuilder HourAngle => AngleUnit.HourAngle;
        public static CompositeAngularAccelerationUnitBuilder Point => AngleUnit.Point;
        public static CompositeAngularAccelerationUnitBuilder Quadrant => AngleUnit.Quadrant;
        public static CompositeAngularAccelerationUnitBuilder Radian => AngleUnit.Radian;
        public static CompositeAngularAccelerationUnitBuilder Turn => AngleUnit.Turn;
        public static CompositeAngularAccelerationUnitBuilder Revolution => AngleUnit.Revolution;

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
        public static AngularAccelerationUnit SIBaseUnit => Radian.Per.Second.Squared;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(ratio: 1, time: -2);

        public static AngularAccelerationUnit CreateFrom(AngleUnit angle, TimeUnit time)
        {
            var abbreviation = $"{angle.Abbreviation}.{time.Abbreviation}⁻²";
            return GetOrAdd(
                abbreviation,
                abr => new AngularAccelerationUnit(
                    abr,
                    $"{angle.Name} per {time.Name} squared",
                    angle.FactorToBase / (time.FactorToBase * time.FactorToBase),
                    false));
        }

        public partial class CompositeUnitBuilder<TUnitIn, TCompositeUnit> :
            IAngleUnits<CompositeAngularAccelerationUnitBuilder>

        {
            public CompositeAngularAccelerationUnitBuilder Arcminute => AngleUnit.Arcminute.GetPrefixedUnit(_prefix);

            public CompositeAngularAccelerationUnitBuilder Arcsecond => AngleUnit.Arcsecond.GetPrefixedUnit(_prefix);

            public CompositeAngularAccelerationUnitBuilder Turn => AngleUnit.Turn.GetPrefixedUnit(_prefix);

            public CompositeAngularAccelerationUnitBuilder Revolution => AngleUnit.Revolution.GetPrefixedUnit(_prefix);

            public CompositeAngularAccelerationUnitBuilder HourAngle => AngleUnit.HourAngle.GetPrefixedUnit(_prefix);

            public CompositeAngularAccelerationUnitBuilder Point => AngleUnit.Point.GetPrefixedUnit(_prefix);

            public CompositeAngularAccelerationUnitBuilder BinaryDegree => AngleUnit.BinaryDegree.GetPrefixedUnit(_prefix);

            public CompositeAngularAccelerationUnitBuilder Quadrant => AngleUnit.Quadrant.GetPrefixedUnit(_prefix);

            public CompositeAngularAccelerationUnitBuilder Radian => AngleUnit.Radian.GetPrefixedUnit(_prefix);

            public CompositeAngularAccelerationUnitBuilder Degree => AngleUnit.Degree.GetPrefixedUnit(_prefix);

            public CompositeAngularAccelerationUnitBuilder Grad => AngleUnit.Grad.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableAngularAccelerationUnits<out TCompositeUnit> :
            IPrefixableAngleUnits<CompositeAngularAccelerationUnitBuilder>
        {

        }
    }
}