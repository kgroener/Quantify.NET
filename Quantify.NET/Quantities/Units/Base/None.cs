using System;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Quantities.Units.Base
{
    /// <summary>
    /// Represents the absence of a unit.
    /// </summary>
    public sealed record None : Unit<None>, IUnitMetadata<None>
    {
        private None(string abbreviation, string name) : base(abbreviation, name, 0, false)
        {
        }

        bool IUnitMetadata<None>.OmitValueSeparator { get; init; } = false;


        /// <summary>
        /// The unit of None.
        /// </summary>
        public static None Unit { get; } = new("None", "None");

        /// <summary>
        /// The base unit of None.
        /// </summary>
        public static None SIBaseUnit { get; } = Unit;

        /// <summary>
        /// The base unit of None.
        /// </summary>
        public static None BaseUnit { get; } = Unit;

        /// <summary>
        /// The dimensions of None.
        /// </summary>
        public static Dimensions Dimensions { get; } = default;

        /// <inheritdoc />
        public None ConvertTo(None unit)
        {
            return this;
        }

        /// <inheritdoc />
        public bool IsSameAs(None other)
        {
            return true;
        }

        /// <inheritdoc />
        protected override None Create(string abbreviation, string name, Rational128 factor, Rational128 offset, bool isPrefixAllowed)
        {
            return this;
        }

        /// <inheritdoc />
        protected override None Create(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI)
        {
            return this;
        }

        static None[] IUnitMetadata<None>.GetDeclaredUnits()
        {
            return [];
        }

        /// <inheritdoc/>
        protected override None Create(
            string abbreviation,
            string name,
            Rational128 factor,
            Rational128 offset,
            None source,
            int prefixPower)
        {
            return this;
        }
    }
}
