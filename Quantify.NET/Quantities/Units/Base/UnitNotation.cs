using Quantify.NET.Parsing;
using System;
using static Quantify.NET.Parsing.ParsingOptions;

namespace Quantify.NET.Quantities.Units.Base
{
    /// <summary>
    /// Determines which readings of a composite unit text are allowed by the <see cref="ParsingOptions"/>. A text with a solidus has two readings:
    /// the strict left-to-right reading (e.g. "W/m·K" as W·K/m) and the grouped reading where all terms following the solidus form the
    /// denominator (e.g. "W/m·K" as W/(m·K)). Each reading is written in a notation (see <see cref="AcceptedNotations"/>), and is only
    /// attempted when that notation is accepted.
    /// </summary>
    internal readonly struct UnitNotation
    {
        private const AcceptedNotations SolidusNotations = AcceptedNotations.GroupedDenominator | AcceptedNotations.Solidus | AcceptedNotations.UngroupedDenominator;

        private UnitNotation(bool allowsStrictReading, bool allowsGroupedReading, bool allowsTextReading, bool allowsAsciiSubstitution)
        {
            AllowsStrictReading = allowsStrictReading;
            AllowsGroupedReading = allowsGroupedReading;
            AllowsTextReading = allowsTextReading;
            AllowsAsciiSubstitution = allowsAsciiSubstitution;
        }

        /// <summary>
        /// Whether the strict left-to-right reading of the text is allowed, e.g. "K·m/W" or "m/s/s".
        /// </summary>
        public bool AllowsStrictReading { get; }

        /// <summary>
        /// Whether the reading in which all terms following the solidus form the denominator is allowed, e.g. "W/m·K" for W/(m·K).
        /// </summary>
        public bool AllowsGroupedReading { get; }

        /// <summary>
        /// Whether the text itself may be parsed as a composite (strictly, and possibly with '.' separators and '^' exponents).
        /// </summary>
        public bool AllowsTextReading { get; }

        /// <summary>
        /// Whether ASCII substitutes (e.g. "u" for "µ" or "m2" for "m²") may be used.
        /// </summary>
        public bool AllowsAsciiSubstitution { get; }

        /// <summary>
        /// Whether any reading of the text is allowed.
        /// </summary>
        public bool AllowsAnyReading => AllowsStrictReading || AllowsGroupedReading;

        /// <summary>
        /// Analyzes the notation of the (trimmed) unit text and determines the readings allowed by the options.
        /// </summary>
        public static UnitNotation Analyze(ReadOnlySpan<char> s, ParsingOptions options)
        {
            var accepted = options.Notations;
            var allowAscii = options.AllowAsciiSubstitution;
            if (options.Mode == ParseMode.ByName)
            {
                // Composite units are parsed by abbreviation only
                return new UnitNotation(false, false, false, allowAscii);
            }

            if ((accepted & AcceptedNotations.All) == AcceptedNotations.All && allowAscii)
            {
                return new UnitNotation(true, true, true, true);
            }

            var depth = 0;
            var solidi = 0;
            var innerSolidi = 0;
            var grouping = false;
            var groupAfterSolidus = false;
            var productAfterSolidus = false;
            var reciprocal = false;
            var ascii = false;
            var previous = '\0';
            for (var i = 0; i < s.Length; i++)
            {
                var c = s[i];
                if (char.IsWhiteSpace(c))
                {
                    continue;
                }

                var next = NextNonWhiteSpace(s, i + 1);
                switch (c)
                {
                    case '(':
                        // Only parentheses that start the unit or follow an operator group terms, others are part of an abbreviation, e.g. bbl (oil)
                        if (previous is '\0' or '/' || IsSeparator(previous))
                        {
                            grouping = true;
                            groupAfterSolidus |= depth == 0 && previous == '/';
                        }

                        depth++;
                        break;
                    case ')':
                        depth = Math.Max(0, depth - 1);
                        break;
                    case '/':
                        if (depth == 0)
                        {
                            solidi++;
                        }
                        else
                        {
                            innerSolidi++;
                        }

                        break;
                    case '^':
                        ascii = true;
                        reciprocal |= next == '-';
                        break;
                    case '⁻':
                        reciprocal = true;
                        break;
                    case '-':
                        // An ASCII exponent (e.g. s-1), not a hyphen within an abbreviation (e.g. lb-mol)
                        reciprocal |= char.IsAsciiDigit(next) && previous != '\0' && !IsSeparator(previous) && previous != '/';
                        break;
                    default:
                        if (IsSeparator(c))
                        {
                            ascii |= c is '.' or '*';
                            productAfterSolidus |= depth == 0 && solidi > 0;
                        }

                        break;
                }

                previous = c;
            }

            AcceptedNotations required = 0;
            if (reciprocal)
            {
                required |= AcceptedNotations.Canonical;
            }

            if (grouping)
            {
                required |= AcceptedNotations.GroupedDenominator;
            }

            bool allowsStrict;
            bool allowsGrouped;
            if (solidi + innerSolidi == 0)
            {
                allowsStrict = allowsGrouped = Accepts(accepted, required);
            }
            else if (solidi == 1 && innerSolidi == 0 && !productAfterSolidus)
            {
                // A single solidus followed by a single (grouped) term reads the same in each of the solidus notations, e.g. m/s or W/(m·K)
                allowsStrict = allowsGrouped = groupAfterSolidus
                    ? Accepts(accepted, required)
                    : Accepts(accepted, required) && (accepted & SolidusNotations) != 0;
            }
            else
            {
                allowsStrict = Accepts(accepted, required | AcceptedNotations.Solidus);
                allowsGrouped = productAfterSolidus
                    ? Accepts(accepted, required | AcceptedNotations.UngroupedDenominator | (solidi + innerSolidi > 1 ? AcceptedNotations.Solidus : 0))
                    : allowsStrict;
            }

            return new UnitNotation(allowsStrict, allowsGrouped, allowsStrict && (allowAscii || !ascii), allowAscii);
        }

        private static bool Accepts(AcceptedNotations accepted, AcceptedNotations required) => (accepted & required) == required;

        private static bool IsSeparator(char c) => c is UnitFormatter.Separator or '.' or '*' or '×';

        private static char NextNonWhiteSpace(ReadOnlySpan<char> s, int start)
        {
            for (var i = start; i < s.Length; i++)
            {
                if (!char.IsWhiteSpace(s[i]))
                {
                    return s[i];
                }
            }

            return '\0';
        }
    }
}
