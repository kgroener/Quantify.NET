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
        /// <summary>
        /// The gram is the a unit of mass, where 1 gram is equal to 0.001 kilograms.
        /// </summary>
        [Prefixable]
        public static MassUnit Gram { get; } = new("g", "gram", 0.001d, true);

        /// <summary>
        /// The ton is a unit of mass, where 1 ton is equal to 1000 kilograms.
        /// </summary>
        [Prefixable]
        public static MassUnit Ton { get; } = new("t", "ton", 1000d, true);

        /// <summary>
        /// The pound is a unit of mass, where 1 pound is equal to 0.45359237 kilograms.
        /// </summary>
        public static MassUnit Pound { get; } = new("lb", "pound", 0.45359237, false);

        /// <summary>
        /// The ounce is a unit of mass, where 1 ounce is equal to 0.02834952 kilograms.
        /// </summary>
        public static MassUnit Ounce { get; } = new("oz", "ounce", 0.02834952, false);

        /// <inheritdoc />
        public static MassUnit SIBaseUnit { get; } = Kilo.Gram;

        /// <inheritdoc />
        public static MassUnit BaseUnit { get; } = SIBaseUnit;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1);
    }
}
