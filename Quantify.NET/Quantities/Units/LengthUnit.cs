using System;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Length is a measure of distance between two points.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record LengthUnit
    {
        [Prefixable]
        public static LengthUnit Meter { get; } = new LengthUnit("m", "meter", 1.0, true);
        public static LengthUnit Angstrom { get; } = new LengthUnit("Å", "ångström", 1E-10, false);
        public static LengthUnit Mile { get; } = new LengthUnit("mi", "mile", 1609.344, false);
        public static LengthUnit Furlong { get; } = new LengthUnit("fur", "furlong", 201.168, false);
        public static LengthUnit Chain { get; } = new LengthUnit("ch", "chain", 20.1168, false);
        public static LengthUnit Rod { get; } = new LengthUnit("rd", "rod", 5.0292, false);
        public static LengthUnit Pole { get; } = new LengthUnit("pole", "pole", 5.0292, false);
        public static LengthUnit Perch { get; } = new LengthUnit("perch", "perch", 5.0292, false);
        public static LengthUnit Fathom { get; } = new LengthUnit("fathom", "fathom", 1.8288, false);
        public static LengthUnit League { get; } = new LengthUnit("league", "league", 5556, false);
        public static LengthUnit Yard { get; } = new LengthUnit("yd", "yard", 0.9144, false);
        public static LengthUnit Foot { get; } = new LengthUnit("ft", "foot", 0.3048, false);
        public static LengthUnit Hand { get; } = new LengthUnit("h", "hand", 0.1016, false);
        public static LengthUnit Inch { get; } = new LengthUnit("in", "inch", 0.0254, false);
        public static LengthUnit NauticalMile { get; } = new LengthUnit("nmi", "nautical mile", 1852, false);
        [Prefixable]
        public static LengthUnit Parsec { get; } = new LengthUnit("pc", "parsec", 3.085678e+16, true);
        public static LengthUnit LightYear { get; } = new LengthUnit("ly", "light-year", 9460730472580800, false);
        public static LengthUnit AstronomicalUnit { get; } = new LengthUnit("AU", "astronomical unit", 149598072995, false);

        public static LengthUnit SIBaseUnit => Meter;
        public static Dimensions Dimensions { get; } = new(length: 1);
    }
}
