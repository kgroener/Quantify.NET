using Apocalibs.Units.Contracts;
using Apocalibs.Units.Metadata.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace Apocalibs.Units.Helpers
{
    internal static class UnitHelper
    {
        internal const string UNIT_REGEX = @"(?<OPERATOR>[\.·×*/])?(?<UNIT>[a-zA-Z0-9µ° ()""']+)((?<POWER>(\^-?\d+)|(⁻?[⁰¹²³⁴⁵⁶⁷⁸⁹]+))(?<UNIT_EXTENSION>[a-zA-Z]+)?)?";

        internal static readonly IReadOnlyDictionary<char, char> SuperscriptDigitMapping = new Dictionary<char, char>()
        {
            {'-', '⁻'},
            {'0', '⁰'},
            {'1', '¹'},
            {'2', '²'},
            {'3', '³'},
            {'4', '⁴'},
            {'5', '⁵'},
            {'6', '⁶'},
            {'7', '⁷'},
            {'8', '⁸'},
            {'9', '⁹'},
        };




        private static string GetFullname(IQuantity quantity, IQuantityMetadata metadata)
        {
            if (!QuantityConversionHelper.TryGetUnitDefinition(quantity.Unit, metadata, out var result))
            {
                throw new ArgumentException($"Invalid unit '{quantity.Unit}'");
            }

            return result.Name;
        }

        private static int GetPowerValue(Group unitPowerMatch)
        {
            if (!unitPowerMatch.Success)
            {
                return 1;
            }

            if (unitPowerMatch.Value.StartsWith("^"))
            {
                return int.Parse(unitPowerMatch.Value.TrimStart('^'));
            }

            bool isNegative = unitPowerMatch.Value[0] == SuperscriptDigitMapping['-'];
            var power = 0;
            foreach (var c in unitPowerMatch.Value.Skip(isNegative ? 1 : 0))
            {
                power *= 10;
                power += SuperscriptDigitMapping.SingleOrDefault(m => m.Value == c).Key - '0';
            }

            return isNegative ? -power : power;
        }

        public static void ParseQuantityFormat(string format, out string valueFormat, out bool hasUnitFormat, out bool longUnit, out bool superscript, out bool reciprocal)
        {
            const string UNIT_RECIPROCAL_FORMAT = "RS";
            const string UNIT_RECIPROCAL_SUPERSCRIPT_FORMAT = "Rs";
            const string UNIT_SHORT_FORMAT = "S";
            const string UNIT_SHORT_SUPERSCRIPT_FORMAT = "s";
            const string UNIT_DEFAULT_FORMAT = "D";
            const string UNIT_LONG_FORMAT = "L";

            var formats = format?.Split(':') ?? Array.Empty<string>();

            if (formats.Length > 2)
            {
                throw new ArgumentException($"Invalid format '{format}' specified. ':' is used to split between value and unit formatting, only one of such separators is allowed");
            }

            valueFormat = formats.Length > 0 ? formats[0] : null;
            var unitFormat = formats.Length > 1 ? formats[1] : null;

            var unitFormatOptions = new[] { UNIT_DEFAULT_FORMAT, UNIT_SHORT_FORMAT, UNIT_SHORT_SUPERSCRIPT_FORMAT, UNIT_LONG_FORMAT, UNIT_RECIPROCAL_FORMAT, UNIT_RECIPROCAL_SUPERSCRIPT_FORMAT };
            if (unitFormat == null && unitFormatOptions.Contains(valueFormat))
            {
                unitFormat = valueFormat;
                valueFormat = null;
            }

            hasUnitFormat = !string.IsNullOrEmpty(unitFormat);
            longUnit = unitFormat == UNIT_LONG_FORMAT; 
            superscript = unitFormat == UNIT_SHORT_SUPERSCRIPT_FORMAT || unitFormat == UNIT_RECIPROCAL_SUPERSCRIPT_FORMAT;
            reciprocal = unitFormat == UNIT_RECIPROCAL_FORMAT || unitFormat == UNIT_RECIPROCAL_SUPERSCRIPT_FORMAT;
        }

        public static string FormatUnitPowerNotation(string unit, int power, bool superscript = false)
        {
            if (power == 0)
            {
                return string.Empty;
            }

            if (power == 1)
            {
                return unit;
            }

            if (superscript)
            {
                var powerString = new string(power.ToString().Select(c => SuperscriptDigitMapping[c]).ToArray());
                return $"{unit}{powerString}";
            }

            return $"{unit}^{power}";
        }

        /// <summary>
        /// Formats a quantity to a readable string notation.
        /// A format can be specified to format both the value and the unit part in the following manner: "[VALUE_FORMAT]:[UNIT_FORMAT]"
        /// The value part can use the same formatting as any double value (Except for the 'C' & 'P' format)
        /// The unit part can be formatted using the following formats:
        /// "D" - default formatting (using abbreviation as specified in current instance of the quantity)
        /// "s" - Unit is formatted in its (short) abbreviation form like: unit[^power]
        /// "S" - Unit is formatted in its (short) abbreviation form with the use of superscript digits for powers.
        /// "Rs" - Unit is formatted in its (short) reciprocal form (Unit does not contain division symbols)
        /// "RS" - Unit is formatted in its (short) reciprocal form (Unit does not contain division symbols) with superscript digits for powers.
        /// "L" - Unit is formatted in its full (long) name
        /// </summary>
        /// <param name="quantity">The quantity to format</param>
        /// <param name="metadata">The metadata of the quantity</param>
        /// <param name="format">The format string in the form of "[VALUE_FORMAT]:[UNIT_FORMAT]" the value or unit format can be omitted causing it to use its default formatting</param>
        /// <param name="formatProvider">An optional format provider</param>
        /// <returns>Formatted quantity</returns>
        public static string ToString(this IQuantity quantity, IQuantityMetadata metadata, string format, IFormatProvider formatProvider)
        {
            ParseQuantityFormat(format, out var valueFormat, out var hasUnitFormat, out var longUnit, out _, out _);

            if (!string.IsNullOrEmpty(valueFormat))
            {
                switch (valueFormat[0])
                {
                    case 'C':
                    case 'P':
                        throw new ArgumentException($"Format '{valueFormat}' is invalid for a {nameof(IQuantity)}");
                }
            }

            if (!hasUnitFormat)
            {
                return $"{quantity.Value.ToString(valueFormat, formatProvider)} {quantity.Unit}";
            }

            if (!QuantityConversionHelper.TryGetFormattedUnitDefinition(quantity.Unit, format, metadata, out var result, out var abbreviation))
            {
                throw new ArgumentException($"Invalid unit '{quantity.Unit}'");
            }

            var formattedUnit = longUnit 
                ? result.Name
                : abbreviation;

            return $"{quantity.Value.ToString(valueFormat, formatProvider)} {formattedUnit}";
        }
    }
}