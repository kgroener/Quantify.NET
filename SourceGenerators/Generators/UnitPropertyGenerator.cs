using Microsoft.CodeAnalysis;
using Quantify.NET.SourceGenerators.Extensions;
using Quantify.NET.SourceGenerators.Generators.Models;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using static Quantify.NET.SourceGenerators.Generators.UnitPartsGenerator;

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
        public string CompositionProperties { get; set; }
        public string[] QuanitityUnitParts { get; set; }
    }

    internal class UnitPropertyGenerator
    {
        private readonly Dictionary<string, UnitProperty[]> _constructedUnits = new Dictionary<string, UnitProperty[]>();

        public IEnumerable<string> GenerateUnitProperties(QuantityConstructionData constructionData)
        {
            var unitDefinitions = GetUnitPropertiesFromDefinitions(constructionData).DistinctBy(p => p.PropertyName).ToArray();

            foreach (var unitProperty in unitDefinitions)
            {
                yield return CreateUnitPropertySourceCode(unitProperty, constructionData);
            }

            _constructedUnits.Add($"{constructionData.QuantityNamespace}.{constructionData.QuantityName}{constructionData.UnconstructedGenericTypeDefinition}", unitDefinitions);
        }

        public CompositionPropertyCode GenerateUnitCompositionProperties(GeneratorExecutionContext context, QuantityConstructionData constructionData)
        {
            var referencedAssemblies = context.Compilation.ExternalReferences
               .Select(e => context.Compilation.GetAssemblyOrModuleSymbol(e) as IAssemblySymbol)
               .Where(s => s != null && !s.Name.StartsWith("System."));

            List<UnitPartsItemBase> startingParts = new List<UnitPartsItemBase>();
            List<string> quantityParts = new List<string>();

            foreach (var unitParts in UnitPartsGenerator.GetUnitPartsFromCompositions(constructionData, _constructedUnits))
            {
                var constructedParts = unitParts.ToArray();

                startingParts.Add(constructedParts.First());

                StringBuilder partsSourceCode = new StringBuilder();
                foreach (var part in constructedParts.Skip(1).Select(p => p.GenerateAsStandaloneSourceCode()))
                {
                    partsSourceCode.AppendLine(part);
                }

                quantityParts.Add(partsSourceCode.ToString());
            }

            foreach (var startingPartGroup in startingParts.GroupBy(p => p.GetType()))
            {
                //TODO merge starting properties when duplicate properties arise
            }

            return new CompositionPropertyCode()
            {
                CompositionProperties = startingProperties,
                QuanitityUnitParts = quantityParts.ToArray()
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

        private static string CreateUnitPropertySourceCode(UnitProperty unit, QuantityConstructionData constructionData)
        {
            var value = $"\"{unit.PropertyValue}\"";
            if (unit.RequiresReformatOfUnit)
            {
                value = $"{constructionData.QuantityName}{constructionData.GenericTypeDefinition}.Metadata.FormatUnitAbbreviation({value})";
            }

            return $"public static {constructionData.QuantityUnitName}{constructionData.GenericTypeDefinition} {unit.PropertyName} => FromUnit({value});";
        }

        private static void GenerateUnitProperties(Dictionary<string, (string Abbreviation, int Rank)> units, string propertyValue, UnitProperty unit, int quantityPower, int previousPower)
        {
            var propertyNameBuilder = new StringBuilder();
            var abbreviationBuilder = new StringBuilder();

            var power = quantityPower;

            if (power < 0 && previousPower > 0)
            {
                propertyNameBuilder.Append("Per");
            }

            abbreviationBuilder.Append(".");

            var match = Regex.Match(propertyValue, @"\^(?<POWER>-?[0-9]+)$");
            if (match.Success && Math.Abs(power) == 1)
            {
                power *= int.Parse(match.Groups["POWER"].Value);
                propertyValue = Regex.Replace(propertyValue, @"\^(?<POWER>-?[0-9]+)$", "");

                propertyNameBuilder.Append(unit.PropertyName);
                abbreviationBuilder.Append(propertyValue).Append($"^{power}");
            }
            else
            {
                propertyNameBuilder.Append(unit.PropertyName);
                abbreviationBuilder.Append("{").Append(propertyValue).Append("}");

                switch (power)
                {
                    case 0:
                    case 1:
                        break;

                    case -1:
                        abbreviationBuilder.Append($"^{power}");
                        break;

                    case 2:
                    case -2:
                        propertyNameBuilder.Append("Squared");
                        abbreviationBuilder.Append($"^{power}");
                        break;

                    case 3:
                    case -3:
                        propertyNameBuilder.Append("Cubed");
                        abbreviationBuilder.Append($"^{power}");
                        break;

                    default:
                        propertyNameBuilder.Append($"ToThe{Math.Abs(power)}thPower");
                        abbreviationBuilder.Append($"^{power}");
                        break;
                }
            }

            var key = propertyNameBuilder.ToString();
            units.Add(key, (abbreviationBuilder.ToString(), 0));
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
    }
}