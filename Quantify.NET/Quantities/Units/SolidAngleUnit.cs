using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System;
using System.Diagnostics.CodeAnalysis;
using CompositeSolidAngleUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
    Quantify.NET.Quantities.Units.AngleUnit,
    Quantify.NET.Quantities.Units.SolidAngleUnit>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// In geometry, a solid angle is a measure of the amount of the field of view from some particular point that a given object covers. That is, it is a measure of how large the object appears to an observer looking from that point. 
    /// </summary>
    [GeneratedUnit]
    public sealed partial record SolidAngleUnit : ICompositeUnit<None, AngleUnit>, AngleUnit.IStaticAngleUnits<CompositeSolidAngleUnitBuilder>
    {
        /// <inheritdoc />
        public static CompositeSolidAngleUnitBuilder Radian { get; } = AngleUnit.Radian;

        /// <inheritdoc />
        public static CompositeSolidAngleUnitBuilder Degree { get; } = AngleUnit.Degree;

        /// <inheritdoc />
        public static CompositeSolidAngleUnitBuilder Grad { get; } = AngleUnit.Grad;

        /// <inheritdoc />
        public static CompositeSolidAngleUnitBuilder Arcminute { get; } = AngleUnit.Arcminute;

        /// <inheritdoc />
        public static CompositeSolidAngleUnitBuilder Arcsecond { get; } = AngleUnit.Arcsecond;

        /// <inheritdoc />
        public static CompositeSolidAngleUnitBuilder Turn { get; } = AngleUnit.Turn;

        /// <inheritdoc />
        public static CompositeSolidAngleUnitBuilder Revolution { get; } = AngleUnit.Revolution;

        /// <inheritdoc />
        public static CompositeSolidAngleUnitBuilder HourAngle { get; } = AngleUnit.HourAngle;

        /// <inheritdoc />
        public static CompositeSolidAngleUnitBuilder Point { get; } = AngleUnit.Point;

        /// <inheritdoc />
        public static CompositeSolidAngleUnitBuilder BinaryDegree { get; } = AngleUnit.BinaryDegree;

        /// <inheritdoc />
        public static CompositeSolidAngleUnitBuilder Quadrant { get; } = AngleUnit.Quadrant;

        /// <summary>
        /// The steradian or square radian is the SI unit of solid angle.
        /// </summary>
        [Prefixable]
        public static SolidAngleUnit Steradian { get; } = new SolidAngleUnit("sr", "steradian", 1, true);

        /// <summary>
        /// 1 Spat is equal to 4π steradians
        /// </summary>
        public static SolidAngleUnit Spat { get; } = new SolidAngleUnit("sp", "spat", 4 * Math.PI, true);

        /// <inheritdoc />
        public static SolidAngleUnit SIBaseUnit { get; } = Radian.Squared;
        /// <inheritdoc />
        public static SolidAngleUnit BaseUnit { get; } = Steradian;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(other: 2);

        /// <summary>
        /// Creates a solid angle based on the given angle unit
        /// </summary>
        /// <param name="angle"></param>
        /// <returns></returns>
        public static SolidAngleUnit CreateFrom(AngleUnit angle)
        {
            var abbreviation = $"{angle.Abbreviation}²";
            return GetOrAdd(
                abbreviation,
                abr => UnitName.Of(angle, 2).Build(unitName => new SolidAngleUnit(
                    abr,
                    unitName,
                    angle.FactorToBase * angle.FactorToBase,
                    false)));
        }

        static ICompositeUnit<None, AngleUnit> ICompositeUnit<None, AngleUnit>.CreateFrom(None unit1, AngleUnit unit2)
        {
            return CreateFrom(unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out None? unit1, [NotNullWhen(true)] out AngleUnit? unit2)
        {
            return TryGetComponents<None, AngleUnit>(out unit1, out unit2);
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            AngleUnit.IBaseAngleUnits<CompositeSolidAngleUnitBuilder>
        {
            /// <inheritdoc />
            public CompositeSolidAngleUnitBuilder Arcminute => AngleUnit.Arcminute.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeSolidAngleUnitBuilder Arcsecond => AngleUnit.Arcsecond.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeSolidAngleUnitBuilder Turn => AngleUnit.Turn.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeSolidAngleUnitBuilder Revolution => AngleUnit.Revolution.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeSolidAngleUnitBuilder HourAngle => AngleUnit.HourAngle.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeSolidAngleUnitBuilder Point => AngleUnit.Point.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeSolidAngleUnitBuilder BinaryDegree => AngleUnit.BinaryDegree.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeSolidAngleUnitBuilder Quadrant => AngleUnit.Quadrant.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeSolidAngleUnitBuilder Radian => AngleUnit.Radian.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeSolidAngleUnitBuilder Degree => AngleUnit.Degree.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeSolidAngleUnitBuilder Grad => AngleUnit.Grad.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableSolidAngleUnits<out TCompositeUnit> :
            AngleUnit.IPrefixableBaseAngleUnits<CompositeSolidAngleUnitBuilder>
        {

        }

    }
}
