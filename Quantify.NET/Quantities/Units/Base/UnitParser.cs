using Quantify.NET.Exceptions;
using Quantify.NET.Extensions;
using Quantify.NET.Parsing;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Buffers;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace Quantify.NET.Quantities.Units.Base
{
    internal static class UnitParser<TUnit>
            where TUnit : class, IUnit<TUnit>, IUnitMetadata<TUnit>
    {
        // Compositions in order of preference when an abbreviation matches several: the most granular first (e.g. cd·sr·m⁻² as
        // luminous intensity, solid angle and length rather than luminous flux and length), followed by declaration order
        // (e.g. hp·h as horsepower hour rather than hectopond hand), consistent with the generated composite parsing.
        // ReSharper disable once StaticMemberInGenericType
        private static readonly Lazy<UnitComposition<TUnit>[]> PreferredCompositions;

        // per abbreviation, the result of parsing it as each composition (e.g. cd·sr·m⁻² as luminous
        // intensity, solid angle and length, and as luminous flux and length), computed on first use.
        // The preferred interpretation and typed component queries are both served from it.
        // Failures are retried when a custom unit is registered (see UnitRegistryVersion).
        private static readonly ConcurrentDictionary<string, ParsedAbbreviation> ParsedAbbreviations = new(StringComparer.Ordinal);

        // Unit texts whose direct (left-to-right) reading is their only reading, so they can be served without consulting the
        // AmbiguousUnitResolver. This does not depend on the parsing options, which are checked before serving a text from it.
        private static readonly ConcurrentDictionary<string, ParsedAbbreviation> UnambiguousTexts = new(StringComparer.Ordinal);
        private static readonly ConcurrentDictionary<string, ParsedAbbreviation>.AlternateLookup<ReadOnlySpan<char>> UnambiguousTextsBySpan = UnambiguousTexts.GetAlternateLookup<ReadOnlySpan<char>>();

        private static readonly SearchValues<char> AsciiNotationCharacters = SearchValues.Create(".*^");
        private static readonly SearchValues<char> DenominatorSeparators = SearchValues.Create("/·.*×");

        static UnitParser()
        {
            // OrderByDescending is stable, so compositions with equal granularity keep their declaration order
            PreferredCompositions = new Lazy<UnitComposition<TUnit>[]>(() => TUnit.GetCompositions().OrderByDescending(c => c.Components.Length).ToArray());
        }

        /// <summary>
        /// Tries to parse a unit, by abbreviation and/or name as set by the <see cref="ParsingOptions.Mode"/>. A composite unit is only
        /// read in the notations accepted by <see cref="ParsingOptions.AcceptedDenominators"/>, and ASCII substitutes (e.g. <c>m/s^2</c> or <c>um</c>)
        /// are only accepted when <see cref="ParsingOptions.AllowAsciiSubstitution"/> is set.
        /// </summary>
        public static bool TryParseUnit(ReadOnlySpan<char> s, IFormatProvider? formatProvider, ParsingOptions options, [MaybeNullWhen(false)] out TUnit unit)
        {
            s = s.Trim();
            if (s.IsEmpty)
            {
                unit = null;
                return false;
            }

            if (TUnit.TryParseDeclaredUnit(s, formatProvider, options, out unit))
            {
                return true;
            }

            var culture = formatProvider as CultureInfo ?? CultureInfo.CurrentCulture;
            bool parseByAbbreviation = options.Accepts(ParsingOptions.ParseMode.ByAbbreviation);
            if (parseByAbbreviation)
            {
                if (TUnit.TryParseCompositeUnit(s, formatProvider, options, out unit))
                {
                    return true;
                }
            }

            if (TryFindKnownUnit(s, culture.CompareInfo, options, out unit))
            {
                return true;
            }

            if (!parseByAbbreviation || UnitParseScope.HasFailed(typeof(TUnit), s, formatProvider, options))
            {
                unit = null;
                return false;
            }

            // A composite abbreviation that was parsed before is served from the cache without allocating
            UnambiguousTextsBySpan.TryGetValue(s, out ParsedAbbreviation? cached);
            if (cached is not null && AcceptsDirectReading(s, options) && TryGetComponents(cached, null, out _, out unit))
            {
                return true;
            }

            var unitText = s.ToString();
            using var scope = UnitParseScope.Enter();
            if (TryParseNotation(s, unitText, culture, isCached: cached is not null, options, out unit))
            {
                return true;
            }

            UnitParseScope.AddFailure(typeof(TUnit), unitText, formatProvider, options);
            return false;
        }

        /// <summary>
        /// Finds a registered unit by its abbreviation and/or name, as set by the <see cref="ParsingOptions.Mode"/> of the <paramref name="options"/>.
        /// </summary>
        public static bool TryFindKnownUnit(ReadOnlySpan<char> s, CompareInfo compareInfo, ParsingOptions options, [MaybeNullWhen(false)] out TUnit unit)
        {
            var matchAbbreviation = options.Accepts(ParsingOptions.ParseMode.ByAbbreviation);
            var matchName = options.Accepts(ParsingOptions.ParseMode.ByName);
            var units = TUnit.RegisteredUnits;
            for (int i = 0; i < units.Count; i++)
            {
                var candidate = units[i];
                if ((matchAbbreviation && compareInfo.Compare(candidate.Abbreviation.AsSpan(), s, CompareOptions.None) == 0) ||
                    (matchName && compareInfo.Compare(candidate.Name.AsSpan(), s, CompareOptions.None) == 0))
                {
                    unit = candidate;
                    return true;
                }
            }

            unit = null;
            return false;
        }

        /// <summary>
        /// Gets the preferred interpretation of a parsed abbreviation.
        /// When <paramref name="expected"/> is given, only an interpretation with the same conversion as that unit is accepted.
        /// </summary>
        private static bool TryGetComponents(ParsedAbbreviation parsed, TUnit? expected, [NotNullWhen(true)] out IUnit[]? components, [NotNullWhen(true)] out TUnit? unit)
        {
            for (int i = 0; i < PreferredCompositions.Value.Length; i++)
            {
                if (parsed.TryGet(i, out components, out unit) && (expected is null || ArithmeticHelper.HasSameConversion(unit, expected)))
                {
                    return true;
                }
            }

            components = null;
            unit = null;
            return false;
        }

        /// <summary>
        /// Gets the components of this unit as the given component types. A unit can be composed in several ways with the same
        /// conversion, e.g. cd·sr·cm⁻² is both (luminous intensity, solid angle, length) and (luminous flux, length) because cd·sr
        /// is a luminous flux unit. Only the compositions declared with the requested types are considered, in order of
        /// preference, and the interpretation must still have the same conversion as this unit.
        /// </summary>
        public static bool TryGetComponents(TUnit unit, ReadOnlySpan<Type> componentTypes, [NotNullWhen(true)] out IUnit[]? components)
        {
            ParsedAbbreviation parsed = ParsedAbbreviations.GetOrAdd(unit.Abbreviation, static abbreviation => new ParsedAbbreviation(abbreviation));
            UnitComposition<TUnit>[] compositions = PreferredCompositions.Value;

            for (int i = 0; i < compositions.Length; i++)
            {
                if (IsComposedOf(compositions[i], componentTypes)
                    && parsed.TryGet(i, out components, out TUnit? u)
                    && ArithmeticHelper.HasSameConversion(u, unit))
                {
                    return true;
                }
            }

            components = null;
            return false;
        }

        /// <summary>
        /// Tries to get the individual unit components from a composed unit.
        /// </summary>
        /// <param name="abbreviation"></param>
        /// <param name="components"></param>
        /// <param name="unit"></param>
        /// <returns></returns>
        public static bool TryGetComponents(string abbreviation, [NotNullWhen(true)] out IUnit[]? components, [NotNullWhen(true)] out TUnit? unit)
        {
            return TryGetComponents(abbreviation, null, out components, out unit);
        }

        /// <summary>
        /// Tries to get the individual unit components from a composed unit, using the preferred interpretation of the abbreviation.
        /// When <paramref name="expected"/> is given, only an interpretation with the same conversion as that unit is accepted.
        /// </summary>
        public static bool TryGetComponents(string abbreviation, TUnit? expected, [NotNullWhen(true)] out IUnit[]? components, [NotNullWhen(true)] out TUnit? unit)
        {
            ParsedAbbreviations.TryGetValue(abbreviation, out ParsedAbbreviation? cached);
            ParsedAbbreviation parsed = cached ?? new ParsedAbbreviation(abbreviation);

            if (TryGetComponents(parsed, expected, out components, out unit))
            {
                if (cached is null)
                {
                    ParsedAbbreviations.TryAdd(abbreviation, parsed);
                }

                return true;
            }

            // Arbitrary text that is not a composite is not cached, abbreviations of existing units are
            if (cached is null && expected is not null)
            {
                ParsedAbbreviations.TryAdd(abbreviation, parsed);
            }

            return false;
        }

        /// <summary>
        /// Parses the composite and ASCII notations of a unit, which recursively parses the components.
        /// When <paramref name="isCached"/> is set, the text itself is known to be unambiguous and was either served from the cache or is not accepted by the options.
        /// Only the readings allowed by the <paramref name="options"/> are attempted. When the text has several readings (e.g. m as meter or minute
        /// in "kcal/(m·h·°C)"), the <paramref name="options.AmbiguousUnitResolver"/> selects one of them.
        /// </summary>
        /// <exception cref="AmbiguousUnitException">The resolver does not resolve the readings.</exception>
        private static bool TryParseNotation(ReadOnlySpan<char> s, string unitText, CultureInfo culture, bool isCached, ParsingOptions options, [MaybeNullWhen(false)] out TUnit unit)
        {
            var allowAscii = options.AllowAsciiSubstitution;
            if (!isCached && TryParseText(unitText, options, out unit))
            {
                return true;
            }

            // ASCII micro prefix: "um" -> "µm". Only applied when the remainder is a known unit, so canonical matches always take precedence.
            if (allowAscii && s.Length > 1 && s[0] == 'u')
            {
                var micro = MetricUnitPrefix.Micro.SymbolPrefix + unitText[1..];
                if (TryFindKnownUnit(micro.AsSpan(), culture.CompareInfo, options, out unit))
                {
                    return true;
                }
            }

            var normalized = NormalizeAsciiNotation(unitText, options);
            if (normalized is not null && TryFindKnownUnit(normalized.AsSpan(), culture.CompareInfo, options, out unit))
            {
                return true;
            }

            // In order of preference: the left-to-right reading (e.g. "W/m·K" as W·K/m), followed by the engineering notation
            // where everything after the solidus is the denominator (e.g. "W/m·K" for W/(m·K)), followed by the ASCII micro prefix variants.
            bool allowGroupedDenominator = options.Accepts(ParsingOptions.DenominatorNotations.GroupedDenominator);
            ReadOnlySpan<string?> attempted =
            [
                normalized,
                allowGroupedDenominator ? NormalizeAsciiNotation(unitText, options, groupDenominator: true) : null,
                allowAscii ? NormalizeAsciiNotation(unitText, options, replaceAsciiMicro: true) : null,
                allowAscii && allowGroupedDenominator ? NormalizeAsciiNotation(unitText, options, replaceAsciiMicro: true, groupDenominator: true) : null
            ];

            HashSet<string> tried = new(StringComparer.Ordinal);
            HashSet<TUnit> readings = new();
            string? parsedNotation = null;
            for (var i = 0; i < attempted.Length; i++)
            {
                var candidate = attempted[i];
                if (candidate is not null)
                {
                    if (tried.Add(candidate) && TryGetComponents(candidate, out IUnit[]? components, out TUnit? reading))
                    {
                        readings.Add(reading);
                        parsedNotation = candidate;
                        break;
                    }
                }
            }

            if (tried.Count == 0)
            {
                unit = null;
                return false;
            }

            // The terms of a product commute, but compositions only match in their declared order, e.g. "J/(kg·K)" for J·K⁻¹·kg⁻¹.
            // Canonical abbreviations list the numerator before the denominator, so try the remaining orders of the denominator terms.
            // When a notation was parsed, only its own orders are weighed against it.
            for (var i = 0; i < attempted.Length; i++)
            {
                var candidate = attempted[i];
                if (candidate is not null && (parsedNotation is null || candidate == parsedNotation) &&
                    TryParseReordered(candidate, tried, readings))
                {
                    return options.AmbiguousUnitResolver.TryResolve(unitText, readings, out unit);
                }
            }

            unit = null;
            return false;
        }

        /// <summary>
        /// Parses the text itself as a composite, read from left to right, when that reading is accepted by the <paramref name="options"/>
        /// (see <see cref="AcceptsDirectReading"/>). The reading can be ambiguous when the denominator has several terms, e.g.
        /// "kcal/m/h/°C" and "kcal·m⁻¹·h⁻¹·°C⁻¹" read as kilocalorie per minute per hand per degree Celsius. Such a reading is weighed
        /// against the other orders of the denominator terms, and the <see cref="ParsingOptions.AmbiguousUnitResolver"/> selects one of the readings.
        /// </summary>
        /// <exception cref="AmbiguousUnitException">The resolver does not resolve the readings.</exception>
        private static bool TryParseText(string unitText, ParsingOptions options, [MaybeNullWhen(false)] out TUnit unit)
        {
            if (!AcceptsDirectReading(unitText, options))
            {
                unit = null;
                return false;
            }

            ParsedAbbreviations.TryGetValue(unitText, out ParsedAbbreviation? parsed);
            parsed ??= new ParsedAbbreviation(unitText);
            if (!TryGetComponents(parsed, null, out _, out TUnit? direct))
            {
                unit = null;
                return false;
            }

            ParsedAbbreviations.TryAdd(unitText, parsed);

            // The abbreviation of the direct reading is its canonical notation, e.g. "kcal·m⁻¹·h⁻¹·°C⁻¹" for "kcal/m/h/°C"
            HashSet<TUnit> readings = new() { direct };
            TryParseReordered(direct.Abbreviation, new HashSet<string>(StringComparer.Ordinal) { direct.Abbreviation }, readings);

            // The cache is served without resolving the readings, so the text is only cached when it has a single reading
            if (readings.Count == 1)
            {
                UnambiguousTexts.TryAdd(unitText, parsed);
            }

            return options.AmbiguousUnitResolver.TryResolve(unitText, readings, out unit);
        }

        /// <summary>
        /// Determines whether the text itself, read from left to right as by <see cref="TryParseComposite"/>, is in a notation accepted by the
        /// <paramref name="options"/>. Such a reading treats each solidus as dividing by the term following it, which is the
        /// <see cref="ParsingOptions.DenominatorNotations.Solidus"/> notation, unless the denominator is a single term (e.g. "m/s²"), which is
        /// accepted by each of the solidus notations. Reciprocal exponents (e.g. "s⁻¹") require the
        /// <see cref="ParsingOptions.DenominatorNotations.Canonical"/> notation, and ASCII separators and exponents (e.g. "m.s^2") require
        /// <see cref="ParsingOptions.AllowAsciiSubstitution"/>.
        /// </summary>
        private static bool AcceptsDirectReading(ReadOnlySpan<char> s, ParsingOptions options)
        {
            if (!options.AllowAsciiSubstitution && s.IndexOfAny(AsciiNotationCharacters) >= 0)
            {
                return false;
            }

            if ((s.Contains('⁻') || s.IndexOf("^-".AsSpan(), StringComparison.Ordinal) >= 0) && !options.Accepts(ParsingOptions.DenominatorNotations.Canonical))
            {
                return false;
            }

            var solidus = s.IndexOf('/');
            if (solidus < 0)
            {
                return true;
            }

            if (s[(solidus + 1)..].IndexOfAny(DenominatorSeparators) < 0)
            {
                const ParsingOptions.DenominatorNotations solidusNotations = ParsingOptions.DenominatorNotations.Solidus |
                    ParsingOptions.DenominatorNotations.GroupedDenominator |
                    ParsingOptions.DenominatorNotations.UngroupedDenominator;
                return (options.AcceptedDenominators & solidusNotations) != 0;
            }

            return options.Accepts(ParsingOptions.DenominatorNotations.Solidus);
        }

        /// <summary>
        /// Counts the units of a reading that are not metric (e.g. minute or hand), recursing into composed units. A notation can have
        /// several readings when its terms are symbols of different units, e.g. m (meter or minute) and h (hour or hand) in
        /// "kcal/(m·h·°C)". The reading with the fewest non-metric units is preferred, i.e. kilocalorie per hour per meter per degree Celsius,
        /// unless the <see cref="AmbiguousUnitResolver"/> selects another reading.
        /// </summary>
        private static int CountNonMetricUnits(IReadOnlyList<IUnit> units) => MetricUnitCounter.CountNonMetricUnits(units);

        /// <summary>
        /// The maximum number of denominator terms to reorder, which bounds the number of attempts to its factorial.
        /// </summary>
        private const int MaxReorderedTerms = 4;

        /// <summary>
        /// Tries to parse a canonical notation (e.g. "J·kg⁻¹·K⁻¹") with its numerator terms first, followed by every order of its
        /// denominator terms (e.g. "J·K⁻¹·kg⁻¹"). Orders in <paramref name="tried"/> are skipped, attempted orders are added to it.
        /// Each order that parses is added to the <paramref name="readings"/>. Returns whether there is any reading.
        /// </summary>
        private static bool TryParseReordered(string canonical, HashSet<string> tried, HashSet<TUnit> readings)
        {
            var terms = canonical.Split(UnitFormatter.Separator);
            if (terms.Length < 2)
            {
                return readings.Count > 0;
            }

            var numerator = terms.Where(t => !t.Contains('⁻')).ToArray();
            var denominator = terms.Where(t => t.Contains('⁻')).ToArray();
            if (denominator.Length > MaxReorderedTerms)
            {
                return readings.Count > 0;
            }

            foreach (var order in Permute(denominator, 0))
            {
                var candidate = string.Join(UnitFormatter.Separator, numerator.Concat(order));
                if (tried.Add(candidate) && TryGetComponents(candidate, out IUnit[]? components, out TUnit? unit))
                {
                    readings.Add(unit);
                }
            }

            return readings.Count > 0;
        }

        private static IEnumerable<string[]> Permute(string[] terms, int start)
        {
            if (start >= terms.Length - 1)
            {
                yield return terms;
                yield break;
            }

            for (var i = start; i < terms.Length; i++)
            {
                (terms[start], terms[i]) = (terms[i], terms[start]);
                foreach (var order in Permute(terms, start + 1))
                {
                    yield return order;
                }

                (terms[start], terms[i]) = (terms[i], terms[start]);
            }
        }

        /// <summary>
        /// Parses a composite abbreviation as the given composition.
        /// </summary>
        private static bool TryParseComposite(string abbreviation, UnitComposition<TUnit> composition, [NotNullWhen(true)] out IUnit[]? components, [NotNullWhen(true)] out TUnit? unit)
        {
            unit = null;
            components = null;

            var matches = Regexes.UnitCompositionRegex.Matches(abbreviation);
            if (!MatchesCoverEntireInput(matches, abbreviation.Length))
            {
                return false;
            }

            if (composition.Components.Count(t => !t.IsNone) > matches.Count)
            {
                return false;
            }

            var parsedComponents = new Dictionary<int, IUnit>();
            if (composition.Components[0].IsNone)
            {
                parsedComponents.Add(0, None.SIBaseUnit);
            }

            StringBuilder unitBuilder = new();
            var matchIndex = 0;

            foreach (Match match in matches)
            {
                var operatorGroup = match.Groups["OPERATOR"];
                var unitGroup = match.Groups["UNIT"];
                var powerGroup = match.Groups["POWER"];

                // If the composition is already 'full' but we haven't processed all matches yet, then it is not valid
                if (parsedComponents.Count == composition.Components.Length)
                {
                    return false;
                }

                // For units that contain '·' or '/' in their abbreviation, e.g. ft·lbf (foot-pound)
                // Try to match a combination of previous matches and the current one
                var isFirst = true;
                var intermediateUnit = new StringBuilder();
                for (int i = parsedComponents.Keys.MaxOrDefault(); i < matchIndex; i++)
                {
                    if (isFirst)
                    {
                        intermediateUnit
                            .Append(matches[i].Groups["UNIT"].Value)
                            .Append(matches[i].Groups["POWER"].Value);
                        isFirst = false;
                    }
                    else
                    {
                        intermediateUnit.Append(matches[i]);
                    }
                }

                if (!isFirst)
                {
                    intermediateUnit.Append(operatorGroup.Value);
                }

                intermediateUnit.Append(unitGroup.Value);

                // Try to parse the next component of the composition
                var component = composition.Components[parsedComponents.Count];
                if (component.TryParse(intermediateUnit.ToString(), CultureInfo.InvariantCulture, out IUnit? parsedComponent))
                {
                    parsedComponents.Add(matchIndex + 1, parsedComponent);
                }
                // A component spanning several terms can end in a power notation, e.g. kcal·h⁻¹ (power) in kcal·h⁻¹·m⁻¹·°C⁻¹
                else if (!isFirst && powerGroup.Success &&
                    component.TryParse(intermediateUnit.Append(powerGroup.Value).ToString(), CultureInfo.InvariantCulture, out parsedComponent))
                {
                    parsedComponents.Add(matchIndex + 1, parsedComponent);
                }
                else if (composition.Components.Length - parsedComponents.Count > matches.Count - matchIndex - 1)
                {
                    return false;
                }

                var power = 1;
                if (powerGroup.Success)
                {
                    string powerString = powerGroup.Value.TrimStart('^').ReplaceSuperscriptNumbers();
                    if (!int.TryParse(powerString, out power))
                    {
                        return false;
                    }
                }

                if (operatorGroup.Success)
                {
                    if (operatorGroup.Value == "/")
                    {
                        power *= -1;
                    }

                    unitBuilder.Append(UnitFormatter.Separator);
                }

                unitBuilder.Append(unitGroup.Value);

                if (power != 1)
                {
                    unitBuilder.Append(power.ConvertToSuperscript());
                }

                matchIndex++;
            }

            if (parsedComponents.Count != composition.Components.Length)
            {
                return false;
            }

            var createdComponents = parsedComponents.Values.ToArray();
            TUnit createdUnit = composition.Create(createdComponents);
            if (createdUnit.Abbreviation != unitBuilder.ToString())
            {
                return false;
            }

            // The abbreviation may already be interned by another composition with a different conversion (e.g. hectopond hand for hp·h)
            TUnit interned = IUnitMetadata<TUnit>.UnitsByAbbreviation.GetOrAdd(createdUnit.Abbreviation, createdUnit);
            unit = ArithmeticHelper.HasSameConversion(interned, createdUnit) ? interned : createdUnit;
            components = createdComponents;
            return true;
        }


        private static bool IsComposedOf(UnitComposition<TUnit> composition, ReadOnlySpan<Type> componentTypes)
        {
            if (composition.Components.Length != componentTypes.Length)
            {
                return false;
            }

            for (int i = 0; i < componentTypes.Length; i++)
            {
                if (!componentTypes[i].IsAssignableFrom(composition.Components[i].UnitType))
                {
                    return false;
                }
            }

            return true;
        }


        private static bool MatchesCoverEntireInput(MatchCollection matches, int length)
        {
            var end = 0;
            foreach (Match match in matches)
            {
                if (match.Index != end)
                {
                    return false;
                }

                end += match.Length;
            }

            return end == length;
        }

        /// <summary>
        /// Converts plain ASCII unit notation (e.g. "m/s^2", "m*s-2", "m.s-2", "1/s", "m2", "kg/(m.s^2)") to the canonical notation (e.g. "m·s⁻²").
        /// When <paramref name="groupDenominator"/> is set, all terms following a solidus are part of the denominator,
        /// e.g. "W/m.K" becomes "W·m⁻¹·K⁻¹" instead of "W·m⁻¹·K".
        /// Returns null if the input cannot be tokenized.
        /// </summary>
        private static string? NormalizeAsciiNotation(string s, ParsingOptions options, bool replaceAsciiMicro = false, bool groupDenominator = false)
        {
            if (!options.AllowAsciiSubstitution && s.AsSpan().IndexOfAny('.', '*', '^') >= 0)
            {
                return null;
            }

            bool allowGroupedDenominator = options.Accepts(ParsingOptions.DenominatorNotations.GroupedDenominator);
            bool allowUngroupedDenominator = options.Accepts(ParsingOptions.DenominatorNotations.UngroupedDenominator);
            bool allowCanonicalNotation = options.Accepts(ParsingOptions.DenominatorNotations.Canonical);
            bool allowSolidus = options.Accepts(ParsingOptions.DenominatorNotations.Solidus);

            var input = new string(s.Where(c => !char.IsWhiteSpace(c)).ToArray())
                .Replace('*', UnitFormatter.Separator)
                .Replace('.', UnitFormatter.Separator)
                .Replace('×', UnitFormatter.Separator);

            if (allowGroupedDenominator)
            {
                var (expandedInput, wasExpanded) = ExpandParentheses(input);
                if (expandedInput is null)
                {
                    return null;
                }

                if (groupDenominator && !wasExpanded)
                {
                    // No parentheses were expanded, so the input does not have a grouped denominator, and the reading is not allowed
                    return null;
                }

                input = expandedInput;
                allowSolidus = allowSolidus || wasExpanded;
            }

            if (input.StartsWith("1/", StringComparison.Ordinal))
            {
                input = input[1..];
            }

            var builder = new StringBuilder();
            var position = 0;
            var inDenominator = false;
            foreach (Match match in Regexes.AsciiUnitTokenRegex.Matches(input))
            {
                if (match.Length == 0)
                {
                    break;
                }

                var power = 1;
                var powerGroup = match.Groups["POWER"];
                if (powerGroup.Success && !options.AllowAsciiSubstitution && !IsSuperscript(powerGroup.ValueSpan))
                {
                    return null;
                }

                if (powerGroup.Success && !int.TryParse(powerGroup.Value.TrimStart('^').ReplaceSuperscriptNumbers(), out power))
                {
                    return null;
                }

                if (power < 0 && !allowCanonicalNotation)
                {
                    return null;
                }

                if (match.Groups["OPERATOR"].Value == "/")
                {
                    bool allowGrouped = !inDenominator && allowGroupedDenominator;
                    bool allowUngrouped = !inDenominator && allowUngroupedDenominator;

                    if (!allowSolidus && !allowUngrouped && !allowGrouped)
                    {
                        return null;
                    }

                    power *= -1;
                    inDenominator = true;
                }
                else if (groupDenominator && inDenominator)
                {
                    if (!allowGroupedDenominator)
                    {
                        return null;
                    }

                    power *= -1;
                } else if (inDenominator)
                {
                    if (!allowUngroupedDenominator)
                    {
                        return null;
                    }

                    power *= -1;
                }

                if (builder.Length > 0)
                {
                    builder.Append(UnitFormatter.Separator);
                }

                var unitText = match.Groups["UNIT"].Value;
                if (replaceAsciiMicro && unitText.Length > 1 && unitText[0] == 'u')
                {
                    if (!options.AllowAsciiSubstitution)
                    {
                        return null;
                    }

                    unitText = MetricUnitPrefix.Micro.SymbolPrefix + unitText[1..];
                }

                builder.Append(unitText);
                if (power != 1)
                {
                    builder.Append(power.ConvertToSuperscript());
                }

                position += match.Length;
            }

            return position == input.Length && builder.Length > 0 ? builder.ToString() : null;
        }

        private static readonly SearchValues<char> SuperScriptCharacters = SearchValues.Create("⁻⁰¹²³⁴⁵⁶⁷⁸⁹");

        private static bool IsSuperscript(ReadOnlySpan<char> power)
        {
            return power.IndexOfAnyExcept(SuperScriptCharacters) < 0;
        }

        /// <summary>
        /// Removes the parentheses of groups that start the unit or follow an operator, distributing a preceding solidus
        /// over the group, e.g. "W/(m·K)" becomes "W/m/K" and "(kg·m)/s" becomes "kg·m/s".
        /// Returns null for unbalanced, nested, empty or exponentiated groups; other parentheses are left untouched.
        /// </summary>
        private static (string? Result, bool Expanded) ExpandParentheses(string input)
        {
            if (input.IndexOf('(') < 0)
            {
                return (input, false);
            }

            var builder = new StringBuilder(input.Length);
            var expanded = false;
            var i = 0;
            while (i < input.Length)
            {
                var c = input[i];
                if (c == '(' && (i == 0 || input[i - 1] is '/' or UnitFormatter.Separator))
                {
                    var close = input.IndexOf(')', i + 1);
                    if (close < 0)
                    {
                        return (null, false);
                    }

                    var group = input[(i + 1)..close];
                    var next = close + 1;
                    if (group.Length == 0 || group.Contains('(') || (next < input.Length && input[next] is not ('/' or UnitFormatter.Separator)))
                    {
                        return (null, false);
                    }

                    if (i > 0 && input[i - 1] == '/')
                    {
                        // a/(b·c/d) = a/b/c·d
                        group = new string(group.Select(g => g switch
                        {
                            UnitFormatter.Separator => '/',
                            '/' => UnitFormatter.Separator,
                            _ => g
                        }).ToArray());
                    }

                    builder.Append(group);
                    expanded = true;
                    i = next;
                    continue;
                }

                builder.Append(c);
                i++;
            }

            return (builder.ToString(), expanded);
        }

        /// <summary>
        /// The parse results of one abbreviation, one per composition in the order of <see cref="PreferredCompositions"/>.
        /// Each result is computed on first use. It only depends on the registered units, so a success is kept,
        /// and a failure is retried once a custom unit has been registered.
        /// </summary>
        public sealed class ParsedAbbreviation(string abbreviation)
        {
            private readonly ParsedComposition?[] _results = new ParsedComposition?[PreferredCompositions.Value.Length];

            public bool TryGet(int index, [NotNullWhen(true)] out IUnit[]? components, [NotNullWhen(true)] out TUnit? unit)
            {
                ParsedComposition? result = Volatile.Read(ref _results[index]);
                if (result is null || (result.Unit is null && result.Version != UnitRegistryVersion.Current))
                {
                    int version = UnitRegistryVersion.Current;
                    result = TryParseComposite(abbreviation, PreferredCompositions.Value[index], out IUnit[]? parsedComponents, out TUnit? parsedUnit)
                        ? new ParsedComposition(parsedUnit, parsedComponents, version)
                        : new ParsedComposition(null, null, version);
                    Volatile.Write(ref _results[index], result);
                }

                components = result.Components;
                unit = result.Unit;
                return unit is not null && components is not null;
            }
        }

        private sealed class ParsedComposition(TUnit? unit, IUnit[]? components, int version)
        {
            public TUnit? Unit { get; } = unit;
            public IUnit[]? Components { get; } = components;
            public int Version { get; } = version;
        }

    }
}
