using Microsoft.CodeAnalysis;
using Quantify.NET.SourceGenerators.Extensions;
using Quantify.NET.SourceGenerators.Generators.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis.CSharp.Syntax;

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

            var key = constructionData.GetFullName(false);
            CompositionData[] compositions;
            if (QuantityCompositions.ContainsKey(key))
            {
                compositions = QuantityCompositions[key];
            }
            else
            {
                compositions = constructionData.MetadataSymbol.GetAttributes()
                    .Where(a => a.AttributeClass.ToDisplayString() == UNIT_COMPOSITION_ATTRIBUTE)
                    .SelectMany(a => GetCompositions(a, constructionData))
                    .DistinctBy(d => d.ToString())
                    .ToArray();

                QuantityCompositions.Add(constructionData.GetFullName(false), compositions);
            }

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

            string mergedName = $"Merged{string.Join("And", mergedCompositions.Values.Select(t => t.UnitPartTypeName.Replace("UnitPart", "")))}";
            //var finalMergedPart = new MergedUnitPartsItem(mergedName, startingCompositions.SelectMany(v => v.Properties).DistinctBy(v => v.Name)
            //    .Select(n => new UnitPartProperty(
            //        n.Name,
            //        mergedCompositions.ContainsKey(n.PropertyType) ? mergedCompositions[n.PropertyType].UnitPartTypeName : n.PropertyType,
            //        n.Value))
            //    .ToArray());

            foreach (var property in parts.SelectMany(t => t.Value.Properties).Where(p => mergedCompositions.Any(kv => kv.Key.UnitPartTypeName == p.PropertyType)))
            {
                property.PropertyType = mergedCompositions.FirstOrDefault(p => p.Key.UnitPartTypeName == property.PropertyType).Value.UnitPartTypeName;
            }

            var finalMergedPart = new MergedUnitPartsItem(mergedName, startingCompositions.SelectMany(v => v.Properties).DistinctBy(v => v.Name)
                    .Select(n => new UnitPartProperty(
                        n.Name,
                        mergedCompositions.FirstOrDefault(kv => kv.Key.UnitPartTypeName == n.PropertyType).Value?.UnitPartTypeName ?? n.PropertyType,
                        n.Value))
                    .ToArray());

            var propertyTypes = parts.Values.Concat(new[] { finalMergedPart }).SelectMany(v => v.Properties).Select(p => p.PropertyType).Distinct();
            var requiredParts = parts.Values
                    //.Where(p => p.Properties.Any())
                    //.Except(mergedCompositions.Values)
                    .Where(v => propertyTypes.Contains(v.UnitPartTypeName))
                    .ToArray();

            return (
                Start: new[] { finalMergedPart },
                Parts: requiredParts);
        }

        private static IEnumerable<CompositionData> GetCompositions(AttributeData attribute, QuantityConstructionData constructionData)
        {
            HashSet<string> generatedCompositions = new HashSet<string>();

            var mainComposition = new CompositionData(attribute, constructionData);
            generatedCompositions.Add(mainComposition.ToString());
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

        private static IDictionary<UnitPartsItemBase, UnitPartsItemBase> MergeDuplicateCompositions(UnitPartsItemBase[] composition, Dictionary<string, UnitPartsItemBase> parts)
        {
            var mappings = composition.ToDictionary(kv => kv, kv => kv);

            var overlappingTypeGroups = GetOverlappingTypeGroups(mappings.Values);

            foreach (var typesToMerge in overlappingTypeGroups.OrderByDescending(t => t.Count))
            {
                if (typesToMerge.Count == 1)
                {
                    //mappings[typesToMerge.Single()] = typesToMerge.Single();
                    continue;
                }

                // Get types that are overlapping with their property names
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

                foreach (var overlapping in overlappingTypes.Values)
                {
                    var partTypes = overlapping.Where(parts.ContainsKey).Select(t => parts[t]).ToArray();

                    // If there is only one type 'overlapping', no need to merge
                    if (overlapping.Count == 1)
                    {
                        //if (partTypes.Length > 0)
                        //{
                        //    mappings[overlapping.Single()] = partTypes[0];
                        //}
                        continue;
                    }

                    // Merge overlapping types
                    var mergedTypesMapping = MergeDuplicateCompositions(partTypes, parts);

                    foreach(var map in mergedTypesMapping)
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


                //var distinctProperties = typesToMerge.SelectMany(t => t.Properties).GroupBy(p => new { p.Name, p.PropertyType });
                var distinctPropertiesNames = typesToMerge.SelectMany(m => m.Properties).DistinctBy(p => p.Name).ToArray();
                //var distinctPropertyTypes = distinctProperties.Select(g => g.Key.PropertyType).Distinct().ToArray();
                //var propertyPartTypes = distinctPropertyTypes.Where(parts.ContainsKey).Select(t => parts[t]).ToArray(); //.GroupBy(p => p.GetType());

                //if (propertyPartTypes.Length == 1)
                //{
                //    mappings[propertyPartTypes[0].UnitPartTypeName] = propertyPartTypes[0];
                //    continue;
                //}

                //var mergedTypesMapping = MergeDuplicateCompositions(propertyPartTypes, parts);

                //foreach(var mapping in mergedTypesMapping)
                //{
                //    mappings[mapping.Key] = mapping.Value;
                //}

                //foreach (var d in mergedTypesMapping.Values
                //    .Distinct()
                //    .GroupBy(v => v.GetType())
                //    .Where(v => v.Key != typeof(MergedUnitPartsItem) && v.Count() > 1)
                //    .ToArray())
                //{
                //    var sameTypeParts = d.ToArray();
                //    var mergedTypes = new MergedUnitPartsItem(d.ToArray());
                //    parts.Add(mergedTypes.UnitPartTypeName, mergedTypes);

                //    foreach (var part in sameTypeParts)
                //    {
                //        mergedTypesMapping[part.UnitPartTypeName] = mergedTypes;
                //        mappings[part.UnitPartTypeName] = mergedTypes;
                //        parts.Remove(part.UnitPartTypeName);
                //    }
                //}

                string mergedName = $"Merged{string.Join("And", typesToMerge.Select(t => t.UnitPartTypeName.Replace("UnitPart", "")))}";
                var finalMergedPart = new MergedUnitPartsItem(mergedName, distinctPropertiesNames
                    .Select(n => new UnitPartProperty(
                        n.Name,
                        mappings.FirstOrDefault(kv => kv.Key.UnitPartTypeName == n.PropertyType).Value?.UnitPartTypeName ?? n.PropertyType,
                        n.Value))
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

        private static List<HashSet<UnitPartsItemBase>> GetOverlappingTypeGroups(IEnumerable<UnitPartsItemBase> composition)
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
            UnitPartsItemBase parent = null;

            foreach (var composition in compositionData.Definition.Select((c, i) => new { Composition = c, Index = i }))
            {
                var typeArgument = composition.Composition.Type;
                var power = composition.Composition.Power;

                var nextType = DetermineNextType(compositionData, constructionData, numberOfCompositionParts, composition.Index, power);
                var compositionPartName = typeArgument.Split('.').Last().Replace("<", "").Replace(">", "").Replace(",", "_");

                if (/*previousPower > 0 &&*/ power < 0)
                {
                    var part = new PerUnitPartsItem(compositionPartName) { Parent = parent };
                    parent = part;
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

                var unitPart = new UnitPartItem(compositionPartName, allConstructedProperties.Select(p => p.Property).ToArray()) { Parent = parent };
                var prefixPart = new PrefixUnitPartItem(compositionPartName, allConstructedProperties.Where(p => p.PrefixAllowed).Select(p => p.Property).ToArray()) { Parent = unitPart };

                parent = prefixPart;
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

        internal class UnitPartProperty
        {
            public UnitPartProperty(string name, string type, string value)
            {
                Name = name;
                PropertyType = type;
                Value = value;
            }

            public string PropertyType { get; set; }
            public string Name { get; }
            public string Value { get; }

            public override string ToString()
            {
                return AsInstanceProperty();
            }

            public string AsStaticProperty()
            {
                return $"public static {PropertyType} {Name} => new {PropertyType}(\"{Value}\");";
            }

            public string AsInstanceProperty()
            {
                return $"public {PropertyType} {Name} => new {PropertyType}(\"{{_prefix}}{Value}\");";
            }
        }

        internal abstract class UnitPartsItemBase
        {
            public UnitPartsItemBase(string name)
            {
                UnitPartTypeName = $"{name}UnitPart";
            }

            public string UnitPartTypeName { get; }
            public UnitPartProperty[] Properties { get; protected set; }
            public UnitPartsItemBase Parent { get; set; }

            public abstract string GenerateAsStandaloneSourceCode();

            public abstract string GenerateAsContainedCode();

            public abstract string[] GetChildPartTypes();

            public override string ToString()
            {
                return UnitPartTypeName;
            }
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

            public CompositionData((string Type, int Power)[] definition)
            {
                Definition = definition;
            }

            public (string Type, int Power)[] Definition { get; }

            public override string ToString()
            {
                return string.Join(".", Definition.Select(d => $"{d.Type}^{d.Power}"));
            }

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

        private class MergedUnitPartsItem : UnitPartsItemBase
        {
            public MergedUnitPartsItem(params UnitPartsItemBase[] startingParts) : base(GetMergedName(startingParts))
            {
                Properties = startingParts.SelectMany(p => p.Properties).ToArray();
            }

            public MergedUnitPartsItem(string mergedName, params UnitPartProperty[] properties) : base(mergedName)
            {
                Properties = properties;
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

            {string.Join($"{Environment.NewLine}\t\t\t", Properties.Select(p => p.AsInstanceProperty()))}
        }}
";
            }

            public override string GenerateAsContainedCode()
            {
                return string.Join($"{Environment.NewLine}\t\t", Properties
                    .Select(p => p.AsStaticProperty()));
            }

            public override string[] GetChildPartTypes()
            {
                return Properties.Select(p => p.PropertyType).ToArray();
            }

            private static string GetMergedName(UnitPartsItemBase[] parts)
            {
                return $"Merged{string.Join("And", parts.Select(p => p.UnitPartTypeName.Replace("UnitPart", "")))}";
            }
        }

        private class UnitPartItem : UnitPartsItemBase
        {
            public UnitPartItem(string typeName, string prefixType, UnitPartProperty[] properties) : base(typeName)
            {
                Properties = properties.Concat(GetPrefixProperties(prefixType)).ToArray();
                PrefixType = prefixType;
            }

            public UnitPartItem(string typeName, UnitPartProperty[] properties) : this(typeName, $"Prefix{typeName}UnitPart", properties)
            { }

            public string PrefixType { get; }

            public override string[] GetChildPartTypes()
            {
                return Properties.Select(p => p.PropertyType).Concat(new[] { PrefixType }).ToArray();
            }

            public override string GenerateAsContainedCode()
            {
                return $@"{string.Join($"{Environment.NewLine}\t\t", Properties.Select(p => p.AsStaticProperty()))}";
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

            {string.Join($"{Environment.NewLine}\t\t\t", Properties.Select(p => p.AsInstanceProperty()))}
        }}
";
            }

            private static IEnumerable<UnitPartProperty> GetPrefixProperties(string prefixType)
            {
                yield return new UnitPartProperty("Yotta", prefixType, "Y");
                yield return new UnitPartProperty("Zetta", prefixType, "Z");
                yield return new UnitPartProperty("Exa", prefixType, "E");
                yield return new UnitPartProperty("Peta", prefixType, "P");
                yield return new UnitPartProperty("Tera", prefixType, "T");
                yield return new UnitPartProperty("Giga", prefixType, "G");
                yield return new UnitPartProperty("Mega", prefixType, "M");
                yield return new UnitPartProperty("Kilo", prefixType, "k");
                yield return new UnitPartProperty("Hecto", prefixType, "h");
                yield return new UnitPartProperty("Deca", prefixType, "da");
                yield return new UnitPartProperty("Deci", prefixType, "d");
                yield return new UnitPartProperty("Centi", prefixType, "c");
                yield return new UnitPartProperty("Milli", prefixType, "m");
                yield return new UnitPartProperty("Micro", prefixType, "µ");
                yield return new UnitPartProperty("Nano", prefixType, "n");
                yield return new UnitPartProperty("Pico", prefixType, "p");
                yield return new UnitPartProperty("Femto", prefixType, "f");
                yield return new UnitPartProperty("Atto", prefixType, "a");
                yield return new UnitPartProperty("Zepto", prefixType, "z");
                yield return new UnitPartProperty("Yocto", prefixType, "y");
            }
        }

        private class PrefixUnitPartItem : UnitPartsItemBase
        {
            public PrefixUnitPartItem(string typeName, UnitPartProperty[] properties) : base($"Prefix{typeName}")
            {
                Properties = properties;
            }

            public override string[] GetChildPartTypes()
            {
                return Properties.Select(p => p.PropertyType).ToArray();
            }

            public override string GenerateAsContainedCode()
            {
                return "\t\t" + string.Join($"{Environment.NewLine}\t\t", Properties.Select(p => p.AsStaticProperty()));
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

            {string.Join($"{Environment.NewLine}\t\t\t", Properties.Select(p => p.AsInstanceProperty()))}
        }}
";
            }
        }

        private class PerUnitPartsItem : UnitPartsItemBase
        {
            private readonly string _nextType;

            public PerUnitPartsItem(string unitPartType, string nextType = null) : base($"Per{unitPartType}")
            {
                _nextType = nextType ?? $"{unitPartType}UnitPart";

                Properties = new[] { new UnitPartProperty("Per", _nextType, string.Empty) };
            }

            public override string[] GetChildPartTypes()
            {
                return Properties.Select(p => p.PropertyType).ToArray();
            }

            public override string GenerateAsContainedCode()
            {
                return string.Join(Environment.NewLine, Properties.Select(p => p.AsStaticProperty()));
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

            {string.Join($"{Environment.NewLine}\t\t\t", Properties.Select(p => p.AsInstanceProperty()))}
        }}
";
            }
        }
    }
}