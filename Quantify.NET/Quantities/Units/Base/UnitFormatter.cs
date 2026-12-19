using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Quantify.NET.Extensions;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Quantities.Units.Base
{
    /// <summary>
    /// Formats unit abbreviations according to a set of format flags.
    /// </summary>
    /// <remarks>
    /// Supported flags (can be combined, e.g. "af"):
    /// <list type="bullet">
    /// <item><c>u</c> - abbreviation (default), using a middle dot (·) as separator, e.g. <c>m·s⁻²</c></item>
    /// <item><c>n</c> - full unit name, e.g. <c>meter per second squared</c> (localized, see <see cref="UnitFormatInfo"/>)</item>
    /// <item><c>a</c> - plain ASCII, e.g. <c>m.s^-2</c> (µ is written as u and the middle dot as .)</item>
    /// <item><c>f</c> - fraction (non-reciprocal) notation, e.g. <c>m/s²</c> or <c>kg/(m·s²)</c></item>
    /// <item><c>*</c> - use an asterisk (*) as separator, e.g. <c>kg*m^2</c></item>
    /// </list>
    /// </remarks>
    internal static class UnitFormatter
    {
        /// <summary>
        /// The separator between the components of a composed unit abbreviation, e.g. <c>kg·m²</c>.
        /// </summary>
        public const char Separator = '·';

        private const string SuperscriptDigits = "⁰¹²³⁴⁵⁶⁷⁸⁹";

        /// <summary>
        /// Determines whether the (non-empty) format results in the full unit name instead of a formatted abbreviation.
        /// </summary>
        public static bool IsNameFormat(ReadOnlySpan<char> format)
        {
            return format.Contains('n') || format.Contains('N');
        }

        /// <summary>
        /// Formats the unit's full name, localized for the given format provider.
        /// </summary>
        public static string FormatName(IUnit unit, IFormatProvider? provider)
        {
            var localizer = UnitFormatInfo.GetNameLocalizer(provider);
            return ReferenceEquals(localizer, DefaultUnitNameLocalizer.Invariant) ? unit.Name : localizer.GetName(unit);
        }

        /// <summary>
        /// Formats the abbreviation of the unit according to the abbreviation format flags.
        /// </summary>
        public static string FormatAbbreviation(IUnit unit, ReadOnlySpan<char> format)
        {
            var formatted = Format(unit.Abbreviation, format);

            // The subscript postfix of a unit at conditions (e.g. m³ₙ) is written as its ASCII alternative (e.g. m^3n)
            if (unit is IUnitAtConditions conditions && (format.Contains('a') || format.Contains('A')))
            {
                formatted = formatted.Replace(conditions.PostFix, conditions.AsciiPostFix, StringComparison.Ordinal);
            }

            return formatted;
        }

        /// <summary>
        /// Formats the abbreviation according to the abbreviation format flags.
        /// </summary>
        public static string Format(string abbreviation, ReadOnlySpan<char> format)
        {
            if (format.IsEmpty)
            {
                return abbreviation;
            }

            bool ascii = format.Contains('a') || format.Contains('A');
            bool fraction = format.Contains('f') || format.Contains('F');
            bool asterisk = format.Contains('*');
            string separator = asterisk ? "*" : "·";

            string result = abbreviation;

            if ((fraction || asterisk) && !abbreviation.Contains('/'))
            {
                // Fast path: the overwhelming majority of units are a single token (e.g. "m", "kg", "Hz"), so
                // avoid the Split/LINQ pipeline below and parse/format that single token directly.
                if (abbreviation.IndexOf(Separator) < 0)
                {
                    var (unit, power) = ParseToken(abbreviation);
                    result = fraction && power < 0 ? $"1/{FormatToken(unit, -power)}" : FormatToken(unit, power);
                }
                else
                {
                    var tokens = abbreviation.Split(Separator).Select(ParseToken).ToList();
                    result = fraction ? FormatFraction(tokens, separator) : string.Join(separator, tokens.Select(t => FormatToken(t.Unit, t.Power)));
                }
            }

            return ascii ? ToAscii(result) : result;
        }

        private static (string Unit, int Power) ParseToken(string token)
        {
            int i = token.Length;
            while (i > 0 && (SuperscriptDigits.Contains(token[i - 1]) || token[i - 1] == '⁻'))
            {
                i--;
            }

            if (i == token.Length || i == 0 || !int.TryParse(token[i..].ReplaceSuperscriptNumbers(), out int power))
            {
                return (token, 1);
            }

            return (token[..i], power);
        }

        private static string FormatToken(string unit, int power)
        {
            return power == 1 ? unit : unit + power.ConvertToSuperscript();
        }

        private static string FormatFraction(List<(string Unit, int Power)> tokens, string separator)
        {
            var numerator = tokens.Where(t => t.Power > 0).Select(t => FormatToken(t.Unit, t.Power)).ToList();
            var denominator = tokens.Where(t => t.Power < 0).Select(t => FormatToken(t.Unit, -t.Power)).ToList();

            var builder = new StringBuilder();
            builder.Append(numerator.Count > 0 ? string.Join(separator, numerator) : "1");

            if (denominator.Count == 1)
            {
                builder.Append('/').Append(denominator[0]);
            }
            else if (denominator.Count > 1)
            {
                builder.Append("/(").Append(string.Join(separator, denominator)).Append(')');
            }

            return builder.ToString();
        }

        private static string ToAscii(string value)
        {
            // Fast path: most abbreviations (e.g. "m", "kg", "N") contain no characters that need ASCII
            // conversion at all, so avoid allocating a StringBuilder for them.
            bool needsConversion = false;
            foreach (char c in value)
            {
                if (c == '⁻' || c == '·' || c == 'µ' || c == 'μ' || SuperscriptDigits.Contains(c))
                {
                    needsConversion = true;
                    break;
                }
            }

            if (!needsConversion)
            {
                return value;
            }

            var builder = new StringBuilder(value.Length + 4);
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (c == '⁻' || SuperscriptDigits.Contains(c))
                {
                    builder.Append('^');
                    while (i < value.Length && (value[i] == '⁻' || SuperscriptDigits.Contains(value[i])))
                    {
                        builder.Append(value[i] == '⁻' ? '-' : (char)('0' + SuperscriptDigits.IndexOf(value[i])));
                        i++;
                    }

                    i--;
                    continue;
                }

                builder.Append(c switch
                {
                    'µ' or 'μ' => 'u',
                    '·' => '.',
                    _ => c
                });
            }

            return builder.ToString();
        }
    }
}
