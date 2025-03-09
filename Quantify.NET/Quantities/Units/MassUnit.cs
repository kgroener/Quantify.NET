using System;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using static Quantify.NET.Quantities.Units.MassUnit;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Mass is a measure of the amount of matter in an object.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record MassUnit
    {
        [Prefixable]
        public static MassUnit Gram { get; } = new("g", "gram", 0.001d, true);
        [Prefixable]
        public static MassUnit Ton { get; } = new("t", "ton", 1000d, true);
        public static MassUnit Pound { get; } = new("lb", "pound", 0.45359237, false);
        public static MassUnit Ounce { get; } = new("oz", "ounce", 0.02834952, false);

        public static MassUnit SIBaseUnit { get; } = Kilo.Gram;
        public static Dimensions Dimensions { get; } = new(mass: 1);
    }
}
