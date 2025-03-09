using System;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    ///   The angle is a measurement of rotation of a point about a fixed point.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record AngleUnit 
    {
        [Prefixable]
        public static AngleUnit Radian { get; } = new AngleUnit("rad", "radian", 1, true);
        [Prefixable]
        public static AngleUnit Degree { get; } = new AngleUnit("°", "degree", Math.PI/180, true);
        public static AngleUnit Arcminute { get; } = new AngleUnit("′", "arcminute", Math.PI / (180 * 60), false);
        public static AngleUnit Arcsecond { get; } = new AngleUnit("″", "arcsecond", Math.PI / (180 * 60 * 60), false);
        [UnitAlias("ᵍ")]
        [UnitAlias("grade")]
        [UnitAlias("gon")]
        [Prefixable]
        public static AngleUnit Grad { get; } = new AngleUnit("grad", "gradian", Math.PI / 200, true);
        public static AngleUnit Turn { get; } = new AngleUnit("turn", "turn", 2 * Math.PI, false);

        [UnitAlias("rev")]
        public static AngleUnit Revolution { get; } = new("r", "revolution", 2 * Math.PI, false);

        public static AngleUnit HourAngle { get; } = new AngleUnit("h", "hour angle", Math.PI/12, false);
        public static AngleUnit Point { get; } = new AngleUnit("point", "point", Math.PI/16, false);
        public static AngleUnit BinaryDegree { get; } = new AngleUnit("BAM", "binary degree", Math.PI/128, false);
        public static AngleUnit Quadrant { get; } = new AngleUnit("quad", "quadrant", Math.PI/2, false);

        public static Dimensions Dimensions { get; } = new Dimensions(ratio: 1);
        public static AngleUnit SIBaseUnit => Radian;
    }
}
