using Microsoft.CodeAnalysis;
using Quantify.NET.SourceGenerators.Extensions;
using Quantify.NET.SourceGenerators.Generators.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Quantify.NET.SourceGenerators.Generators
{
    internal static class UnitPartsGenerator
    {
        private static readonly Dictionary<string, CompositionData[]> QuantityCompositions = new Dictionary<string, CompositionData[]>();

        public static (UnitPartsItemBase[] Start, UnitPartsItemBase[] Parts) GetUnitPartsFromCompositions(
            QuantityConstructionData constructionData,
            Dictionary<string, UnitProperty[]> constructedUnits)
        {
            const string UNIT_COMPOSITION_ATTRIBUTE = "Quantify.NET.Attributes.UnitDefinitionFromCompositionAttribute";

            var compositions = constructionData.MetadataSymbol.GetAttributes()
                .Where(a => a.AttributeClass.ToDisplayString() == UNIT_COMPOSITION_ATTRIBUTE)
                .Select(a => new CompositionData(a, constructionData))
                .ToArray();

            QuantityCompositions.Add(constructionData.GetFullName(false), compositions);

            List<IEnumerable<UnitPartsItemBase>> unitCompositions = compositions
                .Select(composition => GenerateUnitPartsFromCompositionAttribute(composition, constructionData, constructedUnits))
                .ToList();

            unitCompositions.Add(CreateUnitCompositionFromUnitDefinition(constructionData, constructedUnits[constructionData.GetFullName(false)]));

            if (unitCompositions.Count == 1)
            {
                return (Start: unitCompositions.Select(u => u.First()).ToArray(), Parts: unitCompositions.Single().Skip(1).ToArray());
            }

            var startingCompositions = unitCompositions.Select(u => u.First()).GroupBy(u => u.GetType());
            var mergedStartingCompositions = new List<UnitPartsItemBase>();
            var parts = unitCompositions.SelectMany(u => u.Skip(1))
                .DistinctBy(u => u.UnitPartTypeName)
                .ToDictionary(kv => kv.UnitPartTypeName, kv => kv);

            foreach (var startingCompositionType in startingCompositions)
            {
                if (startingCompositionType.Count() <= 1)
                {
                    mergedStartingCompositions.AddRange(startingCompositionType);
                    continue;
                }

                MergedUnitPartsItem mergedParts;
                UnitPartsItemBase startingUnitPartItem;
                if (startingCompositionType.Key == typeof(UnitPartItem))
                {
                    var prefixTypes = startingCompositionType.Cast<UnitPartItem>().Select(t => t.PrefixType).ToArray();
                    var prefixParts = prefixTypes.Select(p => parts[p]).ToArray();

                    mergedParts = new MergedUnitPartsItem(prefixParts);
                    startingUnitPartItem = new UnitPartItem("Start", mergedParts.UnitPartTypeName, startingCompositionType.SelectMany(s => s.Properties).ToArray());

                    foreach (var prefixType in prefixTypes)
                    {
                        parts.Remove(prefixType);
                    }
                }
                else if (startingCompositionType.Key == typeof(PerUnitPartsItem))
                {
                    mergedParts = new MergedUnitPartsItem(startingCompositionType.ToArray());
                    startingUnitPartItem = new PerUnitPartsItem("Start", mergedParts.UnitPartTypeName);
                }
                else
                {
                    throw new NotSupportedException();
                }

                parts.Add(mergedParts.UnitPartTypeName, mergedParts);
                mergedStartingCompositions.Add(startingUnitPartItem);
            }

            return (Start: mergedStartingCompositions.ToArray(), Parts: parts.Values.ToArray());
        }

        private static IEnumerable<UnitPartsItemBase> CreateUnitCompositionFromUnitDefinition(QuantityConstructionData constructionData, UnitProperty[] constructedUnit)
        {
            var units = ConstructProperties(constructedUnit, $"{constructionData.QuantityUnitName}{constructionData.GenericTypeDefinition}");

            yield return new UnitPartItem(constructionData.QuantityName, units.Select(u => u.PropertyCode).ToArray());
            yield return new PrefixUnitPartItem(constructionData.QuantityName, units.Where(u => u.PrefixAllowed).Select(u => u.PropertyCode).ToArray());
        }

        private static string GetUnconstructedTypeName(string typeArgument)
        {
            const string GENERIC_TYPE_PART = "<(?<GenericType>[a-zA-Z0-9 ]+,?)+>";
            var genericTypesMatch = Regex.Match(typeArgument, GENERIC_TYPE_PART);
            if (genericTypesMatch.Success)
            {
                var captures = genericTypesMatch.Groups["GenericType"].Captures.Count;
                var unconstructedGenericPart = $"<{new string(',', captures - 1)}>";
                return Regex.Replace(typeArgument, GENERIC_TYPE_PART, unconstructedGenericPart);
            }

            return typeArgument;
        }

        private static string DetermineNextType(CompositionData definition, QuantityConstructionData constructionData, int numberOfCompositionParts, int i, int power)
        {
            string nextType;
            if (i + 1 >= numberOfCompositionParts)
            {
                nextType = $"{constructionData.QuantityUnitName}{constructionData.GenericTypeDefinition}";
            }
            else
            {
                var nextPower = definition.Definition[i + 1].Power;
                nextType = definition.Definition[i + 1].Type
                    .Split('.').Last().Replace("<", "").Replace(">", "").Replace(",", "_");

                nextType = $"{nextType}UnitPart";

                if (power > 0 && nextPower < 0)
                {
                    nextType = $"Per{nextType}";
                }
            }

            return nextType;
        }

        private static IEnumerable<UnitPartsItemBase> GenerateUnitPartsFromCompositionAttribute(
            CompositionData compositionData,
            QuantityConstructionData constructionData,
            Dictionary<string, UnitProperty[]> constructedUnits)
        {
            var numberOfCompositionParts = compositionData.Definition.Length;
            var previousPower = 1;

            List<(string Type, int Power)[]> compositions = new List<(string Type, int Power)[]>();
            compositions.Add(compositionData.Definition);

            while (compositions.Any())
            {
                var currentComposition = compositions.First();
                compositions.RemoveAt(0);

                foreach (var composition in currentComposition.Select((c, i) => new { Composition = c, Index = i }))
                {
                    var typeArgument = composition.Composition.Type;
                    var power = composition.Composition.Power;

                    var nextType = DetermineNextType(compositionData, constructionData, numberOfCompositionParts, composition.Index, power);
                    var compositionPartName = typeArgument.Split('.').Last().Replace("<", "").Replace(">", "").Replace(",", "_");

                    if (previousPower > 0 && power < 0)
                    {
                        yield return new PerUnitPartsItem(compositionPartName);
                    }

                    var type = GetUnconstructedTypeName(typeArgument);
                    if (!type.Contains("."))
                    {
                        type = $"{constructionData.QuantityNamespace}.{type}";
                    }

                    if (!constructedUnits.ContainsKey(type))
                    {
                        throw new InvalidOperationException();
                    }

                    if (QuantityCompositions.ContainsKey(type))
                    {
                        foreach (var qc in QuantityCompositions[type])
                        {
                            var compositionCopy = currentComposition.ToList();
                            compositionCopy.RemoveAt(composition.Index);
                            compositionCopy.InsertRange(composition.Index, qc.Definition.Select(x => (x.Type, x.Power * power)));
                            compositions.Add(compositionCopy.ToArray());
                        }
                    }

                    var properties = constructedUnits[type];

                    (string PropertyCode, bool PrefixAllowed)[] allConstructedProperties = ConstructProperties(properties, nextType, power);

                    yield return new UnitPartItem(compositionPartName, allConstructedProperties.Select(p => p.PropertyCode).ToArray());
                    yield return new PrefixUnitPartItem(compositionPartName, allConstructedProperties.Where(p => p.PrefixAllowed).Select(p => p.PropertyCode).ToArray());

                    previousPower = power;
                }
            }
        }

        private static (string PropertyCode, bool PrefixAllowed)[] ConstructProperties(UnitProperty[] properties, string nextType, int power = 1)
        {
            List<(string PropertyCode, bool PrefixAllowed)> allConstructedProperties = new List<(string PropertyCode, bool PrefixAllowed)>();

            foreach (var property in properties.DistinctBy(p => p.PropertyName))
            {
                string propertyName;
                string propertyValue;

                switch (power)
                {
                    case 0:
                    case 1:
                        propertyName = property.PropertyName;
                        propertyValue = property.PropertyValue;
                        break;

                    case -1:
                        propertyName = property.PropertyName;
                        propertyValue = $"{property.PropertyValue}^{power}";
                        break;

                    case 2:
                    case -2:
                        propertyName = $"{property.PropertyName}Squared";
                        propertyValue = $"{property.PropertyValue}^{power}";
                        break;

                    case 3:
                    case -3:
                        propertyName = $"{property.PropertyName}Cubed";
                        propertyValue = $"{property.PropertyValue}^{power}";
                        break;

                    default:
                        propertyName = $"{property.PropertyName}ToThe{Math.Abs(power)}thPower";
                        propertyValue = $"{property.PropertyValue}^{power}";
                        break;
                }

                var propertyCode = $"public {nextType} {propertyName} => new {nextType}(\"{{_prefix}}{propertyValue}\");";
                allConstructedProperties.Add((propertyCode, property.PrefixAllowed));
            }

            return allConstructedProperties.ToArray();
        }

        [Serializable]
        internal abstract class UnitPartsItemBase
        {
            public UnitPartsItemBase(string name)
            {
                UnitPartTypeName = $"{name}UnitPart";
            }

            public string UnitPartTypeName { get; }
            public string[] Properties { get; protected set; }

            public abstract string GenerateAsStandaloneSourceCode();

            public abstract string GenerateAsContainedCode();
        }

        private class CompositionData
        {
            public CompositionData(AttributeData attributeData, QuantityConstructionData data)
            {
                var numberOfCompositionParts = attributeData.ConstructorArguments.Count() / 2;

                Definition = Enumerable.Range(0, numberOfCompositionParts)
                    .Select(i => (
                        Type: GetQuantityType(attributeData, i, data),
                        Power: (int)(attributeData.ConstructorArguments[(i * 2) + 1].Value ?? 1)))
                    .ToArray();
            }

            public (string Type, int Power)[] Definition { get; }

            private static string GetQuantityType(AttributeData attributeData, int i, QuantityConstructionData data)
            {
                var type = attributeData.ConstructorArguments[i * 2].Value.ToString();
                if (!type.Contains("."))
                {
                    return $"{data.QuantityNamespace}.{type}";
                }

                return type;
            }
        }

        [Serializable]
        private class MergedUnitPartsItem : UnitPartsItemBase
        {
            public MergedUnitPartsItem(params UnitPartsItemBase[] startingParts) : base(GetMergedName(startingParts))
            {
                Properties = startingParts.SelectMany(p => p.Properties).ToArray();
            }

            public override string GenerateAsStandaloneSourceCode()
            {
                return $@"
        public readonly struct {UnitPartTypeName}
        {{
            private readonly string _prefix;

            internal {UnitPartTypeName}(string prefix)
            {{
                _prefix = string.IsNullOrEmpty(prefix) ? string.Empty : ""{{prefix}}."";
            }}

            {string.Join($"{Environment.NewLine}\t\t\t", Properties)}
        }}
";
            }

            public override string GenerateAsContainedCode()
            {
                return string.Join($"{Environment.NewLine}\t\t", Properties
                    .Select(p => p
                        .Replace("public ", "public static ")
                        .Replace("{_prefix}", "")));
            }

            private static string GetMergedName(UnitPartsItemBase[] parts)
            {
                return $"Merged{string.Join("And", parts.Select(p => p.UnitPartTypeName.Replace("UnitPart", "")))}";
            }
        }

        [Serializable]
        private class UnitPartItem : UnitPartsItemBase
        {
            public UnitPartItem(string typeName, string prefixType, string[] properties) : base(typeName)
            {
                Properties = properties;
                PrefixType = prefixType;
            }

            public UnitPartItem(string typeName, string[] properties) : base(typeName)
            {
                Properties = properties;
                PrefixType = $"Prefix{UnitPartTypeName}";
            }

            public string PrefixType { get; }

            public override string GenerateAsContainedCode()
            {
                return $@"
        public static {PrefixType} Yotta => new {PrefixType}($""Y"");
        public static {PrefixType} Zetta => new {PrefixType}($""Z"");
        public static {PrefixType} Exa => new {PrefixType}($""E"");
        public static {PrefixType} Peta => new {PrefixType}($""P"");
        public static {PrefixType} Tera => new {PrefixType}($""T"");
        public static {PrefixType} Giga => new {PrefixType}($""G"");
        public static {PrefixType} Mega => new {PrefixType}($""M"");
        public static {PrefixType} Kilo => new {PrefixType}($""k"");
        public static {PrefixType} Hecto => new {PrefixType}($""h"");
        public static {PrefixType} Deca => new {PrefixType}($""da"");
        public static {PrefixType} Deci => new {PrefixType}($""d"");
        public static {PrefixType} Centi => new {PrefixType}($""c"");
        public static {PrefixType} Milli => new {PrefixType}($""m"");
        public static {PrefixType} Micro => new {PrefixType}($""µ"");
        public static {PrefixType} Nano => new {PrefixType}($""n"");
        public static {PrefixType} Pico => new {PrefixType}($""p"");
        public static {PrefixType} Femto => new {PrefixType}($""f"");
        public static {PrefixType} Atto => new {PrefixType}($""a"");
        public static {PrefixType} Zepto => new {PrefixType}($""z"");
        public static {PrefixType} Yocto => new {PrefixType}($""y"");

        {string.Join($"{Environment.NewLine}\t\t", Properties
        .Select(p => p
        .Replace("public ", "public static ")
        .Replace("{_prefix}", "")))}
";
            }

            public override string GenerateAsStandaloneSourceCode()
            {
                return $@"
        public readonly struct {UnitPartTypeName}
        {{
            private readonly string _prefix;

            internal {UnitPartTypeName}(string prefix)
            {{
                _prefix = string.IsNullOrEmpty(prefix) ? string.Empty : ""{{prefix}}."";
            }}

            public Prefix{UnitPartTypeName} Yotta => new Prefix{UnitPartTypeName}($""{{_prefix}}Y"");
            public Prefix{UnitPartTypeName} Zetta => new Prefix{UnitPartTypeName}($""{{_prefix}}Z"");
            public Prefix{UnitPartTypeName} Exa => new Prefix{UnitPartTypeName}($""{{_prefix}}E"");
            public Prefix{UnitPartTypeName} Peta => new Prefix{UnitPartTypeName}($""{{_prefix}}P"");
            public Prefix{UnitPartTypeName} Tera => new Prefix{UnitPartTypeName}($""{{_prefix}}T"");
            public Prefix{UnitPartTypeName} Giga => new Prefix{UnitPartTypeName}($""{{_prefix}}G"");
            public Prefix{UnitPartTypeName} Mega => new Prefix{UnitPartTypeName}($""{{_prefix}}M"");
            public Prefix{UnitPartTypeName} Kilo => new Prefix{UnitPartTypeName}($""{{_prefix}}k"");
            public Prefix{UnitPartTypeName} Hecto => new Prefix{UnitPartTypeName}($""{{_prefix}}h"");
            public Prefix{UnitPartTypeName} Deca => new Prefix{UnitPartTypeName}($""{{_prefix}}da"");
            public Prefix{UnitPartTypeName} Deci => new Prefix{UnitPartTypeName}($""{{_prefix}}d"");
            public Prefix{UnitPartTypeName} Centi => new Prefix{UnitPartTypeName}($""{{_prefix}}c"");
            public Prefix{UnitPartTypeName} Milli => new Prefix{UnitPartTypeName}($""{{_prefix}}m"");
            public Prefix{UnitPartTypeName} Micro => new Prefix{UnitPartTypeName}($""{{_prefix}}µ"");
            public Prefix{UnitPartTypeName} Nano => new Prefix{UnitPartTypeName}($""{{_prefix}}n"");
            public Prefix{UnitPartTypeName} Pico => new Prefix{UnitPartTypeName}($""{{_prefix}}p"");
            public Prefix{UnitPartTypeName} Femto => new Prefix{UnitPartTypeName}($""{{_prefix}}f"");
            public Prefix{UnitPartTypeName} Atto => new Prefix{UnitPartTypeName}($""{{_prefix}}a"");
            public Prefix{UnitPartTypeName} Zepto => new Prefix{UnitPartTypeName}($""{{_prefix}}z"");
            public Prefix{UnitPartTypeName} Yocto => new Prefix{UnitPartTypeName}($""{{_prefix}}y"");

            {string.Join($"{Environment.NewLine}\t\t\t", Properties)}
        }}
";
            }
        }

        [Serializable]
        private class PrefixUnitPartItem : UnitPartsItemBase
        {
            public PrefixUnitPartItem(string typeName, string[] properties) : base($"Prefix{typeName}")
            {
                Properties = properties;
            }

            public override string GenerateAsContainedCode()
            {
                return "\t\t" + string.Join($"{Environment.NewLine}\t\t", Properties
                            .Select(p => p
                            .Replace("public ", "public static ")
                            .Replace("{_prefix}", "")));
            }

            public override string GenerateAsStandaloneSourceCode()
            {
                return $@"
        public readonly struct {UnitPartTypeName}
        {{
            private readonly string _prefix;

            internal {UnitPartTypeName}(string prefix)
            {{
                _prefix = prefix
            }}

            {string.Join($"{Environment.NewLine}\t\t\t", Properties)}
        }}
";
            }
        }

        [Serializable]
        private class PerUnitPartsItem : UnitPartsItemBase
        {
            private readonly string _nextType;

            public PerUnitPartsItem(string unitPartType, string nextType = null) : base($"Per{unitPartType}")
            {
                _nextType = nextType ?? $"{unitPartType}UnitPart";
                Properties = new[] { $"public {_nextType} Per => new {_nextType}(string.Empty)" };
            }

            public override string GenerateAsContainedCode()
            {
                return string.Join(Environment.NewLine, Properties);
            }

            public override string GenerateAsStandaloneSourceCode()
            {
                return $@"
        public readonly struct {UnitPartTypeName}
        {{
            private readonly string _prefix;

            internal {UnitPartTypeName}(string prefix)
            {{
                _prefix = prefix;
            }}

            public {_nextType} Per => new {_nextType}(_prefix);
        }}
";
            }
        }
    }
}