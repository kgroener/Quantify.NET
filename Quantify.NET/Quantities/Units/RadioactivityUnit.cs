using Quantify.NET.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Radioactivity is the number of nuclear decays per unit of time.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record RadioactivityUnit
    {
        /// <summary>
        /// The becquerel is the SI unit of radioactivity, where 1 becquerel is equal to 1 decay per second.
        /// </summary>
        [Prefixable]
        public static RadioactivityUnit Becquerel { get; } = new("Bq", "becquerel", 1, true);

        /// <summary>
        /// The curie is a unit of radioactivity equal to 3.7 × 10^10 becquerel.
        /// </summary>
        [Prefixable]
        public static RadioactivityUnit Curie { get; } = new("Ci", "curie", 37000000000, true);

        /// <summary>
        /// The rutherford is a unit of radioactivity equal to 10^6 becquerel.
        /// </summary>
        public static RadioactivityUnit Rutherford { get; } = new("Rd", "rutherford", 1000000, false);

        /// <inheritdoc />
        public static RadioactivityUnit SIBaseUnit { get; } = Becquerel;

        /// <inheritdoc />
        public static RadioactivityUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(time: -1);
    }
}
