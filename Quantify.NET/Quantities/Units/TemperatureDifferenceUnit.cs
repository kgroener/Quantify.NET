using Quantify.NET.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    ///    Represents a difference in temperature.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record TemperatureDifferenceUnit : IDeltaUnit<TemperatureDifferenceUnit, TemperatureUnit>

    {       
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(temperature: 1);

        /// <summary>
        ///     The Kelvin (K) is the base unit of temperature in the International System of Units (SI). A zero on the Kelvin
        ///     scale is equal to absolute zero. A temperature difference of one in the Kelvin scale is equal to a temperature
        ///     difference of one in the Celsius scale.
        /// </summary>
        [Prefixable]
        public static TemperatureDifferenceUnit Kelvin { get; } = new("K", "Kelvin", 1, true);

        /// <inheritdoc />
        public static TemperatureDifferenceUnit SIBaseUnit { get; } = Kelvin;
        /// <inheritdoc />
        public static TemperatureDifferenceUnit BaseUnit { get; } = SIBaseUnit;

        /// <summary>
        ///     The degree Celsius (°C) is a temperature scale on which the freezing point of water is at 0°, and the boiling point
        ///     is at 100°. The Celsius scale is the most widely used temperature scale in the world.
        /// </summary>
        public static TemperatureDifferenceUnit DegreesCelsius { get; } = new("°C", "degree Celsius", 1, false);

        /// <summary>
        ///     The degree Fahrenheit (°F) is a temperature scale on which the freezing point of water is at 32°, and the boiling
        ///     point is at 212°.
        /// </summary>
        public static TemperatureDifferenceUnit DegreesFahrenheit { get; } = new("°F", "degree Fahrenheit", new Rational128(5, 9), false);

        /// <summary>
        ///     The degree Rankine (°R) is a temperature scale on which the freezing point of water is at 491.67°, and the boiling
        ///     point is at 671.67°. Similar to the Kelvin scale, zero on the Rankine scale is absolute zero, but a temperature
        ///     difference of one Rankine degree is defined as equal to one Fahrenheit degree.
        /// </summary>
        [UnitAlias("°Ra")]
        public static TemperatureDifferenceUnit DegreesRankine { get; } = new("°R", "degree Rankine", new Rational128(5, 9), false);

        /// <summary>
        ///     The degree Rømer (°Rø) is a temperature scale on which the freezing point of water is at 7.5°, and the boiling
        ///     point is at 60°.
        /// </summary>
        public static TemperatureDifferenceUnit DegreesRømer { get; } = new("°Rø", "degree Rømer", new Rational128(40, 21), false);

        /// <summary>
        ///     The degree Réaumur (°Ré) is a temperature scale on which the freezing point of water is at 0°, and the boiling
        ///     point is at 80°.
        /// </summary>
        public static TemperatureDifferenceUnit DegreesRéaumur { get; } = new("°Ré", "degree Réamur", new Rational128(5, 4), false);

        /// <summary>
        ///     The degree Delisle (°D) is a temperature scale on which the boiling point of water is at 0°, and the freezing point
        ///     is at 150°. Unlike most other temperature scales, higher measurements in degrees Delisle are colder, while lower
        ///     measurements are warmer.
        /// </summary>
        public static TemperatureDifferenceUnit DegreesDelisle { get; } = new("°D", "degree Delisle", -2 / 3d, false);

        /// <summary>
        ///     The degree Newton (°N) is a temperature scale on which the freezing point of water is at 0°, and the boiling point
        ///     is at 33°.
        /// </summary>
        public static TemperatureDifferenceUnit DegreesNewton { get; } = new("°N", "degree Newton", new Rational128(100, 33), false);

        

        /// <inheritdoc />
        public static TemperatureDifferenceUnit CreateFrom(TemperatureUnit unit)
        {
            return Parse(unit.Abbreviation);
        }
    }
}
