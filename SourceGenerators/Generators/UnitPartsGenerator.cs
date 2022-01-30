using Microsoft.CodeAnalysis;
using Quantify.NET.SourceGenerators.Extensions;
using Quantify.NET.SourceGenerators.Generators.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using Quantify.NET.SourceGenerators.Generators.UnitParts;
using Quantify.NET.SourceGenerators.Helpers;

namespace Quantify.NET.SourceGenerators.Generators
{
    internal static class UnitPartsGenerator
    {
        private const string UNIT_COMPOSITION_ATTRIBUTE = "Quantify.NET.Attributes.UnitDefinitionFromCompositionAttribute";
        private static readonly Dictionary<string, IEnumerable<CompositionData>> QuantityCompositions = new Dictionary<string, IEnumerable<CompositionData>>();

        public static void RegisterCompositionsFromExternalTypes(INamedTypeSymbol[] types)
        {
            foreach (var type in types)
            {
                var metadataSymbol = ExternalQuantityTypeHelper.GetMetadataSymbolFromQuantitySymbol(type);

                var compositions = metadataSymbol.GetAttributes()
                    .Where(a => a.AttributeClass.ToDisplayString() == UNIT_COMPOSITION_ATTRIBUTE)
                    .SelectMany(a => GetCompositions(a, type.ContainingNamespace.ToString()))
                    .DistinctBy(d => d.ToString())
                    .ToArray();

                QuantityCompositions.Add(type.ToString(), compositions);
            }
        }

        public static UnitPart GetUnitPartsFromCompositions(
            QuantityConstructionData constructionData,
            Dictionary<string, UnitProperty[]> constructedUnits)
        {
            var key = constructionData.GetFullName(false);
            CompositionData[] compositions;
            if (QuantityCompositions.ContainsKey(key))
            {
                compositions = QuantityCompositions[key].ToArray();
            }
            else
            {
                compositions = constructionData.MetadataSymbol.GetAttributes()
                    .Where(a => a.AttributeClass.ToDisplayString() == UNIT_COMPOSITION_ATTRIBUTE)
                    .SelectMany(a => GetCompositions(a, constructionData.QuantityNamespace))
                    .DistinctBy(d => d.ToString())
                    .ToArray();

                QuantityCompositions.Add(constructionData.GetFullName(false), compositions);
            }

            return GenerateUnitPartTreeFromCompositions(compositions, constructionData, constructedUnits);
        }

        private static IEnumerable<CompositionData> GetCompositions(CompositionData mainComposition)
        {
            HashSet<string> generatedCompositions = new HashSet<string> { mainComposition.ToString() };

            List<CompositionData> compositionDatasToExtract = new List<CompositionData>(new[] { mainComposition });

            yield return mainComposition;

            while (compositionDatasToExtract.Any())
            {
                var currentComposition = compositionDatasToExtract.First();
                compositionDatasToExtract.RemoveAt(0);

                foreach (var compositionSubType in currentComposition.Definition.Select((v, i) => new { Composition = v, Index = i }))
                {
                    if (!QuantityCompositions.ContainsKey(compositionSubType.Composition.Type))
                    {
                        continue;
                    }

                    foreach (var qc in QuantityCompositions[compositionSubType.Composition.Type])
                    {
                        var compositionCopy = currentComposition.Definition.ToList();
                        compositionCopy.RemoveAt(compositionSubType.Index);
                        compositionCopy.InsertRange(compositionSubType.Index, qc.Definition.Select(x => (x.Type, x.Power * compositionSubType.Composition.Power)));

                        var subComposition = new CompositionData(compositionCopy.ToArray());
                        if (generatedCompositions.Contains(subComposition.ToString()))
                        {
                            continue;
                        }

                        generatedCompositions.Add(subComposition.ToString());
                        compositionDatasToExtract.Add(subComposition);

                        yield return subComposition;
                    }
                }
            }
        }

        private static IEnumerable<CompositionData> GetCompositions(AttributeData attribute, string quantityNamespace)
        {
            var mainComposition = new CompositionData(attribute, quantityNamespace);

            return GetCompositions(mainComposition);
        }

        private static UnitPart GenerateUnitPartTreeFromCompositions(
            IEnumerable<CompositionData> compositions,
            QuantityConstructionData constructionData,
            IReadOnlyDictionary<string, UnitProperty[]> constructedUnits)
        {
            var root = new UnitPart($"Root{constructionData.QuantityUnitName}Part");

            var unitType = new UnitPart($"{constructionData.QuantityUnitName}{constructionData.GenericTypeDefinition}", true);

            var constructedProperties = ConstructProperties(constructedUnits[constructionData.GetFullName(false)], unitType, 1);
            if (constructedProperties.Any())
            {
                root.Properties.AddRange(constructedProperties.Select(p => p.Property));

                var prefixProperties = constructedProperties.Where(p => p.PrefixAllowed).Select(p => p.Property).ToArray();
                if (prefixProperties.Any())
                {
                    var prefixedPart = new UnitPart($"Prefixed{constructionData.QuantityUnitName}Part", prefixProperties);

                    root.Properties.AddRange(GetPrefixProperties(prefixedPart).ToArray());
                }
            }

            foreach (var composition in compositions.Select((c, i) => new { c.Definition, Index = i }))
            {
                var compositionRoot = GenerateUnitPartTree(composition.Definition, composition.Index, 0, constructionData, constructedUnits);
                root.Properties.AddRange(compositionRoot.Properties);
            }

            MergeUnitPartTree(root);

            return root;
        }

        private static void MergeUnitPartTree(UnitPart root)
        {
            var duplicatePropertyNames = root.Properties
                .GroupBy(p => p.Name)
                .ToDictionary(g => g.Key, g => g.ToArray());

            var propertiesToMerge = duplicatePropertyNames.Where(g => g.Value.Length > 1).SelectMany(g => g.Value).ToArray();

            if (propertiesToMerge.Any())
            {
                root.Properties.RemoveAll(p => propertiesToMerge.Contains(p));

                var propertiesToMergeGroupedByType = propertiesToMerge
                    .GroupBy(p => p.PropertyType)
                    .ToDictionary(g => g.Key, g => g.ToArray());

                var propertyMergeGroups = propertiesToMerge
                    .GroupBy(p => string.Join(";",
                            duplicatePropertyNames[p.Name]
                            .SelectMany(t => propertiesToMergeGroupedByType[t.PropertyType])
                            .Select(p => p.Name)
                            .Distinct()
                            .OrderBy(p => p)));

                int subPart = 0;
                foreach (var propertyGroup in propertyMergeGroups)
                {
                    var distinctPropertyTypes = propertyGroup.Select(p => p.PropertyType).Distinct();
                    var distinctPropertyNames = propertyGroup.Select(p => p.Name).Distinct();
                    var propertyNameValues = propertyGroup.GroupBy(p => p.Name).ToDictionary(g => g.Key, g => g.Select(p => p.Value).Distinct().Single());
                    var propertyNameAddDot = propertyGroup.GroupBy(p => p.Name).ToDictionary(g => g.Key, g => g.Select(p => p.AddDot).Distinct().Single());
                    var propertyNameIsPrefix = propertyGroup.GroupBy(p => p.Name).ToDictionary(g => g.Key, g => g.Select(p => p.IsPrefix).Distinct().Single());

                    var mergedType = new UnitPart($"{root.Name}_{subPart++}", distinctPropertyTypes.SelectMany(p => p.Properties).ToArray());

                    root.Properties.AddRange(distinctPropertyNames.Select(n => new UnitPartProperty(n, mergedType, propertyNameValues[n], propertyNameAddDot[n], propertyNameIsPrefix[n])));
                }
            }

            foreach (var propertyType in root.Properties.Select(p => p.PropertyType).Distinct())
            {
                MergeUnitPartTree(propertyType);
            }
        }

        private static UnitPart GenerateUnitPartTree(
            (string Type, int Power)[] composition,
            int compositionNumber,
            int partIndex,
            QuantityConstructionData constructionData,
            IReadOnlyDictionary<string, UnitProperty[]> constructedUnits)
        {
            var compositionLength = composition.Length;

            if (partIndex >= compositionLength)
            {
                return new UnitPart($"{constructionData.QuantityUnitName}{constructionData.GenericTypeDefinition}", true);
            }

            var nextType = GenerateUnitPartTree(composition, compositionNumber, partIndex + 1, constructionData, constructedUnits);

            var part = composition[partIndex];
            var partName = $"{constructionData.QuantityUnitName}Part_{compositionNumber}_{partIndex}";
            var type = part.Type;

            var constructedProperties = ConstructProperties(constructedUnits[type], nextType, part.Power);
            var allProperties = constructedProperties.Select(c => c.Property).ToArray();
            var prefixableProperties = constructedProperties.Where(c => c.PrefixAllowed).Select(c => c.Property).ToArray();

            var unitPart = new UnitPart(partName, allProperties.ToArray());

            if (prefixableProperties.Any())
            {
                var prefixUnitPart = new UnitPart($"Prefixed{partName}", prefixableProperties);
                unitPart.Properties.AddRange(GetPrefixProperties(prefixUnitPart));
            }

            var isPerKeywordRequired = (partIndex == 0 || composition[partIndex - 1].Power > 0) && part.Power < 0;
            if (isPerKeywordRequired)
            {
                return new UnitPart($"Per{partName}", new UnitPartProperty("Per", unitPart, string.Empty, false));
            }

            return unitPart;
        }

        private static IEnumerable<UnitPartProperty> GetPrefixProperties(UnitPart prefixType)
        {
            yield return new UnitPartProperty("Yotta", prefixType, "Y", false, true);
            yield return new UnitPartProperty("Zetta", prefixType, "Z", false, true);
            yield return new UnitPartProperty("Exa", prefixType, "E", false, true);
            yield return new UnitPartProperty("Peta", prefixType, "P", false, true);
            yield return new UnitPartProperty("Tera", prefixType, "T", false, true);
            yield return new UnitPartProperty("Giga", prefixType, "G", false, true);
            yield return new UnitPartProperty("Mega", prefixType, "M", false, true);
            yield return new UnitPartProperty("Kilo", prefixType, "k", false, true);
            yield return new UnitPartProperty("Hecto", prefixType, "h", false, true);
            yield return new UnitPartProperty("Deca", prefixType, "da", false, true);
            yield return new UnitPartProperty("Deci", prefixType, "d", false, true);
            yield return new UnitPartProperty("Centi", prefixType, "c", false, true);
            yield return new UnitPartProperty("Milli", prefixType, "m", false, true);
            yield return new UnitPartProperty("Micro", prefixType, "µ", false, true);
            yield return new UnitPartProperty("Nano", prefixType, "n", false, true);
            yield return new UnitPartProperty("Pico", prefixType, "p", false, true);
            yield return new UnitPartProperty("Femto", prefixType, "f", false, true);
            yield return new UnitPartProperty("Atto", prefixType, "a", false, true);
            yield return new UnitPartProperty("Zepto", prefixType, "z", false, true);
            yield return new UnitPartProperty("Yocto", prefixType, "y", false, true);
        }

        private static (UnitPartProperty Property, bool PrefixAllowed)[] ConstructProperties(UnitProperty[] properties, UnitPart nextType, int power = 1)
        {
            List<(UnitPartProperty Property, bool PrefixAllowed)> allConstructedProperties = new List<(UnitPartProperty PropertyCode, bool PrefixAllowed)>();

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

                var propertyDefinition = new UnitPartProperty(propertyName, nextType, propertyValue);

                allConstructedProperties.Add((propertyDefinition, property.PrefixAllowed));
            }

            return allConstructedProperties.ToArray();
        }

        private class CompositionData
        {
            public CompositionData(AttributeData attributeData, string quanityNamespace)
            {
                var numberOfCompositionParts = attributeData.ConstructorArguments.Count() / 2;

                Definition = Enumerable.Range(0, numberOfCompositionParts)
                    .Select(i => (
                        Type: GetQuantityType(attributeData, i, quanityNamespace),
                        Power: (int)(attributeData.ConstructorArguments[(i * 2) + 1].Value ?? 1)))
                    .ToArray();
            }

            public CompositionData((string Type, int Power)[] definition)
            {
                Definition = definition;
            }

            public (string Type, int Power)[] Definition { get; }

            public override string ToString()
            {
                return string.Join(".", Definition.Select(d => $"{d.Type}^{d.Power}"));
            }

            private static string GetQuantityType(AttributeData attributeData, int i, string quantityNamespace)
            {
                var type = attributeData.ConstructorArguments[i * 2].Value.ToString();
                if (!type.Contains("."))
                {
                    return $"{quantityNamespace}.{type}";
                }

                return type;
            }
        }
    }
}