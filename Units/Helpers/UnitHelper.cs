using Apocalibs.Units.Contracts;
using Apocalibs.Units.Metadata.Contracts;
using Apocalibs.Units.Metadata.Models;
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
        private const string UNIT_REGEX = @"(?<OPERATOR>[\.·×*/])?(?<UNIT>[a-zA-Z0-9µ° ()""']+)(?<POWER>(\^-?\d+)|(⁻?[⁰¹²³⁴⁵⁶⁷⁸⁹]+))?";

        private static readonly IReadOnlyDictionary<char, char> SuperscriptDigitMapping = new Dictionary<char, char>()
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

        public delegate TQuantity CreateUnit<out TQuantity>(double originalValue, string originalUnit, double newValue, string newUnit) where TQuantity : IQuantity;

        private static string ConvertUnitPowerNotation(string unit, bool superscript, bool reciprocal)
        {
            var unitBuilder = new StringBuilder();
            var matches = Regex.Matches(unit, UNIT_REGEX);
            foreach (Match match in matches)
            {
                var unitOperatorMatch = match.Groups["OPERATOR"];
                var unitPowerMatch = match.Groups["POWER"];

                var unitPart = match.Groups["UNIT"].Value;
                var power = GetPowerValue(unitPowerMatch);

                string unitOperator = unitOperatorMatch.Success ? unitOperatorMatch.Value : string.Empty;
                if (reciprocal && unitOperator == "/")
                {
                    power *= -1;
                    unitOperator = ".";
                }

                if (!string.IsNullOrEmpty(unitOperator) && unitOperator != "/" && superscript)
                {
                    unitOperator = "·";
                }

                unitBuilder.Append(unitOperator);
                var unitPowerNotation = GetUnitPowerNotation(unitPart, power, superscript);
                unitBuilder.Append(unitPowerNotation);
            }

            return unitBuilder.ToString();
        }

        private static string GetFullname(IQuantity quantity, IQuantityMetadata metadata)
        {
            if (!TryGetBaseUnit(quantity.Unit, metadata, out _, out _, out var fullName))
            {
                throw new ArgumentException($"Invalid unit '{quantity.Unit}'");
            }

            return fullName;
        }

        private static string GetPowerDescription(string unit, int power)
        {
            switch (power)
            {
                case -3:
                    return $"{unit} cubed";

                case -2:
                    return $"{unit} squared";

                case -1:
                    return $"{unit}";

                case 0:
                    return string.Empty;

                case 1:
                    return unit;

                case 2:
                    return $"{unit} squared";

                case 3:
                    return $"{unit} cubed";

                default:
                    return power < 0 ? $"per {unit} to the {power}th" : $"{unit} to the {power}th";
            }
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

        public static TQuantity AsUnit<TQuantity, TQuantityMetadata>(
            this TQuantity currentUnit,
            string newUnit,
            double originalValue,
            string originalUnit,
            double factorToBaseUnit,
            string baseUnit,
            IQuantityMetadata metadata,
            CreateUnit<TQuantity> createUnit)
            where TQuantity : struct, IQuantity<TQuantity, TQuantityMetadata>
            where TQuantityMetadata : IQuantityMetadata, new()
        {
            if (string.IsNullOrWhiteSpace(newUnit))
            {
                throw new ArgumentNullException(nameof(newUnit));
            }

            if (newUnit == currentUnit.Unit)
            {
                return currentUnit;
            }

            //Prevent loss of precision, due to converting to and from SI (or other units).
            if (newUnit == originalUnit)
            {
                return createUnit(originalValue, originalUnit, originalValue, originalUnit);
            }

            if (TryGetBaseUnit(newUnit, metadata, out var prefix, out var newBaseUnit, out _))
            {
                double newValue;
                double prefixFactor = prefix;

                if (baseUnit == newBaseUnit)
                {
                    newValue = currentUnit.Value / prefixFactor * factorToBaseUnit;
                }
                else if (originalUnit == newBaseUnit)
                {
                    newValue = originalValue / prefixFactor;
                }
                else
                {
                    newValue = metadata.Units[newBaseUnit].Value.ConvertFromSI(currentUnit.AsSI().Value) / prefixFactor;
                }

                return createUnit(originalValue, originalUnit, newValue, newUnit);
            }

            if (!metadata.Units.ContainsKey(newUnit))
            {
                throw new ArgumentException($"Unknown {typeof(TQuantity).Name} newUnit: {newUnit}", nameof(newUnit));
            }

            return createUnit(originalValue, originalUnit,
                metadata.Units[newUnit].Value.ConvertFromSI(currentUnit.AsSI().Value),
                newUnit);
        }

        public static string GetUnitPowerNotation(string unit, int power, bool superscript = false)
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
        /// <param name="format">The format string in the form of "[VALUE_FORMAT]:[UNIT_FORMAT]" the value or unit format can be ommitted causing it to use its default formatting</param>
        /// <param name="formatProvider">An optional format provider</param>
        /// <returns>Formatted quantity</returns>
        public static string ToString(this IQuantity quantity, IQuantityMetadata metadata, string format, IFormatProvider formatProvider)
        {
            var formats = format?.Split(':') ?? Array.Empty<string>();

            if (formats.Length > 2)
            {
                throw new ArgumentException($"Invalid format '{format}' specified. ':' is used to split between value and unit formatting, only one of such separators is allowed");
            }

            var valueFormat = formats.Length > 0 ? formats[0] : null;
            var unitFormat = formats.Length > 1 ? formats[1] : null;

            const string UNIT_RECIPROCAL_FORMAT = "RS";
            const string UNIT_RECIPROCAL_SUPERSCRIPT_FORMAT = "Rs";
            const string UNIT_SHORT_FORMAT = "S";
            const string UNIT_SHORT_SUPERSCRIPT_FORMAT = "s";
            const string UNIT_DEFAULT_FORMAT = "D";
            const string UNIT_LONG_FORMAT = "L";

            var unitFormatOptions = new[] { UNIT_DEFAULT_FORMAT, UNIT_SHORT_FORMAT, UNIT_SHORT_SUPERSCRIPT_FORMAT, UNIT_LONG_FORMAT, UNIT_RECIPROCAL_FORMAT, UNIT_RECIPROCAL_SUPERSCRIPT_FORMAT };
            if (unitFormat == null && unitFormatOptions.Contains(valueFormat))
            {
                unitFormat = valueFormat;
                valueFormat = null;
            }

            string formattedUnit;
            switch (unitFormat)
            {
                case null:
                case UNIT_DEFAULT_FORMAT:
                    formattedUnit = quantity.Unit;
                    break;

                case UNIT_SHORT_FORMAT:
                case UNIT_RECIPROCAL_FORMAT:
                    formattedUnit = ConvertUnitPowerNotation(quantity.Unit, false, unitFormat.StartsWith("R"));
                    break;

                case UNIT_SHORT_SUPERSCRIPT_FORMAT:
                case UNIT_RECIPROCAL_SUPERSCRIPT_FORMAT:
                    formattedUnit = ConvertUnitPowerNotation(quantity.Unit, true, unitFormat.StartsWith("R"));
                    break;

                case UNIT_LONG_FORMAT:
                    formattedUnit = GetFullname(quantity, metadata);
                    break;

                default:
                    throw new ArgumentException($"Unknown unit format specified: '{unitFormat}'", nameof(format));
            }

            var formattedUnitWithExtensions = new StringBuilder(formattedUnit);
            var quantityType = quantity.GetType();
            foreach (var propertyInfo in quantityType.GetProperties(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance)
                .Where(p => typeof(IUnitFormatExtension).IsAssignableFrom(p.PropertyType)))
            {
                var value = (IUnitFormatExtension) propertyInfo.GetValue(propertyInfo.GetGetMethod().IsStatic ? null : quantity);
                formattedUnitWithExtensions.Append(value.GetUnitExtension(unitFormat));
            }

            if (!string.IsNullOrEmpty(valueFormat))
            {
                switch (valueFormat[0])
                {
                    case 'C':
                    case 'P':
                        throw new ArgumentException($"Format '{valueFormat}' is invalid for a {nameof(IQuantity)}");
                }
            }

            return $"{quantity.Value.ToString(valueFormat, formatProvider)} {formattedUnitWithExtensions}";
        }

        public static bool TryGetBaseUnit(string unit, IQuantityMetadata metadata, out double prefixFactor, out string baseUnit)
        {
            return TryGetBaseUnit(unit, metadata, out prefixFactor, out baseUnit, out _);
        }

        public static bool TryGetBaseUnit(string unit, IQuantityMetadata metadata, out double prefixFactor, out string baseUnit, out string fullName)
        {
            bool TryExtracTQuantityMetadataFromDimension(SIDimensions dimensionSubset, string unitPart, out IQuantityMetadata subMetadata, out PrefixData prefixPart,
                out string baseUnitPart)
            {
                subMetadata = null;
                prefixPart = null;
                baseUnitPart = string.Empty;

                return QuantityMetadataHelper.TryGetQuantityMetadataFromDimensions(dimensionSubset, out subMetadata)
                       && PrefixHelper.TryGetPrefix(unitPart, subMetadata, out prefixPart, out baseUnitPart);
            }

            bool TryExtracTQuantityMetadataFromBaseDimension(SIDimensions dimensionSubset, string unitPart, out IQuantityMetadata subMetadata,
                out PrefixData prefixPart,
                out string baseUnitPart)
            {
                subMetadata = null;
                prefixPart = null;
                baseUnitPart = string.Empty;

                var baseDimension = dimensionSubset.AsBaseDimensions();

                return !baseDimension.Equals(dimensionSubset)
                       && QuantityMetadataHelper.TryGetQuantityMetadataFromDimensions(baseDimension, out subMetadata)
                       && PrefixHelper.TryGetPrefix(unitPart, subMetadata, out prefixPart, out baseUnitPart);
            }

            //Is it a base unit?
            if (metadata.Units.ContainsKey(unit))
            {
                prefixFactor = 1;
                baseUnit = unit;
                fullName = metadata.Units[unit].Value.FullName;
                return true;
            }

            //Is it a unit composed of multiple sub-units or is it of a different magnitude?
            var matches = Regex.Matches(unit, UNIT_REGEX);

            if (matches.Count > 1)
            {
                var dimensions = metadata.Dimensions.GetDimensionParts().ToArray();

                if (matches.Count > dimensions.Length)
                {
                    throw new ArgumentException($"Found more dimensions for '{unit}' than expected.");
                }

                var dimensionSubsets = QuantityMetadataHelper.GetDimensionSubsets(metadata.Dimensions).ToArray();

                var baseUnitStringBuilder = new StringBuilder();
                var fullNameStringBuilder = new StringBuilder();
                prefixFactor = 1;
                var dimension = 0;

                foreach (Match match in matches)
                {
                    var unitOperatorMatch = match.Groups["OPERATOR"];
                    var unitPowerMatch = match.Groups["POWER"];

                    var unitPart = match.Groups["UNIT"].Value;
                    var power = GetPowerValue(unitPowerMatch);

                    if (unitOperatorMatch.Success && unitOperatorMatch.Value == "/")
                    {
                        power *= -1;
                    }

                    var dimensionToSearch = dimensions[dimension];

                    var found = false;
                    foreach (var dimensionSubset in dimensionSubsets.Where(d => d.Contains(dimensionToSearch)))
                    {
                        if (TryExtracTQuantityMetadataFromDimension(dimensionSubset, unitPart, out var subMetadata, out var prefixPart, out var baseUnitPart) ||
                            TryExtracTQuantityMetadataFromBaseDimension(dimensionSubset, unitPart, out subMetadata, out prefixPart, out baseUnitPart))
                        {
                            prefixFactor *= Math.Pow(prefixPart.Factor, power);
                            unitPart = baseUnitPart;

                            baseUnitStringBuilder.Append(dimension > 0 ? $".{unitPart}" : unitPart);
                            if (power != 1)
                            {
                                baseUnitStringBuilder.Append($"^{power}");
                            }

                            var fullNamePart = GetPowerDescription($"{prefixPart.Name}{subMetadata.Units[baseUnitPart].Value.FullName}", power);
                            var suffix = power < 0 ? " per " : " ";
                            fullNameStringBuilder.Append(dimension > 0 ? $"{suffix}{fullNamePart}" : fullNamePart);
                            dimension += subMetadata.Dimensions.GetDimensionMetadatas().Count();

                            found = true;
                            break;
                        }
                    }

                    if (!found)
                    {
                        throw new ArgumentException($"Unknown unit {unitPart}");
                    }
                }

                baseUnit = baseUnitStringBuilder.ToString();
                fullName = fullNameStringBuilder.ToString();

                return metadata.Units.ContainsKey(baseUnit);
            }

            //If unit contains a superscript formatted power, change it
            if (matches.Count == 1 && matches[0].Groups["POWER"].Success)
            {
                var unitPart = matches[0].Groups["UNIT"].Value;
                var power = GetPowerValue(matches[0].Groups["POWER"]);
                unit = GetUnitPowerNotation(unitPart, power);
            }

            //Is it a base unit with a prefix?
            if (PrefixHelper.TryGetPrefix(unit, metadata, out var prefix, out baseUnit))
            {
                prefixFactor = prefix.Factor;
                fullName = $"{prefix.Name}{metadata.Units[baseUnit].Value.FullName}";
                return true;
            }

            prefixFactor = 0;
            baseUnit = string.Empty;
            fullName = string.Empty;
            return false;
        }
    }
}