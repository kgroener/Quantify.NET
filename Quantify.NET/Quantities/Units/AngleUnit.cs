using Quantify.NET.Numerics;
using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    ///   The angle is a measurement of rotation of a point about a fixed point.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record AngleUnit 
    {
        /// <summary>
        ///  The radian is the standard unit of angular measure.
        /// </summary>
        [Prefixable]
        public static AngleUnit Radian { get; } = new AngleUnit("rad", "radian", 1, true);

        /// <summary>
        /// The degree is a unit of angular measure equal to 1/360 of a full rotation.
        /// </summary>
        [Prefixable]
        [UnitAlias("deg")]
        public static AngleUnit Degree { get; } = new AngleUnit("°", "degree", Rational128.Pi / 180, true);

        /// <summary>
        /// The arcminute is a unit of angular measure equal to 1/60 of a degree.
        /// </summary>
        public static AngleUnit Arcminute { get; } = new AngleUnit("′", "arcminute", Math.PI / (180 * 60), false);

        /// <summary>
        /// The arcsecond is a unit of angular measure equal to 1/60 of an arcminute.
        /// </summary>
        public static AngleUnit Arcsecond { get; } = new AngleUnit("″", "arcsecond", Math.PI / (180 * 60 * 60), false);

        /// <summary>
        /// The gradian is a unit of angular measure equal to 1/400 of a full rotation.
        /// </summary>
        [UnitAlias("ᵍ")]
        [UnitAlias("grade")]
        [UnitAlias("gon")]
        [Prefixable]
        public static AngleUnit Grad { get; } = new AngleUnit("grad", "gradian", Rational128.Pi / 200, true);

        /// <summary>
        /// The turn is a unit of angular measure equal to 1 full rotation.
        /// </summary>
        public static AngleUnit Turn { get; } = new AngleUnit("turn", "turn", 2 * Math.PI, false);

        /// <summary>
        /// The revolution is a unit of angular measure equal to 1 full rotation.
        /// </summary>
        [UnitAlias("rev")]
        public static AngleUnit Revolution { get; } = new("r", "revolution", 2 * Math.PI, false);

        /// <summary>
        /// The hour angle is a unit of angular measure equal to 1/12 of a full rotation.
        /// </summary>
        public static AngleUnit HourAngle { get; } = new AngleUnit("h", "hour angle", Rational128.Pi / 12, false);

        /// <summary>
        /// The point is a unit of angular measure equal to 1/32 of a full rotation.
        /// </summary>
        public static AngleUnit Point { get; } = new AngleUnit("point", "point", Rational128.Pi / 16, false);

        /// <summary>
        /// The binary degree (or Binary Angular Measurement) is a unit of angular measure equal to 1/256 of a full rotation. Used to store degrees in a byte-sized format.
        /// </summary>
        public static AngleUnit BinaryDegree { get; } = new AngleUnit("BAM", "binary degree", Rational128.Pi / 128, false);

        /// <summary>
        /// The quadrant is a unit of angular measure equal to 1/4 of a full rotation.
        /// </summary>
        public static AngleUnit Quadrant { get; } = new AngleUnit("quad", "quadrant", Rational128.Pi / 2, false);

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new Dimensions(other: 1);

        /// <inheritdoc />
        public static AngleUnit SIBaseUnit { get; } = Radian;

        /// <inheritdoc />
        public static AngleUnit BaseUnit { get; } = SIBaseUnit;
    }
}
