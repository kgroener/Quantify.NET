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
        public static IEnumerable<IEnumerable<UnitPartsItemBase>> GetUnitPartsFromCompositions(
                            QuantityConstructionData constructionData,
            Dictionary<string, UnitProperty[]> constructedUnits)
        {
            const string UNIT_COMPOSITION_ATTRIBUTE = "Quantify.NET.Attributes.UnitDefinitionFromCompositionAttribute";

            foreach (var attribute in constructionData.MetadataSymbol.GetAttributes()
                .Where(a => a.AttributeClass.ToDisplayString() == UNIT_COMPOSITION_ATTRIBUTE)
                .Select((a, i) => new { Definition = a, Index = i }))
            {
                yield return GenerateUnitPartsFromCompositionAttribute(attribute.Definition, constructionData, constructedUnits);
            }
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

        private static string DetermineNextType(AttributeData definition, QuantityConstructionData constructionData, int numberOfCompositionParts, int i, int power)
        {
            string nextType;
            if (i + 1 >= numberOfCompositionParts)
            {
                nextType = $"{constructionData.QuantityUnitName}{constructionData.GenericTypeDefinition}";
            }
            else
            {
                var nextPower = (int)(definition.ConstructorArguments[((i + 1) * 2) + 1].Value ?? 1);
                nextType = definition.ConstructorArguments[(i + 1) * 2].Value.ToString()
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
            AttributeData definition,
            QuantityConstructionData constructionData,
            Dictionary<string, UnitProperty[]> constructedUnits)
        {
            var numberOfCompositionParts = definition.ConstructorArguments.Length / 2;
            var previousPower = 1;

            for (int i = 0; i < numberOfCompositionParts; i++)
            {
                var typeArgument = definition.ConstructorArguments[i * 2].Value.ToString();
                var power = (int)(definition.ConstructorArguments[(i * 2) + 1].Value ?? 1);

                var nextType = DetermineNextType(definition, constructionData, numberOfCompositionParts, i, power);
                var simpleTypeName = typeArgument.Split('.').Last().Replace("<", "").Replace(">", "").Replace(",", "_");

                if (previousPower > 0 && power < 0)
                {
                    yield return new PerUnitPartsItem(simpleTypeName);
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

                yield return new UnitPartItem(simpleTypeName, allConstructedProperties.Select(p => p.PropertyCode).ToArray());
                yield return new PrefixUnitPartItem(simpleTypeName, allConstructedProperties.Where(p => p.PrefixAllowed).Select(p => p.PropertyCode).ToArray());
            }
        }

        internal abstract class UnitPartsItemBase
        {
            public UnitPartsItemBase(string name)
            {
                UnitPartTypeName = $"{name}UnitPart";
            }

            public string UnitPartTypeName { get; }

            public abstract string GenerateAsStandaloneSourceCode();

            public abstract string GenerateAsContainedCode();
        }

        private class UnitPartItem : UnitPartsItemBase
        {
            private readonly string[] _properties;

            public UnitPartItem(string typeName, string[] properties) : base(typeName)
            {
                _properties = properties;
            }

            public override string GenerateAsContainedCode()
            {
                return $@"
        public static Prefix{UnitPartTypeName} Yotta => new Prefix{UnitPartTypeName}($""Y"");
        public static Prefix{UnitPartTypeName} Zetta => new Prefix{UnitPartTypeName}($""Z"");
        public static Prefix{UnitPartTypeName} Exa => new Prefix{UnitPartTypeName}($""E"");
        public static Prefix{UnitPartTypeName} Peta => new Prefix{UnitPartTypeName}($""P"");
        public static Prefix{UnitPartTypeName} Tera => new Prefix{UnitPartTypeName}($""T"");
        public static Prefix{UnitPartTypeName} Giga => new Prefix{UnitPartTypeName}($""G"");
        public static Prefix{UnitPartTypeName} Mega => new Prefix{UnitPartTypeName}($""M"");
        public static Prefix{UnitPartTypeName} Kilo => new Prefix{UnitPartTypeName}($""k"");
        public static Prefix{UnitPartTypeName} Hecto => new Prefix{UnitPartTypeName}($""h"");
        public static Prefix{UnitPartTypeName} Deca => new Prefix{UnitPartTypeName}($""da"");
        public static Prefix{UnitPartTypeName} Deci => new Prefix{UnitPartTypeName}($""d"");
        public static Prefix{UnitPartTypeName} Centi => new Prefix{UnitPartTypeName}($""c"");
        public static Prefix{UnitPartTypeName} Milli => new Prefix{UnitPartTypeName}($""m"");
        public static Prefix{UnitPartTypeName} Micro => new Prefix{UnitPartTypeName}($""µ"");
        public static Prefix{UnitPartTypeName} Nano => new Prefix{UnitPartTypeName}($""n"");
        public static Prefix{UnitPartTypeName} Pico => new Prefix{UnitPartTypeName}($""p"");
        public static Prefix{UnitPartTypeName} Femto => new Prefix{UnitPartTypeName}($""f"");
        public static Prefix{UnitPartTypeName} Atto => new Prefix{UnitPartTypeName}($""a"");
        public static Prefix{UnitPartTypeName} Zepto => new Prefix{UnitPartTypeName}($""z"");
        public static Prefix{UnitPartTypeName} Yocto => new Prefix{UnitPartTypeName}($""y"");

        {string.Join($"{Environment.NewLine}\t\t", _properties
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

            {string.Join($"{Environment.NewLine}\t\t\t", _properties)}
        }}
";
            }
        }

        private class PrefixUnitPartItem : UnitPartsItemBase
        {
            private readonly string[] _properties;

            public PrefixUnitPartItem(string typeName, string[] properties) : base($"Prefix{typeName}")
            {
                _properties = properties;
            }

            public override string GenerateAsContainedCode()
            {
                return "\t\t" + string.Join($"{Environment.NewLine}\t\t", _properties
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

            {string.Join($"{Environment.NewLine}\t\t\t", _properties)}
        }}
";
            }
        }

        private class PerUnitPartsItem : UnitPartsItemBase
        {
            private readonly string _nextType;

            public PerUnitPartsItem(string unitPartType) : base($"Per{unitPartType}")
            {
                _nextType = $"{unitPartType}UnitPart";
            }

            public override string GenerateAsContainedCode()
            {
                return $"public {_nextType} Per => new {_nextType}(string.Empty)";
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