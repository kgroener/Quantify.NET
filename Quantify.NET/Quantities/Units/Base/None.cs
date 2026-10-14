using System;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Quantities.Units.Base
{
    /// <summary>
    /// Represents the absence of a unit.
    /// </summary>
    public sealed record None : Unit<None>, IUnitMetadata<None>
    {
        private None(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        /// <summary>
        /// The unit of None.
        /// </summary>
        public static None Unit { get; } = new("None", "None", 0, false);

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
        protected override None Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return this;
        }

        /// <inheritdoc />
        protected override None Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return this;
        }

        static None[] IUnitMetadata<None>.GetUnits()
        {
            return [];
        }

        /// <inheritdoc/>
        protected override None Create(string abbreviation, string name, double factor, None source, int prefixPower)
        {
            return this;
        }
    }
}
