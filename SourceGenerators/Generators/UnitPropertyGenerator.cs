using Microsoft.CodeAnalysis;
using Quantify.NET.SourceGenerators.Extensions;
using Quantify.NET.SourceGenerators.Generators.Models;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace Quantify.NET.SourceGenerators.Generators
{
    public class UnitProperty
    {
        public string PropertyName { get; set; }
        public string PropertyValue { get; set; }
        public bool RequiresReformatOfUnit { get; set; }
        public bool PrefixAllowed { get; internal set; }
    }

    public class CompositionPropertyCode
    {
        public string[] CompositionProperties { get; set; }
        public string[] QuanitityUnitParts { get; set; }
    }

    internal class UnitPropertyGenerator
    {
        const string UNIT_DEFINITION_ATTRIBUTE = "Quantify.NET.Attributes.UnitDefinitionAttribute";
        const string ALLOW_PREFIXES_ARGUMENT = "AllowPrefixes";
        const int ABBREVIATION_ARGUMENT_INDEX = 0;
        const int NAME_ARGUMENT_INDEX = 1;

        private readonly Dictionary<string, UnitProperty[]> _constructedUnits = new Dictionary<string, UnitProperty[]>();

        public UnitPropertyGenerator(Type[] externalQuantityTypes)
        {
            foreach (var externalQuantityType in externalQuantityTypes)
            {
                var properties = GetUnitPropertiesFromExternalType(externalQuantityType);
                _constructedUnits[externalQuantityType.FullName!] = properties.ToArray();
            }
        }

        public CompositionPropertyCode GenerateUnitCompositionProperties(GeneratorExecutionContext context, QuantityConstructionData constructionData)
        {
            GenerateUnitProperties(constructionData);

            var compositionParts = UnitPartsGenerator.GetUnitPartsFromCompositions(constructionData, _constructedUnits);

            return new CompositionPropertyCode()
            {
                CompositionProperties = compositionParts.Start.Select(p => p.GenerateAsContainedCode()).ToArray(),
                QuanitityUnitParts = compositionParts.Parts.Select(p => p.GenerateAsStandaloneSourceCode()).ToArray()
            };
        }

        public static IEnumerable<UnitProperty> GetUnitPropertiesFromExternalType(Type quantityType)
        {
            var metadataProperty = quantityType.GetProperty("Metadata", BindingFlags.Static | BindingFlags.NonPublic);
            if (metadataProperty == null)
            {
                yield break;
            }

            var metadataType = metadataProperty.PropertyType;

            var unitDefinitionAttributes = metadataType.GetCustomAttributesData().Where(a => a.AttributeType.FullName == UNIT_DEFINITION_ATTRIBUTE);

            foreach (var unitDefinitionAttribute in unitDefinitionAttributes)
            {
                var abbreviation = unitDefinitionAttribute.ConstructorArguments[ABBREVIATION_ARGUMENT_INDEX].Value.ToString();
                var unitName = unitDefinitionAttribute.ConstructorArguments[NAME_ARGUMENT_INDEX].Value.ToString();

                var prefixAllowed = (bool)(unitDefinitionAttribute.NamedArguments?.SingleOrDefault(n => n.MemberName == ALLOW_PREFIXES_ARGUMENT).TypedValue.Value ?? false);
                var shouldReformat = metadataType.IsGenericType;

                var propertyName = GetUnitPropertyName(unitName);

                yield return new UnitProperty()
                {
                    PropertyName = propertyName,
                    RequiresReformatOfUnit = shouldReformat,
                    PrefixAllowed = prefixAllowed,
                    PropertyValue = abbreviation
                };
            }
        }


        private static IEnumerable<UnitProperty> GetUnitPropertiesFromDefinitions(QuantityConstructionData constructionData)
        {
            foreach (var attribute in constructionData.MetadataSymbol.GetAttributes()
                .Where(a => a.AttributeClass?.ToDisplayString() == UNIT_DEFINITION_ATTRIBUTE)
                .Select((a, i) => new { Definition = a, Index = i }))
            {
                var abbreviation = attribute.Definition.ConstructorArguments[ABBREVIATION_ARGUMENT_INDEX].Value?.ToString();
                var unitName = attribute.Definition.ConstructorArguments[NAME_ARGUMENT_INDEX].Value?.ToString();

                if (abbreviation == null || unitName == null)
                {
                    continue;
                }

                var prefixAllowed = (bool)(GetNamedArgumentValue(attribute.Definition, ALLOW_PREFIXES_ARGUMENT) ?? false);
                bool shouldReformat = constructionData.MetadataSymbol.IsGenericType;

                var propertyName = GetUnitPropertyName(unitName);

                yield return new UnitProperty()
                {
                    PropertyName = propertyName,
                    RequiresReformatOfUnit = shouldReformat,
                    PrefixAllowed = prefixAllowed,
                    PropertyValue = abbreviation
                };
            }
        }

        private static object? GetNamedArgumentValue(AttributeData attribute, string name)
        {
            return attribute.NamedArguments.SingleOrDefault(kv => kv.Key == name).Value.Value;
        }

        private static string GetUnitPropertyName(string name)
        {
            var unitNameBuilder = new StringBuilder();

            var unitName = Regex.Replace(name, @"[\(\)-]", string.Empty);

            var parts = unitName.Split(' ');
            foreach (var part in parts)
            {
                if (string.IsNullOrWhiteSpace(part))
                {
                    continue;
                }

                var firstCharacter = char.ToUpper(part[0]);
                unitNameBuilder.Append(firstCharacter).Append(part.Substring(1));
            }

            return unitNameBuilder.ToString();
        }

        private void GenerateUnitProperties(QuantityConstructionData constructionData)
        {
            var unitDefinitions = GetUnitPropertiesFromDefinitions(constructionData).DistinctBy(p => p.PropertyName).ToArray();

            _constructedUnits.Add($"{constructionData.GetFullName(false)}", unitDefinitions);
        }
    }
}