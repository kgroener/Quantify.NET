using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Parsing;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

namespace Quantify.NET.Quantities.Units.Base.Contracts
{
    /// <summary>
    ///    Represents a unit of measure.
    /// </summary>
    /// <typeparam name="TSelf"></typeparam>
    public interface IUnit<TSelf> : IUnit, ISpanFormattable, ISpanParsable<TSelf>
        where TSelf : IUnit<TSelf>,
                      IUnitMetadata<TSelf>
    {
        /// <summary>
        /// Returns an alias of this unit.
        /// </summary>
        /// <param name="abbreviation"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        TSelf GetAlias(string abbreviation, string? name = null);

        /// <summary>
        /// Returns a prefixed unit of this unit.
        /// </summary>
        /// <param name="prefix"></param>
        /// <returns></returns>
        TSelf GetPrefixedUnit(MetricUnitPrefix prefix);

        /// <summary>
        ///     Tries to get a prefixed unit of this unit.
        /// </summary>
        /// <param name="prefix">the prefix to use</param>
        /// <param name="prefixedUnit">the prefixed unit if successful</param>
        /// <returns>true if succeeded and false if the prefix is not supported for this unit.</returns>
        bool TryGetPrefixedUnit(MetricUnitPrefix prefix, [NotNullWhen(true)] out TSelf? prefixedUnit);

        /// <summary>
        ///     Returns the delta unit variant of this unit
        /// </summary>
        /// <typeparam name="TDelta"></typeparam>
        /// <returns></returns>
        TDelta AsDelta<TDelta>()
            where TDelta : IDeltaUnit<TDelta, TSelf>, IUnit<TDelta>, IUnitMetadata<TDelta>;

        /// <summary>
        ///     Converts the value of any floating point type from this unit to the specified unit.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        T Convert<T>(T value, TSelf to)
            where T : struct, IFloatingPoint<T>, IPowerFunctions<T>;

        /// <summary>
        /// Tries to parse a quantity of this unit type from a string.
        /// </summary>
        /// <param name="s">The string to parse.</param>
        /// <param name="provider">An optional format provider.</param>
        /// <param name="options">Optional parsing options.</param>
        /// <param name="unit">The parsed unit if successful.</param>
        /// <returns>True if parsing was successful; otherwise, false.</returns>
        /// <exception cref="Exceptions.AmbiguousUnitException">The unit has several readings (e.g. <c>kcal/(m·h·°C)</c>) and the <see cref="ParsingOptions.AmbiguousUnitResolver"/> does not resolve them.</exception>
        static abstract bool TryParse(string s, IFormatProvider? provider, ParsingOptions? options, [NotNullWhen(true)] out TSelf? unit);

        /// <summary>
        /// Tries to parse a quantity of this unit type from a span.
        /// </summary>
        /// <param name="s">The span to parse.</param>
        /// <param name="provider">An optional format provider.</param>
        /// <param name="options">Optional parsing options.</param>
        /// <param name="unit">The parsed unit if successful.</param>
        /// <returns>True if parsing was successful; otherwise, false.</returns>
        /// <exception cref="Exceptions.AmbiguousUnitException">The unit has several readings (e.g. <c>kcal/(m·h·°C)</c>) and the <see cref="ParsingOptions.AmbiguousUnitResolver"/> does not resolve them.</exception>
        static abstract bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, ParsingOptions? options, [NotNullWhen(true)] out TSelf? unit);

        /// <summary>
        /// Parses a quantity of this unit type from a string.
        /// </summary>
        /// <param name="s">The string to parse.</param>
        /// <param name="provider">An optional format provider.</param>
        /// <param name="options">Optional parsing options.</param>
        /// <returns>The parsed unit.</returns>
        /// <exception cref="Exceptions.AmbiguousUnitException">The unit has several readings (e.g. <c>kcal/(m·h·°C)</c>) and the <see cref="ParsingOptions.AmbiguousUnitResolver"/> does not resolve them.</exception>
        static abstract TSelf Parse(string s, IFormatProvider? provider, ParsingOptions? options);

        /// <summary>
        /// Parses a quantity of this unit type from a span.
        /// </summary>
        /// <param name="s">The span to parse.</param>
        /// <param name="provider">An optional format provider.</param>
        /// <param name="options">Optional parsing options.</param>
        /// <returns>The parsed unit.</returns>
        /// <exception cref="Exceptions.AmbiguousUnitException">The unit has several readings (e.g. <c>kcal/(m·h·°C)</c>) and the <see cref="ParsingOptions.AmbiguousUnitResolver"/> does not resolve them.</exception>
        static abstract TSelf Parse(ReadOnlySpan<char> s, IFormatProvider? provider, ParsingOptions? options);
    }

    /// <summary>
    ///    Represents a unit of measure.
    /// </summary>
    public interface IUnit
    {
        /// <summary>
        /// The abbreviation or symbol of the unit.
        /// </summary>
        string Abbreviation { get; }

        /// <summary>
        /// The name of the unit.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets runtime metadata for the unit's quantity type.
        /// </summary>
        IUnitMetadata Metadata { get; }

        /// <summary>
        /// Gets the units used to compose this unit. Atomic and named units return themselves.
        /// </summary>
        IReadOnlyList<IUnit> Components { get; }

        /// <summary>
        /// Gets whether this unit was composed from one or more other units.
        /// </summary>
        bool IsComposite { get; }

        /// <summary>
        /// Tries to get the units used to compose this unit.
        /// </summary>
        /// <param name="components">The component units when this is a composed unit.</param>
        /// <returns><see langword="true"/> when composition metadata is available.</returns>
        bool TryGetComponents([NotNullWhen(true)] out IReadOnlyList<IUnit>? components);

        /// <summary>
        /// Gets how the name of the unit is built (declared, prefixed or composed of other units), used to localize the name.
        /// </summary>
        UnitNameParts NameParts { get; }

        internal Rational128 FactorToBase { get; }

        internal Rational128 OffsetToBase { get; }

        /// <summary>
        /// Gets whether this is a metric unit, i.e. a unit that allows metric prefixes or a prefixed variant of such a unit.
        /// </summary>
        internal bool IsMetric { get; }

        internal void InitializeNameParts(UnitNameParts nameParts);
    }
}
