using Quantify.NET.Parsing;
using Quantify.NET.Quantities.Units.Base.Composition;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Quantify.NET.Quantities.Units.Base.Contracts
{
    /// <summary>
    /// Provides runtime metadata about a quantity's unit type.
    /// </summary>
    public interface IUnitMetadata
    {
        /// <summary>
        /// Gets the concrete unit type represented by this metadata.
        /// </summary>
        Type UnitType { get; }

        /// <summary>
        /// Gets the SI base unit for the quantity.
        /// </summary>
        IUnit SIBaseUnit { get; }

        /// <summary>
        /// Gets the library's default base unit for the quantity.
        /// </summary>
        IUnit BaseUnit { get; }

        /// <summary>
        /// Gets an immutable view of all currently registered units for the quantity.
        /// </summary>
        IReadOnlyList<IUnit> Units { get; }

        /// <summary>
        /// Gets the physical dimensions of the quantity.
        /// </summary>
        Dimensions Dimensions { get; }


    }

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
        /// Gets an immutable view of all currently registered units for the quantity.
        /// </summary>
        [Obsolete("Use the immutable RegisteredUnits property instead.")]
        public static abstract TUnit[] Units { get; }

        /// <summary>
        /// Gets an immutable view of all currently registered units.
        /// </summary>
        public static abstract IReadOnlyList<TUnit> RegisteredUnits { get; }

        /// <summary>
        /// The dimensions or powers, based on the SI base units, of the quantity.
        /// </summary>
        public static abstract Dimensions Dimensions { get; }

        /// <summary>
        /// Whether a quantity in this unit is formatted without a space between the value and the abbreviation (e.g. <c>2:1</c>).
        /// </summary>
        internal bool OmitValueSeparator { get; init; }

        internal static ConcurrentDictionary<string, TUnit> UnitsByAbbreviation { get; } = new();


        /// <summary>
        /// Gets the units declared by the implementing type.
        /// </summary>
        /// <remarks>Each implementing type provides its own declaration for this static abstract
        /// member.</remarks>
        /// <returns>An array containing the declared units.</returns>
        internal static abstract TUnit[] GetDeclaredUnits();

        /// <summary>
        /// Tries to parse a declared unit without enumerating the complete unit collection.
        /// The <see cref="ParsingOptions.Mode"/> determines whether the abbreviation and/or the name of the unit is matched.
        /// </summary>
        internal static virtual bool TryParseDeclaredUnit(ReadOnlySpan<char> s, IFormatProvider? provider, ParsingOptions options, [MaybeNullWhen(false)] out TUnit result)
        {
            result = default;
            return false;
        }

        internal static virtual bool TryParseCompositeUnit(ReadOnlySpan<char> s, IFormatProvider? provider, ParsingOptions options, [MaybeNullWhen(false)] out TUnit result)
        {
            result = default;
            return false;
        }

        /// <summary>
        /// Gets the ways the unit can be composed from other units, i.e. its <c>ICompositeUnit</c> implementations.
        /// </summary>
        internal static virtual UnitComposition<TUnit>[] GetCompositions()
        {
            return [];
        }

        /// <summary>
        /// Gets the stable key (e.g. <c>LengthUnit.Meter</c>) of a declared unit, used to localize its name.
        /// </summary>
        /// <returns>The key, or <see langword="null"/> when the unit is not a declared unit.</returns>
        internal static virtual string? GetDeclaredUnitKey(TUnit unit)
        {
            return null;
        }
    }
}