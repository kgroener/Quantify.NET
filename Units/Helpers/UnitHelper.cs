using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Types;
using Apocalibs.Units.Types.Metadata.Contracts;

namespace Apocalibs.Units.Helpers
{
    internal static class UnitHelper
    {
        private const string UNIT_REGEX = @"(?<OPERATOR>/)?(?<UNIT>[a-zA-Z0-9µ° ()]+)(?<POWER>\^-?\d+)?";

        public delegate TUnit CreateUnit<out TUnit>(double originalValue, string originalUnit, double newValue, string newUnit) where TUnit : IValueWithUnit;

        public static bool TryGetBaseUnit(string unit, IUnitMetadata metadata, out double prefixFactor, out string baseUnit)
        {
            if (metadata.Units.ContainsKey(unit))
            {
                prefixFactor = 1;
                baseUnit = unit;
                return true;
            }

            var matches = Regex.Matches(unit, UNIT_REGEX);
            if (matches.Count > 0)
            {
                var baseUnitStringBuilder = new StringBuilder();
                prefixFactor = 1;
                var dimension = 0;
                var dimensions = metadata.Dimensions.GetDimensionMetadatas().ToArray();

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

                    if (PrefixHelper.TryGetPrefix(unitPart, dimensions[dimension], out var prefixPart, out var baseUnitPart))
                    {
                        prefixFactor *= Math.Pow(prefixPart.Factor, power);
                        unitPart = baseUnitPart;
                    }

                    if (!dimensions[dimension].Units.ContainsKey(unitPart))
                    {
                        throw new ArgumentException($"Unknown unit '{unitPart}'");
                    }

                    baseUnitStringBuilder.Append(dimension > 0 ? $".{unitPart}" : unitPart);

                    if (power != 1)
                    {
                        baseUnitStringBuilder.Append($"^{power}");
                    }

                    dimension++;
                }

                baseUnit = baseUnitStringBuilder.ToString();
                return true;
            }

            if (PrefixHelper.TryGetPrefix(unit, metadata, out var prefix, out baseUnit))
            {
                prefixFactor = prefix.Factor;
                return true;
            }

            prefixFactor = 0;
            baseUnit = string.Empty;
            return false;
        }

        public static TUnit AsUnit<TUnit, TUnitMetadata>(
            this TUnit currentUnit,
            string newUnit,
            double originalValue,
            string originalUnit,
            double factorToBaseUnit,
            string baseUnit,
            IUnitMetadata metadata,
            CreateUnit<TUnit> createUnit)
            where TUnit : IValueWithUnit<TUnit, TUnitMetadata>
            where TUnitMetadata : IUnitMetadata, new()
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

            if (TryGetBaseUnit(newUnit, metadata, out var prefixFactor, out var newBaseUnit))
            {
                double newValue;

                if (baseUnit == newBaseUnit)
                {
                    newValue = (currentUnit.Value / prefixFactor) * factorToBaseUnit;
                }
                else if (originalUnit == newBaseUnit)
                {
                    newValue = originalValue / prefixFactor;
                }
                else
                {
                    newValue = metadata.Units[newBaseUnit].ConvertFromSI(currentUnit.AsSI().Value) / prefixFactor;
                }

                return createUnit(originalValue, originalUnit, newValue, newUnit);
            }

            if (!metadata.Units.ContainsKey(newUnit))
            {
                throw new ArgumentException($"Unknown {nameof(Velocity)} newUnit: {newUnit}", nameof(newUnit));
            }

            return createUnit(originalValue, originalUnit,
                metadata.Units[newUnit].ConvertFromSI(currentUnit.AsSI().Value),
                newUnit);
        }
    }
}