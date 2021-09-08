using Microsoft.CodeAnalysis;
using Quantify.NET.SourceGenerators.Extensions;
using Quantify.NET.SourceGenerators.Generators.Models;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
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
        private readonly Dictionary<string, UnitProperty[]> _constructedUnits = new Dictionary<string, UnitProperty[]>();

        public UnitPropertyGenerator(Type[] externalQuantityTypes)
        {
            //TODO add unit properties from external types to constructed units
        }

        public CompositionPropertyCode GenerateUnitCompositionProperties(GeneratorExecutionContext context, QuantityConstructionData constructionData)
        {
            GenerateUnitProperties(constructionData);

            var referencedAssemblies = context.Compilation.ExternalReferences
               .Select(e => context.Compilation.GetAssemblyOrModuleSymbol(e) as IAssemblySymbol)
               .Where(s => s != null && !s.Name.StartsWith("System."));

            var compositionParts = UnitPartsGenerator.GetUnitPartsFromCompositions(constructionData, _constructedUnits);

            return new CompositionPropertyCode()
            {
                CompositionProperties = compositionParts.Start.Select(p => p.GenerateAsContainedCode()).ToArray(),
                QuanitityUnitParts = compositionParts.Parts.Select(p => p.GenerateAsStandaloneSourceCode()).ToArray()
            };
        }

        private static IEnumerable<UnitProperty> GetUnitPropertiesFromDefinitions(QuantityConstructionData constructionData)
        {
            const string UNIT_DEFINITION_ATTRIBUTE = "Quantify.NET.Attributes.UnitDefinitionAttribute";
            const string ALLOW_PREFIXES_ARGUMENT = "AllowPrefixes";
            const int ABBREVIATION_ARGUMENT_INDEX = 0;
            const int NAME_ARGUMENT_INDEX = 1;

            foreach (var attribute in constructionData.MetadataSymbol.GetAttributes()
                .Where(a => a.AttributeClass.ToDisplayString() == UNIT_DEFINITION_ATTRIBUTE)
                .Select((a, i) => new { Definition = a, Index = i }))
            {
                var abbreviation = attribute.Definition.ConstructorArguments[ABBREVIATION_ARGUMENT_INDEX].Value.ToString();
                var unitName = attribute.Definition.ConstructorArguments[NAME_ARGUMENT_INDEX].Value.ToString();
                var isSI = attribute.Definition.ConstructorArguments.Length == 2 && attribute.Definition.NamedArguments.Length == 0;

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