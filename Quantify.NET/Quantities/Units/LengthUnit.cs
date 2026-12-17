using Quantify.NET.Numerics;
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
        /// <summary>
        /// The meter is the base unit of length in the International System of Units.
        /// </summary>
        [Prefixable]
        public static LengthUnit Meter { get; } = new LengthUnit("m", "meter", 1, true);

        /// <summary>
        /// The angstrom is a unit of length equal to 0.1 nanometers.
        /// </summary>
        public static LengthUnit Angstrom { get; } = new LengthUnit("Å", "ångström", new Rational128(1, 10000000000), false);

        /// <summary>
        /// The mile is a unit of length equal to 1609.344 meters.
        /// </summary>
        public static LengthUnit Mile { get; } = new LengthUnit("mi", "mile", new Rational128(201168, 125), false);

        /// <summary>
        /// The furlong is a unit of length equal to 201.168 meters.
        /// </summary>
        public static LengthUnit Furlong { get; } = new LengthUnit("fur", "furlong", new Rational128(25146, 125), false);

        /// <summary>
        /// The chain is a unit of length equal to 20.1168 meters.
        /// </summary>
        public static LengthUnit Chain { get; } = new LengthUnit("ch", "chain", new Rational128(12573, 625), false);

        /// <summary>
        /// The rod is a unit of length equal to 5.0292 meters.
        /// </summary>
        public static LengthUnit Rod { get; } = new LengthUnit("rd", "rod", new Rational128(12573, 2500), false);

        /// <summary>
        /// The pole is a unit of length equal to 5.0292 meters.
        /// </summary>
        public static LengthUnit Pole { get; } = new LengthUnit("pole", "pole", new Rational128(12573, 2500), false);

        /// <summary>
        /// The perch is a unit of length equal to 5.0292 meters.
        /// </summary>
        public static LengthUnit Perch { get; } = new LengthUnit("perch", "perch", new Rational128(12573, 2500), false);

        /// <summary>
        /// The fathom is a unit of length equal to 1.8288 meters.
        /// </summary>
        public static LengthUnit Fathom { get; } = new LengthUnit("fathom", "fathom", new Rational128(1143, 625), false);

        /// <summary>
        /// The league is a unit of length equal to 5556 meters.
        /// </summary>
        public static LengthUnit League { get; } = new LengthUnit("league", "league", 5556, false);

        /// <summary>
        /// The yard is a unit of length equal to 0.9144 meters.
        /// </summary>
        public static LengthUnit Yard { get; } = new LengthUnit("yd", "yard", new Rational128(1143, 1250), false);

        /// <summary>
        /// The foot is a unit of length equal to 0.3048 meters.
        /// </summary>
        [UnitAlias("'")]
        public static LengthUnit Foot { get; } = new LengthUnit("ft", "foot", new Rational128(381, 1250), false);

        /// <summary>
        /// The hand is a unit of length equal to 0.1016 meters.
        /// </summary>
        public static LengthUnit Hand { get; } = new LengthUnit("h", "hand", new Rational128(127, 1250), false);

        /// <summary>
        /// The inch is a unit of length equal to 0.0254 meters.
        /// </summary>
        [UnitAlias("\"")]
        public static LengthUnit Inch { get; } = new LengthUnit("in", "inch", new Rational128(127, 5000), false);

        /// <summary>
        /// The nautical mile is a unit of length equal to 1852 meters.
        /// </summary>
        public static LengthUnit NauticalMile { get; } = new LengthUnit("nmi", "nautical mile", 1852, false);

        /// <summary>
        /// The parsec is a unit of length equal to 3.085678e+16 meters. It is the distance at which one astronomical unit subtends an angle of one arcsecond.
        /// </summary>
        [Prefixable]
        public static LengthUnit Parsec { get; } = new LengthUnit("pc", "parsec", 30856780000000000, true);

        /// <summary>
        /// The light-year is a unit of length equal to 9.461e+15 meters. It is the distance that light travels in one year.
        /// </summary>
        public static LengthUnit LightYear { get; } = new LengthUnit("ly", "light-year", 9460730472580800, false);

        /// <summary>
        /// The astronomical unit is a unit of length equal to 149,598,072,995 meters. It is the average distance from the Earth to the Sun.
        /// </summary>
        public static LengthUnit AstronomicalUnit { get; } = new LengthUnit("AU", "astronomical unit", 149598072995, false);

        /// <inheritdoc />
        public static LengthUnit SIBaseUnit { get; } = Meter;
        /// <inheritdoc />
        public static LengthUnit BaseUnit { get; } = SIBaseUnit;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: 1);
    }
}
