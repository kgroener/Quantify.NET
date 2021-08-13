using Microsoft.CodeAnalysis;
using Quantify.NET.SourceGenerators.Generators.Models;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Quantify.NET.SourceGenerators.Generators
{
    internal class UnitPropertyGenerator
    {
        private readonly Dictionary<string, UnitProperty[]> _constructedUnits = new Dictionary<string, UnitProperty[]>();

        public IEnumerable<string> GenerateUnitProperties(GeneratorExecutionContext context, QuantityConstructionData constructionData)
        {
            var unitDefinitions = GetUnitPropertiesFromDefinitions(constructionData).ToArray();

            var referencedAssemblies = context.Compilation.ExternalReferences
                .Select(e => context.Compilation.GetAssemblyOrModuleSymbol(e) as IAssemblySymbol)
                .Where(s => s != null && !s.Name.StartsWith("System."));

            var unitDefinitionsFromCompositions = GetUnitDefinitionsFromCompositions(referencedAssemblies, constructionData);

            var unitProperties = unitDefinitions.Concat(unitDefinitionsFromCompositions).ToArray();

            foreach (var unitProperty in unitProperties)
            {
                yield return CreateUnitPropertySourceCode(unitProperty, constructionData);
            }

            _constructedUnits.Add($"{constructionData.QuantityNamespace}.{constructionData.QuantityName}{constructionData.UnconstructedGenericTypeDefinition}", unitProperties);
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

        private IEnumerable<QuantityUnitPartConstructionData> GetUnitDefinitionsFromCompositions(IEnumerable<IAssemblySymbol> referencedAssemblies, QuantityConstructionData constructionData)
        {
            // Milli.Gram.Per.Centi.MeterSquared.Second

            // [Per.][Prefix.]Part1.[Per.][Prefix.]Part2

            /*
                public struct SomeUnit
                {
	                UnitPart1 Per => new UnitPart1();
	                
	                public struct PrefixUnitPart1 : UnitPart1
	                {
		                private readonly string _prefix;

		                UnitPart1(string prefix)
		                {
			                _prefix = prefix;
		                }

		                PrefixedUnitPart1 Milli => new UnitPart1($"{_prefix}m");		
	                }

	                public struct UnitPart1
	                {
		                private readonly string _prefix;

		                PrefixedUnitPart1(string prefix)
		                {
			                _prefix = prefix;
		                }

		                UnitPart2 Gram => new UnitPart2($"{_prefix}g");
	                }
                }
             */

            const string UNIT_COMPOSITION_ATTRIBUTE = "Quantify.NET.Attributes.UnitDefinitionFromCompositionAttribute";
            const string EXPLICIT_GENERIC_TYPES_ARGUMENT = "ExplicitGenericTypes";
            const string REQUIRES_REFORMAT_ARGUMENT = "RequiresReformatOfAbbreviation";

            List<List<QuantityUnitPartConstructionData>> quanityParts = new List<List<QuantityUnitPartConstructionData>>();

            foreach (var attribute in constructionData.MetadataSymbol.GetAttributes()
                .Where(a => a.AttributeClass.ToDisplayString() == UNIT_COMPOSITION_ATTRIBUTE)
                .Select((a, i) => new { Definition = a, Index = i }))
            {
                List<QuantityUnitPartConstructionData> compositionParts = new List<QuantityUnitPartConstructionData>();

                bool shouldReformat = (bool)(GetNamedArgumentValue(attribute.Definition, REQUIRES_REFORMAT_ARGUMENT) ?? false);
                var numberOfCompositionParts = attribute.Definition.ConstructorArguments.Length / 2;
                var previousPower = 1;

                Dictionary<string, (string Abbreviation, int Rank)> unitBuilders = new Dictionary<string, (string Abbreviation, int Rank)>() { { "", ("", 0) } };

                for (int i = 0; i < numberOfCompositionParts; i++)
                {
                    var typeArgument = attribute.Definition.ConstructorArguments[i * 2].Value.ToString();

                    string type = GetUnconstructedTypeName(typeArgument);

                    if (!_constructedUnits.ContainsKey(type))
                    {
                        type = $"{constructionData.QuantityNamespace}.{type}";
                        if (!_constructedUnits.ContainsKey(type))
                        {
                            throw new InvalidOperationException($"Type {typeArgument} not found");
                        }
                    }

                    var quantityPower = (int)(attribute.Definition.ConstructorArguments[(i * 2) + 1].Value ?? 1);

                    var explicitTypesArgument = attribute.Definition.NamedArguments.SingleOrDefault(kv => kv.Key == EXPLICIT_GENERIC_TYPES_ARGUMENT).Value;
                    var explicitGenericTypes = (explicitTypesArgument.IsNull ? ImmutableArray<TypedConstant>.Empty : explicitTypesArgument.Values)
                                    .Select(s => ((string)s.Value).Split(':'))
                                    .ToDictionary(k => k[0], v => v[1]);

                    var units = new Dictionary<string, (string Abbreviation, int Rank)>();
                    foreach (var unit in _constructedUnits[type].GroupBy(u => u.PropertyName).Select(u => u.First()))
                    {
                        var propertyValue = explicitGenericTypes.Aggregate(unit.PropertyValue, (current, genericType) => Regex.Replace(current, $"(<|,| )({genericType.Key})(>|,| )", $"$1{genericType.Value}$3"));

                        GenerateUnitProperties(units, propertyValue, unit, quantityPower, previousPower);
                    }

                    bool isLastPart = (i + 1 == numberOfCompositionParts);
                    var unitPartName = typeArgument
                                                .Replace("<", string.Empty)
                                                .Replace(">", string.Empty)
                                                .Replace(",", "_");
                    var nextType = (!isLastPart
                        ? attribute.Definition.ConstructorArguments[(i + 1) * 2].Value.ToString()
                        : $"{constructionData.QuantityUnitName}{constructionData.GenericTypeDefinition}")
                        .Replace("<", string.Empty).Replace(">", string.Empty).Replace(",", "_"); ;

                    var quantityUnitPart = new QuantityUnitPartConstructionData(constructionData)
                    {
                        UnitPartName = unitPartName,
                        ResultingUnitPart = nextType,
                        UnitPartProperties = units.Select(u => $"public {nextType} {u.Key} => FromUnit(\"{u.Value.Abbreviation}\");").ToArray()
                    };

                    compositionParts.Add(quantityUnitPart);

                    previousPower = quantityPower;
                }

                quanityParts.Add(compositionParts);
            }
        }

        private class UnitProperty
        {
            public string PropertyName { get; set; }
            public string PropertyValue { get; set; }
            public bool RequiresReformatOfUnit { get; set; }
            public bool PrefixAllowed { get; internal set; }
        }
    }
}