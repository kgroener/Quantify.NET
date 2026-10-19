using Quantify.NET.Numerics;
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
        public static MassUnit Gram { get; } = new("g", "gram", 0.001m, true);

        /// <summary>
        /// The ton is a unit of mass, where 1 ton is equal to 1000 kilograms.
        /// </summary>
        [Prefixable]
        public static MassUnit Ton { get; } = new("t", "ton", 1000, true);

        /// <summary>
        /// The pound is a unit of mass, where 1 pound is equal to 0.45359237 kilograms.
        /// </summary>
        public static MassUnit Pound { get; } = new("lb", "pound", new Rational128(45359237, 100000000), false);

        /// <summary>
        /// The ounce is a unit of mass, where 1 ounce is equal to 1/16 pound (0.028349523125 kilograms).
        /// </summary>
        public static MassUnit Ounce { get; } = new("oz", "ounce", new Rational128(45359237, 1600000000), false);

        /// <inheritdoc />
        public static MassUnit SIBaseUnit { get; } = Kilo.Gram;

        /// <inheritdoc />
        public static MassUnit BaseUnit { get; } = SIBaseUnit;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1);
    }
}
