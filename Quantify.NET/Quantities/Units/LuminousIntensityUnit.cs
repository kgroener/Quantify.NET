using Quantify.NET.Numerics;
using System;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Luminous intensity is a measure of the wavelength-weighted power emitted by a light source in a particular direction per unit solid angle, based on the luminosity function, a standardized model of the sensitivity of the human eye.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record LuminousIntensityUnit
    {
        /// <summary>
        ///     The candela (cd) is the base unit of luminous intensity in the International System of Units (SI).
        /// </summary>
        [Prefixable]
        public static LuminousIntensityUnit Candela { get; } = new("cd", "candela", 1, true);
        
        /// <summary>
        /// The candelpower (cp) is a unit of luminous intensity that is equal to 0.981 candela. In general modern use, a candlepower often equates directly (1:1) to the number of candelas, if this is required, use candela instead.
        /// </summary>
        [Prefixable]
        public static LuminousIntensityUnit Candlepower { get; } = new("cp", "candlepower", new Rational128(981, 1000), true);

        /// <summary>
        /// The hefnerkerze (HK) is a unit of luminous intensity that is (approximately) equal to 0.920 candela.
        /// </summary>
        [Prefixable]
        public static LuminousIntensityUnit Hefnerkerze { get; } = new("HK", "hefnekerze", new Rational128(23, 25), true);

        /// <summary>
        /// The base unit of luminous intensity is the candela (cd).
        /// </summary>
        public static LuminousIntensityUnit SIBaseUnit { get; } = Candela;
        /// <inheritdoc/>
        public static LuminousIntensityUnit BaseUnit { get; } = SIBaseUnit;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(luminousIntensity: 1);
    }
}
