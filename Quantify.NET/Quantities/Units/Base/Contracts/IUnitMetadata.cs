using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Quantify.NET.Quantities.Units.Base.Contracts
{
    /// <summary>
    /// Indicates metadata about a unit of measure.
    /// </summary>
    /// <typeparam name="TUnit"></typeparam>
    public interface IUnitMetadata<TUnit> : ISpanParsable<TUnit>, IUnit
        where TUnit : IUnitMetadata<TUnit>
    {
        /// <summary>
        /// The base unit of the quantity where all (composite) units are in SI unit.
        /// </summary>
        public static abstract TUnit SIBaseUnit { get; }

        /// <summary>
        /// The base unit of the quantity.
        /// </summary>
        public static abstract TUnit BaseUnit { get; }

        /// <summary>
        /// The base (non-composite) units of the quantity.
        /// </summary>
        public static abstract TUnit[] Units { get; }

        /// <summary>
        /// The dimensions or powers, based on the SI base units, of the quantity.
        /// </summary>
        public static abstract Dimensions Dimensions { get; }

        /// <summary>
        /// Gets the units declared by the implementing type.
        /// </summary>
        /// <remarks>Each implementing type provides its own declaration for this static abstract
        /// member.</remarks>
        /// <returns>An array containing the declared units.</returns>
        internal static abstract TUnit[] GetDeclaredUnits();

        /// <summary>
        /// Tries to parse a declared unit without enumerating the complete unit collection.
        /// </summary>
        internal static virtual bool TryParseDeclaredUnit(ReadOnlySpan<char> s, IFormatProvider? provider, [MaybeNullWhen(false)] out TUnit result)
        {
            result = default;
            return false;
        }
    }
}