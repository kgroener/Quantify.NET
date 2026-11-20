using Quantify.NET.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    ///     Voltage is commonly used to describe an electric potential difference, see <see cref="ElectricPotentialDifferenceUnit" />.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record VoltageUnit
    {
        /// <summary>
        ///     One volt is defined as the electric potential difference between two points that will impart one joule of energy
        ///     per coulomb of charge that passes through it.
        /// </summary>
        [Prefixable]
        public static VoltageUnit Volt { get; } = new("V", "volt", 1, true);

        /// <summary>
        ///     The statvolt is defined as 1 erg per statcoulomb.
        /// </summary>
        public static VoltageUnit Statvolt { get; } = new("statV", "statvolt", new Rational128(149896229, 500000), true);

        /// <inheritdoc />
        public static VoltageUnit SIBaseUnit { get; } = Volt;

        /// <inheritdoc />
        public static VoltageUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 2, time: -3, electricCurrent: -1);
    }
}
