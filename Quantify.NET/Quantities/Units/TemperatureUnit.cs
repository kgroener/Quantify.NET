using System;
using Quantify.NET.Attributes;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using static Quantify.NET.Quantities.Units.TemperatureUnit;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Temperature is a physical quantity that quantitatively expresses the attribute of hotness or coldness. It reflects the average kinetic energy of the vibrating and colliding atoms making up a substance. 
    /// </summary>
    [GeneratedUnit]
    public sealed partial record TemperatureUnit 
    {
        /// <summary>
        /// The Kelvin (K) is the base unit of temperature in the International System of Units (SI). A zero on the Kelvin scale is equal to absolute zero. A temperature difference of one in the Kelvin scale is equal to a temperature difference of one in the Celsius scale.
        /// </summary>
        [Prefixable]
        public static TemperatureUnit Kelvin { get; } = new TemperatureUnit("K", "Kelvin", 1, true);

        /// <inheritdoc />
        public static TemperatureUnit SIBaseUnit { get; } = Kelvin;

        /// <inheritdoc />
        public static TemperatureUnit BaseUnit { get; } = SIBaseUnit;

        /// <summary>
        ///     The degree Celsius (°C) is a temperature scale on which the freezing point of water is at 0°, and the boiling point
        ///     is at 100°. The Celsius scale is the most widely used temperature scale in the world.
        /// </summary>
        public static TemperatureUnit DegreesCelsius { get; } = new("°C", "degree Celsius", Rational128.One, new Rational128(27315, 100), false);

        /// <summary>
        ///     The degree Fahrenheit (°F) is a temperature scale on which the freezing point of water is at 32°, and the boiling
        ///     point is at 212°.
        /// </summary>
        public static TemperatureUnit DegreesFahrenheit { get; } = new("°F", "degree Fahrenheit", new Rational128(5, 9), new Rational128(45967, 180), false);

        /// <summary>
        ///     The degree Rankine (°R) is a temperature scale on which the freezing point of water is at 491.67°, and the boiling
        ///     point is at 671.67°. Similar to the Kelvin scale, zero on the Rankine scale is absolute zero, but a temperature
        ///     difference of one Rankine degree is defined as equal to one Fahrenheit degree.
        /// </summary>
        [UnitAlias("°Ra")]
        public static TemperatureUnit DegreesRankine { get; } = new("°R", "degree Rankine", r => r * new Rational128(5, 9), k => k * new Rational128(9, 5));

        /// <summary>
        ///     The degree Rømer (°Rø) is a temperature scale on which the freezing point of water is at 7.5°, and the boiling
        ///     point is at 60°.
        /// </summary>
        public static TemperatureUnit DegreesRømer { get; } = new("°Rø", "degree Rømer", ro => (ro * new Rational128(40, 21)) + new Rational128(36241, 140), k => (k * new Rational128(21, 40)) - new Rational128(108723, 800));

        /// <summary>
        ///     The degree Réaumur (°Ré) is a temperature scale on which the freezing point of water is at 0°, and the boiling
        ///     point is at 80°.
        /// </summary>
        public static TemperatureUnit DegreesRéaumur { get; } = new("°Ré", "degree Réamur", re => (re * new Rational128(5, 4)) + new Rational128(27315, 100), k => (k * new Rational128(4, 5)) - new Rational128(5463, 25));

        /// <summary>
        ///     The degree Delisle (°D) is a temperature scale on which the boiling point of water is at 0°, and the freezing point
        ///     is at 150°. Unlike most other temperature scales, higher measurements in degrees Delisle are colder, while lower
        ///     measurements are warmer.
        /// </summary>
        public static TemperatureUnit DegreesDelisle { get; } = new("°D", "degree Delisle", d => new Rational128(37315, 100) - (d * new Rational128(2, 3)), k => new Rational128(22389, 40) - (k * new Rational128(3, 2)));

        /// <summary>
        ///     The degree Newton (°N) is a temperature scale on which the freezing point of water is at 0°, and the boiling point
        ///     is at 33°.
        /// </summary>
        public static TemperatureUnit DegreesNewton { get; } = new("°N", "degree Newton", n => (n * new Rational128(100, 33)) + new Rational128(27315, 100), k => (k * new Rational128(33, 100)) - new Rational128(180279, 2000));

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(temperature: 1);
    }
}
