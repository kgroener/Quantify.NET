using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base;
using System;

namespace Quantify.NET.Parsing
{
    /// <summary>
    /// Options that customize how units and quantities are parsed, e.g. by <see cref="Unit.Parse(string, System.IFormatProvider?, ParsingOptions?)"/>
    /// and <see cref="Quantity.Parse(string, System.IFormatProvider?, ParsingOptions?)"/>.
    /// </summary>
    /// <remarks>
    /// Options are immutable; use a <see langword="with"/> expression to derive options from existing ones, e.g.
    /// <c>ParsingOptions.Default with { AmbiguousUnitResolver = AmbiguousUnitResolver.Strict }</c>.
    /// </remarks>
    public sealed record ParsingOptions
    {
        /// <summary>
        /// The default options, which resolve ambiguous units with <see cref="AmbiguousUnitResolver.PreferMetric"/>.
        /// </summary>
        public static ParsingOptions Default { get; } = new();

        /// <summary>
        /// Options that resolve ambiguous units with <see cref="AmbiguousUnitResolver.FirstMatch"/>.
        /// </summary>
        public static ParsingOptions FirstMatch { get; } = new() { AmbiguousUnitResolver = AmbiguousUnitResolver.FirstMatch };

        /// <summary>
        /// Options that only parses abbreviations, does not allow ASCII substitution and throws an <see cref="Exceptions.AmbiguousUnitException"/> when a unit is ambiguous (see <see cref="AmbiguousUnitResolver.Strict"/>).
        /// </summary>
        public static ParsingOptions Strict { get; } = new() { AmbiguousUnitResolver = AmbiguousUnitResolver.Strict, AllowAsciiSubstitution = false, Mode = ParseMode.ByAbbreviation };

        /// <summary>
        /// Options that prefer metric units when a unit is ambiguous (see <see cref="AmbiguousUnitResolver.PreferMetric"/>).
        /// </summary>
        public static ParsingOptions PreferMetric { get; } = new() { AmbiguousUnitResolver = AmbiguousUnitResolver.PreferMetric };

        /// <summary>
        /// Options that parse units by abbreviation only, e.g. <c>m</c> for meter.
        /// </summary>
        public static ParsingOptions ByAbbreviation { get; } = new() { Mode = ParseMode.ByAbbreviation };

        /// <summary>
        /// Options that parse units by name only, e.g. <c>meter</c> for meter.
        /// </summary>
        public static ParsingOptions ByName { get; } = new() { Mode = ParseMode.ByName };

        /// <summary>
        /// Resolves a unit that matches units of several quantities, e.g. <c>cs</c> is both the centisecond and the standard cup, and a composite
        /// unit with several readings, e.g. <c>kcal/(m·h·°C)</c> where <c>m</c> is both the meter and the minute and <c>h</c> both the hour and the hand.
        /// Defaults to <see cref="AmbiguousUnitResolver.PreferMetric"/>, which selects the reading with the fewest non-metric units of a composite unit.
        /// </summary>
        public AmbiguousUnitResolver AmbiguousUnitResolver
        {
            get;
            init => field = value ?? throw new System.ArgumentNullException(nameof(value));
        } = AmbiguousUnitResolver.PreferMetric;

        /// <summary>
        /// Determines whether the parser should allow ASCII substitution of characters in units that have a Unicode representation, e.g. <c>cₛ</c> (standard cup) vs <c>cs</c> (centisecond).
        /// This covers the ASCII postfix of units at conditions (e.g. <c>m3n</c>), the micro prefix (<c>um</c> for <c>µm</c>), the separators
        /// (<c>.</c> and <c>*</c> for <c>·</c>) and the exponents (e.g. <c>m2</c>, <c>m^2</c> or <c>s-1</c>). Defaults to <see langword="true"/>.
        /// </summary>
        public bool AllowAsciiSubstitution
        {
            get;
            init;
        } = true;

        /// <summary>
        /// Determines whether the parser should attempt to parse units by abbreviation, by name, or both. Defaults to <see cref="ParseMode.ByAbbreviationOrName"/>.
        /// Composite units (e.g. <c>m·s⁻¹</c>) are parsed by abbreviation.
        /// </summary>
        public ParseMode Mode { get; init; } = ParseMode.ByAbbreviationOrName;

        /// <summary>
        /// Determines which notations the parser should accept for the denominator of a composite unit, e.g. <c>J·kg⁻¹·K⁻¹</c> (canonical),
        /// <c>J/(kg·K)</c> (grouped denominator), <c>J/kg/K</c> (solidus) or <c>J/kg·K</c> (ungrouped denominator). Defaults to <see cref="DenominatorNotations.All"/>.
        /// </summary>
        /// <remarks>
        /// Units without a denominator (e.g. <c>m</c> or <c>kW·h</c>) are accepted in any notation, and a denominator of a single term
        /// (e.g. <c>m/s</c> or <c>kg/m³</c>) is accepted by each of the solidus notations (<see cref="DenominatorNotations.GroupedDenominator"/>,
        /// <see cref="DenominatorNotations.Solidus"/> and <see cref="DenominatorNotations.UngroupedDenominator"/>).
        /// </remarks>
        public DenominatorNotations AcceptedDenominators { get; init; } = DenominatorNotations.All;


        internal bool Accepts(DenominatorNotations notations) => (AcceptedDenominators & notations) == notations;
        internal bool Accepts(ParseMode mode) => (Mode & mode) == mode;


        /// <summary>
        /// Indicates how the parser should attempt to parse units, by abbreviation, by name, or both.
        /// </summary>
        [Flags]
        public enum ParseMode
        {
            /// <summary>
            /// Parses units by abbreviation only, e.g. <c>m</c> for meter.
            /// </summary>
            ByAbbreviation = 1,

            /// <summary>
            /// Parses units by name only, e.g. <c>meter</c> for meter.
            /// </summary>
            ByName = 2,

            /// <summary>
            /// Parses units by abbreviation first, then by name if no abbreviation matches. This is the default.
            /// </summary>
            ByAbbreviationOrName = ByAbbreviation | ByName
        }

        /// <summary>
        /// Represents the accepted notations for the denominator of a composite unit when parsing units.
        /// </summary>
        [Flags]
        public enum DenominatorNotations
        {
            /// <summary>
            /// Canonical notation with reciprocal exponents, e.g. "J·kg⁻¹·K⁻¹".
            /// </summary>
            Canonical = 1,

            /// <summary>
            /// Solidus notation read from left to right, where each solidus only divides by the term following it, e.g. "m/s/s" or "kcal/m/h/°C".
            /// </summary>
            Solidus = 2,

            /// <summary>
            /// Grouped denominator notation, where the terms of the denominator are enclosed in parentheses, e.g. "kcal/(m·h·°C)".
            /// </summary>
            GroupedDenominator = 4,


            /// <summary>
            /// Ungrouped denominator notation (common in engineering), where all terms following the solidus form the denominator,
            /// e.g. "W/m·K" for W/(m·K).
            /// </summary>
            UngroupedDenominator = 8,

            /// <summary>
            /// All notations.
            /// </summary>
            All = Canonical | GroupedDenominator | Solidus | UngroupedDenominator
        }
    }


}
