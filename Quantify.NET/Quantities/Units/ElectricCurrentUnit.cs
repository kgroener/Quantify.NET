using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Electric current is the rate of flow of electric charge past a point or region.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record ElectricCurrentUnit
    {
        /// <summary>
        /// The ampere is the base unit of electric current in the International System of Units.
        /// </summary>
        [Prefixable]
        public static ElectricCurrentUnit Ampere { get; } = new("A", "ampere", 1, true);

        /// <inheritdoc />
        public static ElectricCurrentUnit SIBaseUnit { get; } = Ampere;
        /// <inheritdoc />
        public static ElectricCurrentUnit BaseUnit { get; } = SIBaseUnit;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(electricCurrent: 1);
    }
}
