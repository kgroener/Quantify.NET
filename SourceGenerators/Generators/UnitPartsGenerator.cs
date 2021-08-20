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

        public static (UnitPartsItemBase[] Start, UnitPartsItemBase[] Parts) GetUnitPartsFromCompositions(
            QuantityConstructionData constructionData,
            Dictionary<string, UnitProperty[]> constructedUnits)
        {
            const string UNIT_COMPOSITION_ATTRIBUTE = "Quantify.NET.Attributes.UnitDefinitionFromCompositionAttribute";

            var compositions = constructionData.MetadataSymbol.GetAttributes()
                .Where(a => a.AttributeClass.ToDisplayString() == UNIT_COMPOSITION_ATTRIBUTE)
                .SelectMany(a => GetCompositions(a, constructionData))
                .DistinctBy(d => d.ToString())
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
            var parts = unitCompositions.SelectMany(u => u.Skip(1))
                .DistinctBy(u => u.UnitPartTypeName)
                .ToDictionary(kv => kv.UnitPartTypeName, kv => kv);
            var mergedStartingCompositions = new List<UnitPartsItemBase>();

            foreach (var startingCompositionType in startingCompositions)
            {
                if (startingCompositionType.Count() <= 1)
                {
                    mergedStartingCompositions.AddRange(startingCompositionType);
                    continue;
                }

                if (startingCompositionType.Key == typeof(UnitPartItem))
                {
                    var prefixTypes = startingCompositionType.Cast<UnitPartItem>().Select(t => t.PrefixType).Distinct().ToArray();
                    var prefixParts = prefixTypes.Select(p => parts[p]).ToArray();

                    var mergedPrefixParts = new MergedUnitPartsItem(prefixParts);

                    var nextTypes = startingCompositionType.Cast<UnitPartItem>().SelectMany(t => t.Properties.Select(p => p.PropertyType)).Distinct().ToArray();
                    var properties = startingCompositionType.SelectMany(s => s.Properties).ToArray();


                    if (nextTypes.Length > 1)
                    {
                        var nextParts = nextTypes.Where(parts.ContainsKey).Select(p => parts[p]).ToArray();

                        var mergedUnitParts = new MergedUnitPartsItem(nextParts);

                        parts.Add(mergedUnitParts.UnitPartTypeName, mergedUnitParts);

                        properties = properties
                            .DistinctBy(s => s.Name)
                            .Select(p => new UnitPartProperty(p.Name, mergedUnitParts.UnitPartTypeName, p.Value))
                            .ToArray();
                    }


                    var startingUnitPartItem = new UnitPartItem("Start", mergedPrefixParts.UnitPartTypeName, properties);

                    foreach (var prefixType in prefixTypes)
                    {
                        parts.Remove(prefixType);
                    }

                    parts.Add(mergedPrefixParts.UnitPartTypeName, mergedPrefixParts);
                    mergedStartingCompositions.Add(startingUnitPartItem);

                }
                else if (startingCompositionType.Key == typeof(PerUnitPartsItem))
                {
                    var mergedParts = new MergedUnitPartsItem(startingCompositionType.ToArray());
                    var startingUnitPartItem = new PerUnitPartsItem("Start", mergedParts.UnitPartTypeName);

                    parts.Add(mergedParts.UnitPartTypeName, mergedParts);
                    mergedStartingCompositions.Add(startingUnitPartItem);

                }
                else
                {
                    throw new NotSupportedException();
                }

            }

            return (Start: mergedStartingCompositions.ToArray(), Parts: parts.Values.ToArray());
        }

        //private static IEnumerable<UnitPartsItemBase> MergeDuplicateCompositions(IEnumerable<UnitPartsItemBase> composition, Dictionary<string, UnitPartsItemBase> parts)
        //{
        //    var propertiesPerType = composition
        //        .SelectMany(c => c.Properties.Select(p => new { Property = p, Parent = c }))
        //        .GroupBy(g => g.Property.Name);

        //    List<HashSet<UnitPartsItemBase>> typesToMerge = new List<HashSet<UnitPartsItemBase>>();
        //    foreach (var overlappingTypes in propertiesPerType.Where(g => g.Count() > 1))
        //    {
        //        bool merged = false;
        //        foreach (var merging in typesToMerge)
        //        {
        //            if (!overlappingTypes.Any(t => merging.Contains(t.Parent)))
        //            {
        //                continue;
        //            }

        //            foreach (var type in overlappingTypes.Select(t => t.Parent))
        //            {
        //                merging.Add(type);
        //            }

        //            merged = true;
        //            break;
        //        }

        //        if (!merged)
        //        {
        //            typesToMerge.Add(new HashSet<UnitPartsItemBase>(overlappingTypes.Select(t => t.Parent)));
        //        }
        //    }

        //    foreach (var merger in typesToMerge)
        //    {
        //        var distinctPropertyTypes = merger.SelectMany(m => m.Properties.Select(p => p.PropertyType)).Distinct().ToArray();
        //        var propertiesWithoutPartType = merger.SelectMany(m => m.Properties).Where(p => !parts.ContainsKey(p.PropertyType));

        //        var partTypes = distinctPropertyTypes.Where(parts.ContainsKey).Select(t => parts[t]);
        //        var mergedTypes = MergeDuplicateCompositions(partTypes, parts);


        //        var distinctPropertiesNames = merger.SelectMany(m => m.Properties).DistinctBy(p =>  p.Name).ToArray();
        //        var distinctPropertiesNamesType = new MergedUnitPartsItem(distinctPropertiesNames.Select(n => new UnitPartProperty(n.Name,  )));

        //    }

        //}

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



            foreach (var composition in compositionData.Definition.Select((c, i) => new { Composition = c, Index = i }))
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

                var properties = constructedUnits[type];

                (UnitPartProperty Property, bool PrefixAllowed)[] allConstructedProperties = ConstructProperties(properties, nextType, power);

                yield return new UnitPartItem(compositionPartName, allConstructedProperties.Select(p => p.Property).ToArray());
                yield return new PrefixUnitPartItem(compositionPartName, allConstructedProperties.Where(p => p.PrefixAllowed).Select(p => p.Property).ToArray());

                previousPower = power;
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

        internal abstract class UnitPartsItemBase
        {
            public UnitPartsItemBase(string name)
            {
                UnitPartTypeName = $"{name}UnitPart";
            }

            public string UnitPartTypeName { get; }
            public UnitPartProperty[] Properties { get; protected set; }

            public abstract string GenerateAsStandaloneSourceCode();

            public abstract string GenerateAsContainedCode();

            public abstract string[] GetChildPartTypes();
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

            private static string GetQuantityType(AttributeData attributeData, int i, QuantityConstructionData data)
            {
                var type = attributeData.ConstructorArguments[i * 2].Value.ToString();
                if (!type.Contains("."))
                {
                    return $"{data.QuantityNamespace}.{type}";
                }

                return type;
            }

            public override string ToString()
            {
                return string.Join(".", Definition.Select(d => $"{d.Type}^{d.Power}"));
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

        internal readonly struct UnitPartProperty
        {
            public UnitPartProperty(string name, string type, string value)
            {
                Name = name;
                PropertyType = type;
                Value = value;
            }

            public string PropertyType { get; }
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

        private class UnitPartItem : UnitPartsItemBase
        {
            public UnitPartItem(string typeName, string prefixType, UnitPartProperty[] properties) : base(typeName)
            {
                Properties = properties;
                PrefixType = prefixType;
            }

            public UnitPartItem(string typeName, UnitPartProperty[] properties) : base(typeName)
            {
                Properties = properties;
                PrefixType = $"Prefix{UnitPartTypeName}";
            }

            public string PrefixType { get; }

            public override string[] GetChildPartTypes()
            {
                return Properties.Select(p => p.PropertyType).Concat(new[] { PrefixType }).ToArray();
            }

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
        .Select(p => p.AsStaticProperty()))}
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

            {string.Join($"{Environment.NewLine}\t\t\t", Properties.Select(p => p.AsInstanceProperty()))}
        }}
";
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
                return "\t\t" + string.Join($"{Environment.NewLine}\t\t", Properties
                            .Select(p => p.AsStaticProperty()));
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