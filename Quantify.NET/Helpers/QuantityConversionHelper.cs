using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Quantify.NET.Contracts;
using Quantify.NET.Metadata.Contracts;
using Quantify.NET.Metadata.Models;

namespace Quantify.NET.Helpers
{
    internal static class QuantityConversionHelper
    {
        public delegate TQuantity CreateUnit<out TQuantity>(double originalValue, string originalUnit, double newValue, string newUnit) where TQuantity : IQuantity;

        private static ConcurrentDictionary<IQuantityMetadata, QuantityComposition[]> QuantityCompositions => new ConcurrentDictionary<IQuantityMetadata, QuantityComposition[]>();
        private static ConcurrentDictionary<string, Func<double, double>> QuantityConversionMethodCache => new ConcurrentDictionary<string, Func<double, double>>();

        public static TQuantity AsUnit<TQuantity, TUnit, TQuantityMetadata>(
                     this TQuantity currentUnit,
             string newUnit,
             double originalValue,
             string originalUnit,
             IQuantityMetadata metadata,
             CreateUnit<TQuantity> createUnit)
             where TQuantity : struct, IQuantity<TQuantity, TUnit, TQuantityMetadata>
             where TQuantityMetadata : IQuantityMetadata, new()
             where TUnit : struct
        {
            if (string.IsNullOrWhiteSpace(newUnit))
            {
                throw new ArgumentNullException(nameof(newUnit));
            }

            if (newUnit == currentUnit.Unit)
            {
                return currentUnit;
            }

            //Prevent loss of precision, due to round-trip conversions.
            if (newUnit == originalUnit)
            {
                return createUnit(originalValue, originalUnit, originalValue, originalUnit);
            }

            var conversionMethod = GetQuantityConversionMethod(currentUnit.Unit, newUnit, metadata);

            return createUnit(originalValue, originalUnit, conversionMethod(currentUnit.Value), newUnit);
        }

        /// <summary>
        /// Gets all (known) possible combinations of sub-quantities to express a certain derived-quantity
        /// </summary>
        /// <param name="metadata"></param>
        /// <returns></returns>
        public static IEnumerable<QuantityComposition> GetQuantityCompositions(IQuantityMetadata metadata)
        {
            return QuantityCompositions.GetOrAdd(metadata, (m) =>
            {
                var compositions = new List<QuantityComposition>();
                foreach (var composition in m.Compositions)
                {
                    var compositionParts = ProcessCompositionExpression(composition, m);

                    var newCompositions = new List<(QuantityComposition NewComposition, int Offset)>
                    {
                        (new QuantityComposition(composition, compositionParts), 0)
                    };

                    foreach (var part in compositionParts
                        .Select((v, i) => new { Value = v, Index = i })
                        .Where(v => v.Value.Metadata.Compositions.Any()))
                    {
                        foreach (var (newComposition, offset) in newCompositions.ToArray())
                        {
                            foreach (var replacement in GetQuantityCompositions(part.Value.Metadata))
                            {
                                var copy = newComposition.Parts.ToList();
                                var subPartReplacement = replacement.Parts
                                    .Select(replacementPart => new QuantityCompositionPart(replacementPart.Metadata)
                                    {
                                        Power = replacementPart.Power * part.Value.Power
                                    }).ToArray();

                                copy.RemoveAt(part.Index + offset);
                                copy.InsertRange(part.Index + offset, subPartReplacement);
                                newCompositions.Add((new QuantityComposition(composition, copy.ToArray()), offset + subPartReplacement.Length - 1));
                            }
                        }
                    }

                    compositions.AddRange(newCompositions.Select(c => c.NewComposition).ToArray());
                }

                return compositions.ToArray();
            });
        }

        private static Func<double, double> GetQuantityConversionMethod(string unitFrom, string unitTo, IQuantityMetadata metadata)
        {
            return QuantityConversionMethodCache.GetOrAdd($"[{metadata.GetType().Name}] {unitFrom}->{unitTo}", (k) =>
            {
                if (!TryGetUnitDefinition(unitFrom, metadata, out var unitFromDefinition) || !TryGetUnitDefinition(unitTo, metadata, out var unitToDefinition))
                {
                    throw new ArgumentException($"Invalid unit conversion: {unitFrom} -> {unitTo}. Some units might not be recognized.");
                }

                var f1 = unitFromDefinition.FactorToSI;
                var a1 = unitFromDefinition.PreFactorOffset;
                var b1 = unitFromDefinition.PostFactorOffset;

                var f2 = unitToDefinition.FactorToSI;
                var a2 = unitToDefinition.PreFactorOffset;
                var b2 = unitToDefinition.PostFactorOffset;

                if (unitFromDefinition.LogarithmicScale.HasValue || unitToDefinition.LogarithmicScale.HasValue)
                {
                    Func<double, double> toSI;
                    if (unitFromDefinition.LogarithmicScale.HasValue)
                    {
                        var p1 = unitFromDefinition.LogarithmicScale.Value;
                        toSI = (v) => Math.Pow(p1, (v + a1) * f1) + b1;
                    }
                    else
                    {
                        toSI = (v) => ((v + a1) * f1) + b1;
                    }

                    Func<double, double> fromSI;
                    if (unitToDefinition.LogarithmicScale.HasValue)
                    {
                        var p2 = unitToDefinition.LogarithmicScale.Value;
                        fromSI = (v) => (Math.Log(v-b2)/(f2*Math.Log(p2)))-a2;
                    }
                    else
                    {
                        fromSI = (v) => ((v - b2) / f2) - a2;
                    }

                    return (v) => fromSI(toSI(v));
                }

                var f = f1 / f2;
                var o = (a1 * f) - a2 + ((b1 - b2) / f2);

                return (v) => o + (f * v);

            });
        }

        public static QuantityCompositionPart[] ProcessCompositionExpression(Expression<Func<QuantityContainer, double>> expression, object instance)
        {
            if (!(expression is LambdaExpression lambdaExpression))
            {
                throw new ArgumentException();
            }

            return GetQuantityMetadatas(lambdaExpression.Body, instance);
        }

        public static bool TryGetUnitDefinition(string unit, IQuantityMetadata metadata, out UnitDefinition result)
        {
            return TryGetFormattedUnitDefinition(unit, null, metadata, out result, out _);
        }

        public static bool TryGetFormattedUnitDefinition(string unit, string format, IQuantityMetadata metadata, out UnitDefinition result, out string formattedAbbreviation)
        {
            if (PrefixHelper.TryGetPrefix(unit, metadata, out var prefixPart, out var unitWithoutPrefix))
            {
                var unitDefinition = metadata.Units[unitWithoutPrefix].Value;
                var name = $"{prefixPart.Name}{unitDefinition.Name}";

                formattedAbbreviation = unit;
                result = new UnitDefinition(
                    name,
                    unitDefinition.FactorToSI * prefixPart.Factor,
                    unitDefinition.PreFactorOffset * prefixPart.Factor,
                    unitDefinition.PostFactorOffset * prefixPart.Factor,
                    unitDefinition.LogarithmicScale,
                    unitDefinition.Flags);

                return true;
            }

            if (TryGetUnitDefinitionFromUnitComposition(unit, format, metadata, out result, out formattedAbbreviation))
            {
                return true;
            }

            formattedAbbreviation = null;
            result = null;
            return false;
        }

        private static bool TryGetUnitDefinitionFromUnitComposition(string unit, string format, IQuantityMetadata metadata, out UnitDefinition result, out string formattedAbbreviation)
        {
            UnitHelper.ParseQuantityFormat(format, out _, out _, out _, out var superscript, out var reciprocal);

            var unitParts = SplitUnit(unit);

            var compositionsToTry = new Queue<QuantityCompositionPart[]>(
                metadata.Compositions
                    .Select(c => ProcessCompositionExpression(c, metadata))
                    .Where(c => c.Length <= unitParts.Length));

            while (compositionsToTry.Count > 0)
            {
                var compositionParts = compositionsToTry.Dequeue();

                var flags = UnitMetadataFlags.IsComposedOfMultipleBaseUnits;
                var factorToSI = 1.0;
                var compositionPartIndex = 0;
                var found = true;
                var nameBuilder = new StringBuilder();
                var abbreviationBuilder = new StringBuilder();

                foreach (var unitPart in unitParts)
                {
                    var compositionPart = compositionParts[compositionPartIndex];

                    if (PrefixHelper.TryGetPrefix(unitPart.Abbreviation, compositionPart.Metadata, out var prefix, out var baseUnit))
                    {
                        var prefixFactor = Math.Pow(prefix.Factor, compositionPart.Power);
                        var unitDefinition = compositionPart.Metadata.Units[baseUnit].Value;

                        factorToSI *= Math.Pow(unitDefinition.FactorToSI, compositionPart.Power) * prefixFactor;

                        var formatAsReciprocal = reciprocal || compositionParts.Length > 2;
                        AppendFormattedAbbreviation(
                            abbreviationBuilder,
                            unitPart.Abbreviation,
                            format,
                            unitDefinition,
                            compositionPart,
                            compositionPartIndex,
                            formatAsReciprocal,
                            superscript);

                        AppendFormattedName(nameBuilder, prefix, format, unitDefinition, compositionPartIndex, compositionPart);

                        flags |= compositionPart.Metadata.Units[baseUnit].Value.Flags & ~UnitMetadataFlags.SI;
                    }
                    else
                    {
                        foreach (var expandedComposition in GetExpandedCompositions(compositionParts, compositionPart, compositionPartIndex, unitParts.Length))
                        {
                            compositionsToTry.Enqueue(expandedComposition);
                        }

                        found = false;
                        break;
                    }

                    if (++compositionPartIndex == compositionParts.Length)
                    {
                        break;
                    }
                }

                if (!found)
                {
                    continue;
                }

                var fullName = metadata.FormatUnitName(nameBuilder.ToString(), flags);
                formattedAbbreviation = metadata.FormatUnitAbbreviation(abbreviationBuilder.ToString(), flags, format);
                result = new UnitDefinition(fullName, factorToSI, flags: flags);
                return true;
            }

            formattedAbbreviation = null;
            result = null;
            return false;
        }

        private static (string Abbreviation, int Power)[] SplitUnit(string unit)
        {
            var matches = Regex.Matches(unit, UnitHelper.UNIT_REGEX);

            return matches.Cast<Match>().Select(m =>
            {
                var unitOperatorMatch = m.Groups["OPERATOR"];
                var unitPowerMatch = m.Groups["POWER"];

                var unitPart = m.Groups["UNIT"].Value;
                var power = GetPowerValue(unitPowerMatch);

                if (unitOperatorMatch.Value == "/")
                {
                    power *= -1;
                }

                return (Abbreviation: unitPart, Power: power);
            }).ToArray();
        }

        private static IEnumerable<QuantityCompositionPart[]> GetExpandedCompositions(
            QuantityCompositionPart[] quantityCompositionParts,
            QuantityCompositionPart compositionPartToExpand,
            int compositionPartIndex, int unitParts)
        {
            var compositionPartSubParts = compositionPartToExpand.Metadata.Compositions.Select(c => ProcessCompositionExpression(c, compositionPartToExpand.Metadata));

            foreach (var subParts in compositionPartSubParts)
            {
                if (subParts.Length > unitParts)
                {
                    continue;
                }

                foreach (var subPart in subParts)
                {
                    subPart.Power *= compositionPartToExpand.Power;
                }

                var copy = quantityCompositionParts.ToList();
                copy.RemoveAt(compositionPartIndex);
                copy.InsertRange(compositionPartIndex, subParts);

                yield return copy.ToArray();
            }
        }

        private static void AppendFormattedAbbreviation(
            StringBuilder abbreviationBuilder,
            string abbreviationPart,
            string format,
            UnitDefinition unitDefinition,
            QuantityCompositionPart compositionPart,
            int compositionPartIndex,
            bool reciprocal,
            bool superscript)
        {
            var abbreviationPower = compositionPart.Power;
            if (compositionPartIndex > 0)
            {
                if (reciprocal)
                {
                    abbreviationBuilder.Append(superscript ? "·" : ".");
                }
                else
                {
                    abbreviationBuilder.Append("/");
                    abbreviationPower *= -1;
                }
            }

            var abbreviation = UnitHelper.FormatUnitPowerNotation(abbreviationPart, abbreviationPower, superscript);
            abbreviation = compositionPart.Metadata.FormatUnitAbbreviation(abbreviation, unitDefinition.Flags, format);
            abbreviationBuilder.Append(abbreviation);
        }

        private static void AppendFormattedName(
            StringBuilder nameBuilder,
            PrefixData prefix,
            string format,
            UnitDefinition unitDefinition,
            int compositionPartIndex,
            QuantityCompositionPart compositionPart)
        {
            if (compositionPartIndex > 0)
            {
                nameBuilder.Append(compositionPart.Power > 0 ? " " : " per ");
            }

            var name = AddPowerDescription($"{prefix.Name}{unitDefinition.Name}", compositionPart.Power);
            name = compositionPart.Metadata.FormatUnitName(name, unitDefinition.Flags, format);
            nameBuilder.Append(name);
        }

        private static string AddPowerDescription(string unit, int power)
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

            bool isNegative = unitPowerMatch.Value[0] == UnitHelper.SuperscriptDigitMapping['-'];
            var power = 0;
            foreach (var c in unitPowerMatch.Value.Skip(isNegative ? 1 : 0))
            {
                power *= 10;
                power += UnitHelper.SuperscriptDigitMapping.SingleOrDefault(m => m.Value == c).Key - '0';
            }

            return isNegative ? -power : power;
        }

        private static IQuantityMetadata GetQuantityMetadataFromMemberExpression(MemberExpression memberExpression)
        {
            if (!(memberExpression.Member is PropertyInfo propertyInfo))
            {
                throw new InvalidOperationException($"Expected a property.");
            }

            if (!typeof(IQuantity).IsAssignableFrom(propertyInfo.PropertyType))
            {
                throw new InvalidOperationException($"Expected a property of type {nameof(IQuantity)}.");
            }

            var metadataProperty = propertyInfo.PropertyType.GetProperty("Metadata", BindingFlags.Static | BindingFlags.NonPublic);
            if (metadataProperty == null)
            {
                throw new InvalidOperationException($"No Metadata property found on type {propertyInfo.PropertyType}");
            }

            return (IQuantityMetadata)metadataProperty.GetValue(null);
        }

        private static IQuantityMetadata GetQuantityMetadataFromMethodExpression(MethodCallExpression methodCallExpression)
        {
            var returnType = methodCallExpression.Method.ReturnType;

            if (!typeof(IQuantity).IsAssignableFrom(returnType))
            {
                return null;
            }

            var metadataProperty = returnType.GetProperty("Metadata", BindingFlags.Static | BindingFlags.NonPublic);
            if (metadataProperty == null)
            {
                throw new InvalidOperationException($"No Metadata property found on type {returnType}");
            }

            return (IQuantityMetadata)metadataProperty.GetValue(null);
        }

        private static QuantityCompositionPart[] GetQuantityMetadatas(Expression expression, object metadata)
        {
            switch (expression)
            {
                case BinaryExpression binaryExpression:
                    {
                        var leftBody = binaryExpression.Left;
                        var rightBody = binaryExpression.Right;

                        if (IsPowerNotation(binaryExpression))
                        {
                            var quantityPart = GetQuantityPowerCompositionPart(rightBody, leftBody, metadata);
                            return new[] { quantityPart };
                        }

                        var leftQuantities = GetQuantityMetadatas(leftBody, metadata);
                        var rightQuantities = GetQuantityMetadatas(rightBody, metadata);

                        if (binaryExpression.NodeType == ExpressionType.Divide)
                        {
                            foreach (var rightQuantity in rightQuantities)
                            {
                                rightQuantity.Power *= -1;
                            }
                        }

                        return leftQuantities.Concat(rightQuantities).ToArray();
                    }
                case UnaryExpression unaryExpression:
                    {
                        return GetQuantityMetadatas(unaryExpression.Operand, metadata);
                    }
                case MemberExpression memberExpression:
                    {
                        var quantityMetadata = GetQuantityMetadataFromMemberExpression(memberExpression);

                        return new[] { new QuantityCompositionPart(quantityMetadata) };
                    }
                case MethodCallExpression methodCallExpression:
                    {
                        var quantityMetadata = GetQuantityMetadataFromMethodExpression(methodCallExpression);

                        return new[] { new QuantityCompositionPart(quantityMetadata) };
                    }
            }

            return Array.Empty<QuantityCompositionPart>();
        }

        private static QuantityCompositionPart GetQuantityPowerCompositionPart(Expression rightBody, Expression leftBody, object metadata)
        {
            int powerValue;
            switch (rightBody)
            {
                case ConstantExpression rightConstantExpression:
                    {
                        powerValue = (int)rightConstantExpression.Value;
                        break;
                    }
                case MemberExpression rightMemberExpression:
                    {
                        switch (rightMemberExpression.Member)
                        {
                            case PropertyInfo propertyInfo:
                                powerValue = (int)propertyInfo.GetValue(metadata);
                                break;

                            case FieldInfo fieldInfo:
                                powerValue = (int)fieldInfo.GetValue(metadata);
                                break;

                            default:
                                throw new NotSupportedException();
                        }
                    }
                    break;

                default:
                    throw new InvalidOperationException("Only powers to a constant integer or readonly field are allowed");
            }

            if (!(leftBody is MemberExpression memberExpression))
            {
                throw new InvalidOperationException("Only powers on a Quantity are allowed");
            }

            var memberMetadata = GetQuantityMetadataFromMemberExpression(memberExpression);

            var quantityPart = new QuantityCompositionPart(memberMetadata) { Power = powerValue };
            return quantityPart;
        }

        private static bool IsPowerNotation(BinaryExpression binaryExpression)
        {
            return binaryExpression.NodeType == ExpressionType.ExclusiveOr || binaryExpression.NodeType == ExpressionType.Power;
        }

        internal class QuantityComposition
        {
            public QuantityComposition(Expression<Func<QuantityContainer, double>> compositionExpression, QuantityCompositionPart[] parts)
            {
                Expression = compositionExpression;
                Parts = parts;
            }

            public Expression<Func<QuantityContainer, double>> Expression { get; }
            public QuantityCompositionPart[] Parts { get; }
        }
    }

    internal class QuantityCompositionPart
    {
        public QuantityCompositionPart(IQuantityMetadata metadata)
        {
            Metadata = metadata;
            Power = 1;
        }

        public IQuantityMetadata Metadata { get; }
        public int Power { get; set; }

        public override string ToString()
        {
            return $"{Metadata.GetType().Name}^{Power}";
        }
    }
}