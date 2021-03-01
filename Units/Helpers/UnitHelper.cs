using Apocalibs.Units.Contracts;
using Apocalibs.Units.Metadata.Contracts;
using Apocalibs.Units.Metadata.Models;
using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Apocalibs.Units.Helpers
{
    internal static class UnitHelper
    {
        private const string UNIT_REGEX = @"(?<OPERATOR>/)?(?<UNIT>[a-zA-Z0-9µ° ()""']+)(?<POWER>\^-?\d+)?";

        public delegate TQuantity CreateUnit<out TQuantity>(double originalValue, string originalUnit, double newValue, string newUnit) where TQuantity : IQuantity;

        private static string GetFullname(IQuantity quantity, IQuantityMetadata metadata)
        {
            if (!TryGetBaseUnit(quantity.Unit, metadata, out _, out _, out var fullName))
            {
                throw new ArgumentException($"Invalid unit '{quantity.Unit}'");
            }

            return fullName;
        }

        private static string GetPowerNotation(string unit, int power)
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

        public static string ToString(this IQuantity quantity, IQuantityMetadata metadata, string format, IFormatProvider formatProvider)
        {
            var formats = format?.Split(':') ?? Array.Empty<string>();

            if (formats.Length > 2)
            {
                throw new ArgumentException($"Invalid format '{format}' specified. ':' is used to split between value and unit formatting, only one of such separators is allowed");
            }

            var valueFormat = formats.Length > 0 ? formats[0] : null;
            var unitFormat = formats.Length > 1 ? formats[1] : null;

            const string UNIT_SHORT_FORMAT = "S";
            const string UNIT_LONG_FORMAT = "L";

            if (unitFormat == null && (valueFormat == UNIT_SHORT_FORMAT || valueFormat == UNIT_LONG_FORMAT))
            {
                unitFormat = valueFormat;
                valueFormat = null;
            }

            string formattedUnit;
            switch (unitFormat)
            {
                case null:
                case UNIT_SHORT_FORMAT:
                    formattedUnit = quantity.Unit;
                    break;

                case UNIT_LONG_FORMAT:
                    formattedUnit = GetFullname(quantity, metadata);
                    break;

                default:
                    throw new ArgumentException($"Unknown unit format specified: '{unitFormat}'", nameof(format));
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

            return $"{quantity.Value.ToString(valueFormat, formatProvider)} {formattedUnit}";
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

                    var power = unitPowerMatch.Success ? int.Parse(unitPowerMatch.Value.TrimStart('^')) : 1;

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

                            var fullNamePart = GetPowerNotation($"{prefixPart.Name}{subMetadata.Units[baseUnitPart].Value.FullName}", power);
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