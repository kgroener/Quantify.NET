using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;

namespace Quantify.NET.Quantities.Units
{
    [GeneratedUnit]
    public sealed partial record ElectricCurrentUnit
    {
        [Prefixable]
        public static ElectricCurrentUnit Ampere { get; } = new("A", "ampere", 1, true);

        public static ElectricCurrentUnit SIBaseUnit => Ampere;
        public static Dimensions Dimensions { get; } = new(electricCurrent: 1);
    }
}
