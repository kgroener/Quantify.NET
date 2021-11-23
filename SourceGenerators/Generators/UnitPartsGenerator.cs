using Microsoft.CodeAnalysis;
using Quantify.NET.SourceGenerators.Extensions;
using Quantify.NET.SourceGenerators.Generators.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis.CSharp.Syntax;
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

        public static (UnitPartsItemBase[] Start, UnitPartsItemBase[] Parts) GetUnitPartsFromCompositions(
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

            UnitPart tree = GenerateUnitPartTreeFromCompositions(compositions, constructionData, constructedUnits);

            UnitPart mergedTree = MergeUnitPartTree(tree);


            List<IEnumerable<UnitPartsItemBase>> unitCompositions = compositions
                .Select(composition => GenerateUnitPartsFromCompositionAttribute(composition, constructionData, constructedUnits))
                .ToList();

            unitCompositions.Add(CreateUnitCompositionFromUnitDefinition(constructionData, constructedUnits[constructionData.GetFullName(false)]));

            if (unitCompositions.Count == 1)
            {
                return (Start: unitCompositions.Select(u => u.First()).ToArray(), Parts: unitCompositions.Single().Skip(1).ToArray());
            }

            var startingCompositions = unitCompositions.Select(u => u.First()).ToArray();
            var parts = unitCompositions.SelectMany(u => u.Skip(1))
                .DistinctBy(u => u.UnitPartTypeName)
                .ToDictionary(kv => kv.UnitPartTypeName, kv => kv);

            var mergedCompositions = MergeDuplicateCompositions(startingCompositions, parts);

            var finalMergedPart = CreatedRootMergedUnitParts(mergedCompositions, parts, startingCompositions);

            var propertyTypes = parts.Values.Concat(new[] { finalMergedPart }).SelectMany(v => v.Properties).Select(p => p.PropertyType).Distinct();
            var requiredParts = parts.Values
                    .Where(v => propertyTypes.Contains(v.UnitPartTypeName))
                    .ToArray();

            return (
                Start: new[] { finalMergedPart },
                Parts: requiredParts);
        }



        private static MergedUnitPartsItem CreatedRootMergedUnitParts(IDictionary<UnitPartsItemBase, UnitPartsItemBase> mergedCompositions, Dictionary<string, UnitPartsItemBase> parts, UnitPartsItemBase[] startingCompositions)
        {
            string mergedName = $"Merged{string.Join("And", mergedCompositions.Values.Select(t => t.UnitPartTypeName.Replace("UnitPart", "")))}";

            foreach (var property in parts.SelectMany(t => t.Value.Properties).Where(p => mergedCompositions.Any(kv => kv.Key.UnitPartTypeName == p.PropertyType)))
            {
                property.PropertyType = mergedCompositions.FirstOrDefault(p => p.Key.UnitPartTypeName == property.PropertyType).Value.UnitPartTypeName;
            }

            var finalMergedPart = new MergedUnitPartsItem(mergedName, startingCompositions.SelectMany(v => v.Properties).DistinctBy(v => v.Name)
                .Select(n => new UnitPartProperty(
                    n.Name,
                    mergedCompositions.FirstOrDefault(kv => kv.Key.UnitPartTypeName == n.PropertyType).Value?.UnitPartTypeName ?? n.PropertyType,
                    n.Value,
                    n.AddDot))
                .ToArray());
            return finalMergedPart;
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

        private static IDictionary<UnitPartsItemBase, UnitPartsItemBase> MergeDuplicateCompositions(UnitPartsItemBase[] composition, Dictionary<string, UnitPartsItemBase> parts)
        {
            var mappings = composition.ToDictionary(kv => kv, kv => kv);

            var overlappingTypeGroups = GetOverlappingTypeGroups(mappings.Values);

            foreach (var typesToMerge in overlappingTypeGroups.OrderByDescending(t => t.Count))
            {
                if (typesToMerge.Count == 1)
                {
                    continue;
                }

                // Get types that are overlapping with their property names
                var overlappingPropertyTypes = GetOverlappingPropertyTypes(typesToMerge);

                foreach (var overlappingTypes in overlappingPropertyTypes)
                {
                    // If there is only one type 'overlapping', no need to merge
                    if (overlappingTypes.Count == 1)
                    {
                        continue;
                    }

                    var partTypes = overlappingTypes.Where(parts.ContainsKey).Select(t => parts[t]).ToArray();

                    // Merge overlapping types
                    var mergedTypesMapping = MergeDuplicateCompositions(partTypes, parts);

                    foreach (var map in mergedTypesMapping)
                    {
                        mappings[map.Key] = map.Value;
                    }

                    // Update mappings and parts
                    foreach (var d in mergedTypesMapping.Values
                        .Distinct()
                        .GroupBy(v => v.GetType())
                        .Where(v => v.Key != typeof(MergedUnitPartsItem) && v.Count() > 1)
                        .ToArray())
                    {
                        var sameTypeParts = d.ToArray();
                        var mergedTypes = new MergedUnitPartsItem(d.ToArray());
                        parts.Add(mergedTypes.UnitPartTypeName, mergedTypes);

                        foreach (var part in sameTypeParts)
                        {
                            mappings[part] = mergedTypes;
                            parts.Remove(part.UnitPartTypeName);
                        }
                    }
                }

                var distinctPropertiesNames = typesToMerge.SelectMany(m => m.Properties).DistinctBy(p => p.Name).ToArray();

                string mergedName = $"Merged{string.Join("And", typesToMerge.Select(t => t.UnitPartTypeName.Replace("UnitPart", "")))}";
                var finalMergedPart = new MergedUnitPartsItem(mergedName, distinctPropertiesNames
                    .Select(n => new UnitPartProperty(
                        n.Name,
                        mappings.FirstOrDefault(kv => kv.Key.UnitPartTypeName == n.PropertyType).Value?.UnitPartTypeName ?? n.PropertyType,
                        n.Value,
                        n.AddDot))
                    .ToArray());

                foreach (var type in typesToMerge)
                {
                    mappings[type] = finalMergedPart;
                    parts.Remove(type.UnitPartTypeName);
                }

                parts.Add(finalMergedPart.UnitPartTypeName, finalMergedPart);
            }

            return mappings;
        }

        private static IEnumerable<HashSet<string>> GetOverlappingPropertyTypes(HashSet<UnitPartsItemBase> typesToMerge)
        {
            var propertyNamesWithCorrespondingTypes = typesToMerge.SelectMany(t => t.Properties).GroupBy(p => p.Name, e => e.PropertyType);

            var processedTypes = new Dictionary<string, Guid>();
            var overlappingTypes = new Dictionary<Guid, HashSet<string>>();

            foreach (var propertyNameTypes in propertyNamesWithCorrespondingTypes)
            {
                if (propertyNameTypes.All(t => processedTypes.ContainsKey(t)))
                {
                    continue;
                }

                var existingIndexes = propertyNameTypes.Where(t => processedTypes.ContainsKey(t)).Select(t => processedTypes[t]).Distinct().ToArray();

                var types = new HashSet<string>(existingIndexes.SelectMany(g => overlappingTypes[g]).Concat(propertyNameTypes));

                var newGuid = Guid.NewGuid();
                overlappingTypes[newGuid] = types;

                foreach (var type in types)
                {
                    processedTypes[type] = newGuid;
                }

                foreach (var existingIndex in existingIndexes)
                {
                    overlappingTypes.Remove(existingIndex);
                }
            }

            return overlappingTypes.Values;
        }

        private static IEnumerable<HashSet<UnitPartsItemBase>> GetOverlappingTypeGroups(IEnumerable<UnitPartsItemBase> composition)
        {
            var typesPerProperty = composition
                            .SelectMany(c => c.Properties.Select(p => new { Property = p, Instance = c }))
                            .GroupBy(g => g.Property.Name);
            List<HashSet<UnitPartsItemBase>> groupedTypes = new List<HashSet<UnitPartsItemBase>>();
            foreach (var typesWithIdenticalPropertyNames in typesPerProperty)
            {
                bool merged = false;
                foreach (var typesToMerge in groupedTypes)
                {
                    if (!typesWithIdenticalPropertyNames.Any(t => typesToMerge.Contains(t.Instance)))
                    {
                        continue;
                    }

                    foreach (var type in typesWithIdenticalPropertyNames.Select(t => t.Instance))
                    {
                        typesToMerge.Add(type);
                    }

                    merged = true;
                    break;
                }

                if (!merged)
                {
                    groupedTypes.Add(new HashSet<UnitPartsItemBase>(typesWithIdenticalPropertyNames.Select(t => t.Instance)));
                }
            }

            return groupedTypes;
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

        private static string DetermineNextType((string Type, int Power)[] definition, QuantityConstructionData constructionData, int numberOfCompositionParts, int i, int power)
        {
            string nextType;
            if (i + 1 >= numberOfCompositionParts)
            {
                nextType = $"{constructionData.QuantityUnitName}{constructionData.GenericTypeDefinition}";
            }
            else
            {
                var nextPower = definition[i + 1].Power;
                nextType = definition[i + 1].Type
                    .Split('.').Last().Replace("<", "").Replace(">", "").Replace(",", "_");

                switch (nextPower)
                {
                    case 0:
                    case 1:
                    case -1:
                        break;

                    case 2:
                    case -2:
                        nextType = $"{nextType}Squared";
                        break;

                    case 3:
                    case -3:
                        nextType = $"{nextType}Cubed";
                        break;

                    default:
                        nextType = $"{nextType}ToThe{Math.Abs(nextPower)}thPower";
                        break;
                }

                nextType = $"{nextType}UnitPart";

                if (power > 0 && nextPower < 0)
                {
                    nextType = $"Per{nextType}";
                }
            }

            return nextType;
        }








        /*
         
        Example tree: Force

        [root] --> [Force]
        [root] --> [PrefixedForce]
        [root] --> [Mass]
        [root] --> [PrefixedMass]
        [PrefixedForce] --> [Force]
        [PrefixedMass] --> [Mass]
        [Mass] --> [Length]
        [Mass] --> [PrefixedLength]
        [PrefixedLength] --> [Length]
        [Length] --> [PerTime]
        [PerTime] --> [Time]
        [PerTime] --> [PrefixedTime]
        [PrefixedTime] --> [Time]
        [Time] --> [Force]
   
         */

        public class UnitPart
        {
            private readonly string _name;
            private readonly UnitPartProperty[] _properties;
            private readonly Dictionary<(string, int), UnitPart> _children;

            public UnitPart(string name, params UnitPartProperty[] properties)
            {
                _name = name;
                _properties = properties;
                _children = new Dictionary<(string, int), UnitPart>();
            }
            public IReadOnlyDictionary<(string, int), UnitPart> Children => _children;

            public UnitPart GetOrAddChild((string, int) id, UnitPart part)
            {
                if (_children.ContainsKey(id))
                {
                    return _children[id];
                }

                _children[id] = part;
                return part;
            }
        }

        private static UnitPart GenerateUnitPartTreeFromCompositions(
            IEnumerable<CompositionData> compositions,
            QuantityConstructionData constructionData,
            IReadOnlyDictionary<string, UnitProperty[]> constructedUnits)
        {
            var root = new UnitPart("root");

            foreach (var composition in compositions.Select((c, i) => new { c.Definition, Index = i }))
            {
                GenerateUnitPartTree(composition.Definition, composition.Index, 0, root, constructionData, constructedUnits);
            }

            return root;
        }

        private static void GenerateUnitPartTree(
            (string Type, int Power)[] composition,
            int compositionIndex,
            int partIndex,
            UnitPart parent,
            QuantityConstructionData constructionData,
            IReadOnlyDictionary<string, UnitProperty[]> constructedUnits)
        {
            if (partIndex == composition.Length)
            {
                return;
            }

            // Determine part information
            var part = composition[partIndex];
            var partName = $"UnitPart_{compositionIndex}_{partIndex}";
            var type = part.Type;
            var nextType = DetermineNextType(composition, constructionData, composition.Length, partIndex + 1, part.Power);
            (UnitPartProperty Property, bool PrefixAllowed)[] allConstructedProperties = ConstructProperties(constructedUnits[type], nextType, part.Power);

            // Check if a "Per" keyword is needed
            if ((partIndex == 0 || composition[partIndex - 1].Power > 0) && part.Power < 0)
            {
                var perUnitPart = new UnitPart($"Per{partName}", new UnitPartProperty("Per", partName, string.Empty, false));
                parent = parent.GetOrAddChild(($"Per{part.Type}", part.Power), perUnitPart);
            }

            // Add this unit part to the tree
            var unitPart = parent.GetOrAddChild(part, new UnitPart(partName, allConstructedProperties.Select(p => p.Property).ToArray()));

            // Generate the next level of the tree
            GenerateUnitPartTree(composition, compositionIndex, partIndex + 1, unitPart, constructionData, constructedUnits);

            // Check if there are any properties that have prefixes
            var prefixProperties = allConstructedProperties.Where(p => p.PrefixAllowed).Select(p => p.Property).ToArray();

            if (!prefixProperties.Any())
            {
                return;
            }

            // When prefixes are needed, add a specific prefix unit part
            var prefixedPartName = $"Prefixed{partName}";
            var prefixPart = parent.GetOrAddChild(($"Prefix{partName}", part.Power), new UnitPart($"Prefix{partName}", GetPrefixProperties(prefixedPartName).ToArray()));

            var prefixedPart = prefixPart.GetOrAddChild(part, new UnitPart($"Prefixed{partName}", prefixProperties));

            // Generate unit part tree for prefixed part
            GenerateUnitPartTree(composition, compositionIndex, partIndex + 1, prefixedPart, constructionData, constructedUnits);
        }

        private static UnitPart MergeUnitPartTree(UnitPart parent)
        {
            foreach (var child in parent.Children)
            {
                MergeUnitPartTree(child.Value);
            }

            if (parent.Children.Count < 1)
            {
                return parent;
            }

            var childrenToMerge = parent.Children.ToList();

            while (childrenToMerge.Any())
            {
                var currentChildToMergeWith = childrenToMerge.First();
                childrenToMerge.Remove(currentChildToMergeWith);
                var currentChild = currentChildToMergeWith.Value;

                foreach (var child in childrenToMerge.Where(child => CanMergeUnitParts(currentChild, child.Value)).ToArray())
                {
                    currentChild = MergeUnitParts(currentChild, child.Value);
                    childrenToMerge.Remove(child);
                }

                //TODO: update children in parent
            }

            return parent;
        }

        private static UnitPart MergeUnitParts(UnitPart currentChildToMergeWith, UnitPart child)
        {
            throw new NotImplementedException();
        }

        private static bool CanMergeUnitParts(UnitPart currentChildToMergeWith, UnitPart child)
        {
            throw new NotImplementedException();
        }


        private static IEnumerable<UnitPartProperty> GetPrefixProperties(string prefixType)
        {
            yield return new UnitPartProperty("Yotta", prefixType, "Y", false);
            yield return new UnitPartProperty("Zetta", prefixType, "Z", false);
            yield return new UnitPartProperty("Exa", prefixType, "E", false);
            yield return new UnitPartProperty("Peta", prefixType, "P", false);
            yield return new UnitPartProperty("Tera", prefixType, "T", false);
            yield return new UnitPartProperty("Giga", prefixType, "G", false);
            yield return new UnitPartProperty("Mega", prefixType, "M", false);
            yield return new UnitPartProperty("Kilo", prefixType, "k", false);
            yield return new UnitPartProperty("Hecto", prefixType, "h", false);
            yield return new UnitPartProperty("Deca", prefixType, "da", false);
            yield return new UnitPartProperty("Deci", prefixType, "d", false);
            yield return new UnitPartProperty("Centi", prefixType, "c", false);
            yield return new UnitPartProperty("Milli", prefixType, "m", false);
            yield return new UnitPartProperty("Micro", prefixType, "µ", false);
            yield return new UnitPartProperty("Nano", prefixType, "n", false);
            yield return new UnitPartProperty("Pico", prefixType, "p", false);
            yield return new UnitPartProperty("Femto", prefixType, "f", false);
            yield return new UnitPartProperty("Atto", prefixType, "a", false);
            yield return new UnitPartProperty("Zepto", prefixType, "z", false);
            yield return new UnitPartProperty("Yocto", prefixType, "y", false);
        }
























        private static IEnumerable<UnitPartsItemBase> GenerateUnitPartsFromCompositionAttribute(
            CompositionData compositionData,
            QuantityConstructionData constructionData,
            Dictionary<string, UnitProperty[]> constructedUnits)
        {
            var numberOfCompositionParts = compositionData.Definition.Length;
            var previousPower = 1;

            foreach (var composition in compositionData.Definition.Select((c, i) => new { Composition = c, Index = i }))
            {
                var typeArgument = composition.Composition.Type;
                var power = composition.Composition.Power;

                var nextType = DetermineNextType(compositionData.Definition, constructionData, numberOfCompositionParts, composition.Index, power);
                var compositionPartName = typeArgument.Split('.').Last().Replace("<", "").Replace(">", "").Replace(",", "_");

                switch (power)
                {
                    case 0:
                    case 1:
                    case -1:
                        break;

                    case 2:
                    case -2:
                        compositionPartName = $"{compositionPartName}Squared";
                        break;

                    case 3:
                    case -3:
                        compositionPartName = $"{compositionPartName}Cubed";
                        break;

                    default:
                        compositionPartName = $"{compositionPartName}ToThe{Math.Abs(power)}thPower";
                        break;
                }

                if (previousPower > 0 && power < 0)
                {
                    var part = new PerUnitPartItem(compositionPartName);
                    yield return part;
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

                var properties = constructedUnits[type];

                (UnitPartProperty Property, bool PrefixAllowed)[] allConstructedProperties = ConstructProperties(properties, nextType, power);

                var unitPart = new UnitPartItem(compositionPartName, allConstructedProperties.Select(p => p.Property).ToArray());
                var prefixPart = new PrefixUnitPartItem(compositionPartName, allConstructedProperties.Where(p => p.PrefixAllowed).Select(p => p.Property).ToArray());

                previousPower = power;

                yield return unitPart;
                yield return prefixPart;
            }
        }

        private static (UnitPartProperty PropertyCode, bool PrefixAllowed)[] ConstructProperties(UnitProperty[] properties, string nextType, int power = 1)
        {
            List<(UnitPartProperty PropertyCode, bool PrefixAllowed)> allConstructedProperties = new List<(UnitPartProperty PropertyCode, bool PrefixAllowed)>();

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