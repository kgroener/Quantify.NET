using Quantify.NET.SourceGenerators.SyntaxReceivers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Quantify.NET.SourceGenerators.Extensions;
using System.Reflection;
using System.IO;
using Quantify.NET.SourceGenerators.Generators.Models;

namespace Quantify.NET.SourceGenerators.Generators
{
    [Generator]
    public class QuantitySourceGenerator : ISourceGenerator
    {
        private static readonly IReadOnlyDictionary<string, (string Name, int Rank)> Prefixes = new Dictionary<string, (string Name, int Rank)>
        {
            {"Y", ("Yotta", 10)},
            {"Z", ("Zetta", 9)},
            {"E", ("Exa"  , 8)} ,
            {"P", ("Peta" , 7)},
            {"T", ("Tera" , 6)},
            {"G", ("Giga" , 5)},
            {"M", ("Mega" , 4)},
            {"k", ("Kilo" , 1)},
            {"h", ("Hecto", 2)},
            {"da",("Deca",  2)},
            {"d", ("Deci" , 2)},
            {"c", ("Centi", 1)},
            {"m", ("Milli", 1)},
            {"µ", ("Micro", 2)},
            {"n", ("Nano" , 4)},
            {"p", ("Pico" , 6)},
            {"f", ("Femto", 7)},
            {"a", ("Atto" , 8)},
            {"z", ("Zepto", 9)},
            {"y", ("Yocto", 10)}
        };

        private enum SourceCodes
        {
            Quantity,
            QuantityUnit
        }

        public void Initialize(GeneratorInitializationContext context)
        {
            context.RegisterForSyntaxNotifications(() => new QuantityMetadataSyntaxReceiver());
        }

        public void Execute(GeneratorExecutionContext context)
        {
            if (!(context.SyntaxContextReceiver is QuantityMetadataSyntaxReceiver quantitySyntax))
            {
                return;
            }

            //if (!Debugger.IsAttached)
            //{
            //    Debugger.Launch();
            //}

            var quantityConstructionDatas = GetQuantityConstructionDatas(quantitySyntax);

            //The order in which units get constructed is imported, due to the fact that
            //generic types that have not been generated yet will have a non-generic name
            //(e.g. Something<SomeType, int> will result in Something)
            //in the constructor arguments of the UnitDefinitionFromCompositionAttribute attribute
            //which will cause all sorts of problems
            Dictionary<string, QuantityConstructionData> constructedUnits = new Dictionary<string, QuantityConstructionData>();
            int unconstructableItems = 0;

            while (quantityConstructionDatas.Any())
            {
                var currentConstructionData = quantityConstructionDatas[0];
                quantityConstructionDatas.RemoveAt(0);

                bool canConstruct = true;
                foreach (var dependency in currentConstructionData.QuantityDependencies)
                {
                    if (!constructedUnits.ContainsKey(dependency))
                    {
                        quantityConstructionDatas.Add(currentConstructionData);
                        canConstruct = false;
                        break;
                    }
                }

                if (!canConstruct)
                {
                    if (unconstructableItems++ >= quantityConstructionDatas.Count)
                    {
                        break;
                    }

                    continue;
                }

                unconstructableItems = 0;

                ConstructQuantity(context, currentConstructionData);
            }
        }

        private static string GetQuantitySourceCode(QuantityConstructionData data)
        {
            return GetSourceCode(SourceCodes.Quantity, data);
        }

        private static string GetQuantityUnitSourceCode(GeneratorExecutionContext context, QuantityConstructionData data)
        {
            var constructionData = new QuantityUnitConstructionData(data);

            //TODO set unit properties

            return GetSourceCode(SourceCodes.QuantityUnit, constructionData);
        }

        private static string GetSourceCode(SourceCodes source, QuantityConstructionData data)
        {
            var assembly = Assembly.GetAssembly(typeof(QuantitySourceGenerator));
            var sourceName = assembly.GetManifestResourceNames().Single(r => r.EndsWith($"{source}.src"));
            using (var sourceFileStream = assembly.GetManifestResourceStream(sourceName))
            {
                using (var streamReader = new StreamReader(sourceFileStream))
                {
                    var sourceCode = streamReader.ReadToEnd();

                    foreach (var property in data.GetType().GetProperties())
                    {
                        if (property.PropertyType != typeof(string) && property.PropertyType != typeof(string[]))
                        {
                            continue;
                        }

                        var propertyName = property.Name;

                        var fullCapsPropertyName = Regex
                            .Replace(propertyName, "((?<=[a-z])[A-Z]|[A-Z](?=[a-z]))", "_$1")
                            .Trim('_')
                            .ToUpperInvariant();

                        var propertyValue = property.GetValue(data);
                        var propertyStringValue = propertyValue is string[] arrayData
                            ? string.Join(" ", arrayData)
                            : propertyValue.ToString();

                        sourceCode = sourceCode.Replace($"##{fullCapsPropertyName}##", propertyStringValue);
                    }

                    return sourceCode;
                }
            }
        }

        private static string GetGenericTypeDefinitions(INamedTypeSymbol symbol)
        {
            if (!symbol.IsGenericType)
            {
                return string.Empty;
            }

            return $"<{string.Join(",", symbol.TypeParameters.Select(t => t.Name))}>";
        }

        private static string GetQuantityTypeName(string quantityName, INamedTypeSymbol symbol)
        {
            return $"{quantityName}{GetGenericTypeDefinitions(symbol)}";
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

        private static string GetFileName(SourceCodes sourceType, QuantityConstructionData constructionData)
        {
            var genericTypeFileName = constructionData.GenericTypeDefinition
                .Replace("<", string.Empty)
                .Replace(">", string.Empty)
                .Replace(",", "_");

            if (genericTypeFileName.Length > 0)
            {
                genericTypeFileName = $"_Of_{genericTypeFileName}";
            }

            switch (sourceType)
            {
                case SourceCodes.Quantity:
                    return $"{constructionData.QuantityName}{genericTypeFileName}.cs";

                case SourceCodes.QuantityUnit:
                    return $"{constructionData.QuantityName}Unit{genericTypeFileName}.cs";

                default:
                    throw new ArgumentOutOfRangeException(nameof(sourceType));
            }
        }

        private void ConstructQuantity(GeneratorExecutionContext context, QuantityConstructionData constructionData)
        {
            var quantitySourceCode = GetQuantitySourceCode(context, SourceCodes.Quantity, constructionData);
            var unitSourceCode = GetQuantitySourceCode(context, SourceCodes.QuantityUnit, constructionData);
            context.AddSource(GetFileName(SourceCodes.Quantity, constructionData), quantitySourceCode);
            context.AddSource(GetFileName(SourceCodes.QuantityUnit, constructionData), unitSourceCode);
        }

        private List<QuantityConstructionData> GetQuantityConstructionDatas(QuantityMetadataSyntaxReceiver quantitySyntax)
        {
            List<QuantityConstructionData> quantityConstructionDatas = new List<QuantityConstructionData>();

            foreach (var metadataSymbol in quantitySyntax.Classes)
            {
                var dependencies = GetQuantityDependencies(metadataSymbol);
                quantityConstructionDatas.Add(new QuantityConstructionData()
                {
                    QuantityName = metadataSymbol.Name.Replace("Metadata", string.Empty),
                    GenericTypeDefinition = GetGenericTypeDefinitions(metadataSymbol),
                    GenericTypeConstraints = GetTypeConstraints(metadataSymbol).ToArray(),
                    MetadataNamespace = metadataSymbol.ContainingNamespace.ToString(),
                    QuantityDependencies = dependencies
                });
            }

            return quantityConstructionDatas;
        }

        private string[] GetQuantityDependencies(INamedTypeSymbol metadataSymbol)
        {
            List<string> typeDependencies = new List<string>();

            foreach (var attribute in metadataSymbol.GetAttributes())
            {
                switch (attribute.AttributeClass.ToDisplayString())
                {
                    case "Quantify.NET.Attributes.UnitDefinitionFromCompositionAttribute":
                        var numberOfCompositionParts = attribute.ConstructorArguments.Length / 2;

                        for (int i = 0; i < numberOfCompositionParts; i++)
                        {
                            var type = attribute.ConstructorArguments[i * 2].Value.ToString();
                            if (type.StartsWith("Quantify.NET.Quantities."))
                            {
                                type = type.Remove(0, "Quantify.NET.Quantities.".Length);
                            }
                            typeDependencies.Add(type);
                        }
                        break;
                }
            }

            return typeDependencies.ToArray();
        }

        private string CreateUnitProperty(string propertyName, string abbreviation, string unitContainerName, INamedTypeSymbol metadataSymbol, bool shouldReformat,
            string genericTypeDefinition, out string accessor)
        {
            StringBuilder propertyBuilder = new StringBuilder();
            StringBuilder propertyAccessorBuilder = new StringBuilder();

            propertyBuilder.AppendLine("\t\t/// <summary>")
                            .AppendLine($"\t\t/// {abbreviation}")
                            .AppendLine("\t\t/// </summary>");

            propertyBuilder
                .Append($"\t\tpublic static {unitContainerName}{genericTypeDefinition} {propertyName}")
                .Append(" => FromUnit(");

            propertyAccessorBuilder.Append($"{unitContainerName}{genericTypeDefinition}.{propertyName}");

            if (shouldReformat)
            {
                propertyBuilder
                    // Get the metadata
                    .Append($"{metadataSymbol.Name}{genericTypeDefinition}.Instance")
                    // call format method
                    .Append($".FormatUnitAbbreviation($\"{abbreviation}\")");
            }
            else
            {
                propertyBuilder.Append($"$\"{abbreviation}\"");
            }

            accessor = propertyAccessorBuilder.ToString();
            return propertyBuilder.Append(");").ToString();
        }

        private UnitProperty[] AddUnitContainerFromMetadata(GeneratorExecutionContext context, QuantityConstructionData unitContainerConstructionData, IReadOnlyDictionary<string, UnitProperty[]> constructedUnits)
        {
            Dictionary<string, (string Abbreviation, string PropertyAccessor, int Rank)> usedPropertyNames = new Dictionary<string, (string Abbreviation, string PropertyAccessor, int Rank)>();

            var metadataSymbol = unitContainerConstructionData.MetadataSymbol;
            var simpleQuantityName = unitContainerConstructionData.SimpleQuantityName;

            var genericTypeDefinition = GetGenericTypeDefinitions(metadataSymbol);

            var unitContainerName = $"{simpleQuantityName}Unit";
            var unitContainerType = metadataSymbol.IsGenericType ? $"{unitContainerName}{genericTypeDefinition}" : unitContainerName;
            var quantityType = metadataSymbol.IsGenericType ? $"{simpleQuantityName}{genericTypeDefinition}" : simpleQuantityName;

            StringBuilder unitContainer = new StringBuilder()
                .AppendLine($"using {metadataSymbol.ContainingNamespace};")
                .AppendLine("using Quantify.NET.Metadata.Models;")
                .AppendLine("using Quantify.NET.Helpers;")
                .AppendLine("using System;")
                .AppendLine()
                .AppendLine("namespace Quantify.NET.Quantities")
                .AppendLine("{")
                .AppendLine($"\tpublic readonly struct {unitContainerType}")
                .Append(GetTypeConstraints(metadataSymbol))
                .AppendLine("\t{")
                .AppendLine()
                .AppendLine($"\t\tinternal {unitContainerName}(string  abbreviation)")
                .AppendLine("\t\t{")
                .AppendLine("\t\t\tAbbreviation = abbreviation;")
                .AppendLine("\t\t}")
                .AppendLine()
                .AppendLine("\t\tpublic string Abbreviation { get; }")
                .AppendLine()
                .AppendLine($"\t\tprivate static {unitContainerType} FromUnit(string abbreviation)")
                .AppendLine("\t\t{")
                .AppendLine($"\t\t\treturn new {unitContainerType}(abbreviation);")
                .AppendLine("\t\t}")
                .AppendLine()
                .AppendLine($"\t\tpublic static bool TryParse(string abbreviation, out {unitContainerType} unitDefinition)")
                .AppendLine("\t\t{")
                .AppendLine($"\t\t\tif (QuantityConversionHelper.TryGetUnitDefinition(abbreviation, {quantityType}.Metadata, out _))")
                .AppendLine("\t\t\t{")
                .AppendLine("\t\t\t\tunitDefinition = FromUnit(abbreviation);")
                .AppendLine("\t\t\t\treturn true;")
                .AppendLine("\t\t\t}")
                .AppendLine("\t\t\tunitDefinition = default;")
                .AppendLine("\t\t\treturn false;")
                .AppendLine("\t\t}")
                .AppendLine()
                .AppendLine($"\t\tpublic static {unitContainerType} Parse(string abbreviation)")
                .AppendLine("\t\t{")
                .AppendLine($"\t\t\tif (!TryParse(abbreviation, out var unitDefinition))")
                .AppendLine("\t\t\t{")
                .AppendLine($"\t\t\t\tthrow new ArgumentException($\"{{abbreviation}} is not recognized as a valid unit for {quantityType}.\");")
                .AppendLine("\t\t\t}")
                .AppendLine("\t\t\treturn unitDefinition;")
                .AppendLine("\t\t}")
                .AppendLine()
                .AppendLine($"\t\tpublic static explicit operator {unitContainerType}(string abbreviation)")
                .AppendLine("\t\t{")
                .AppendLine($"\t\t\treturn Parse(abbreviation);")
                .AppendLine("\t\t}")
                .AppendLine()
                .AppendLine($"\t\tpublic static implicit operator string({unitContainerType} unit)")
                .AppendLine("\t\t{")
                .AppendLine($"\t\t\treturn unit.Abbreviation;")
                .AppendLine("\t\t}")
                .AppendLine()
                .AppendLine($"\t\tpublic override string ToString()")
                .AppendLine("\t\t{")
                .AppendLine($"\t\t\treturn Abbreviation;")
                .AppendLine("\t\t}")
                .AppendLine();

            int attributeRank = 0;

            foreach (var attribute in metadataSymbol.GetAttributes())
            {
                attributeRank++;

                switch (attribute.AttributeClass.ToDisplayString())
                {
                    //Add unit property from a unit definition
                    case "Quantify.NET.Attributes.UnitDefinitionAttribute":
                        {
                            var abbreviation = attribute.ConstructorArguments[0].Value.ToString();
                            abbreviation = Regex.Replace(abbreviation, "[\"]", "\\\"");

                            var name = attribute.ConstructorArguments[1].Value.ToString();
                            var unitPropertyName = GetUnitPropertyName(name);

                            var isSI = attribute.ConstructorArguments.Length == 2 && attribute.NamedArguments.Length == 0;

                            var prefixAllowed = (bool)(attribute.NamedArguments.SingleOrDefault(kv => kv.Key == "AllowPrefixes").Value.Value ?? false);
                            if (prefixAllowed)
                            {
                                foreach (var prefix in Prefixes)
                                {
                                    var prefixedPropertyName = GetUnitPropertyName($"{prefix.Value.Name}{name}");
                                    var prefixedAbbreviation = $"{prefix.Key}{abbreviation}";
                                    if (usedPropertyNames.ContainsKey(unitPropertyName))
                                    {
                                        Debug.WriteLine($"Skipped duplicate: {unitPropertyName}");
                                        continue;
                                    }

                                    unitContainer.AppendLine(CreateUnitProperty(prefixedPropertyName, prefixedAbbreviation, unitContainerName, metadataSymbol, metadataSymbol.IsGenericType, genericTypeDefinition, out var prefixAccessor));
                                    usedPropertyNames.Add(prefixedPropertyName, (prefixedAbbreviation, prefixAccessor, attributeRank + prefix.Value.Rank));
                                }
                            }

                            if (usedPropertyNames.ContainsKey(unitPropertyName))
                            {
                                Debug.WriteLine($"Skipped duplicate: {unitPropertyName}");
                                continue;
                            }

                            unitContainer.AppendLine(CreateUnitProperty(unitPropertyName, abbreviation, unitContainerName, metadataSymbol, metadataSymbol.IsGenericType, genericTypeDefinition, out var accessor));
                            usedPropertyNames.Add(unitPropertyName, (abbreviation, accessor, attributeRank));
                            break;
                        }
                    case "Quantify.NET.Attributes.UnitDefinitionFromCompositionAttribute":
                        {
                            var numberOfCompositionParts = attribute.ConstructorArguments.Length / 2;

                            Dictionary<string, (string Abbreviation, int Rank)> unitBuilders = new Dictionary<string, (string Abbreviation, int Rank)>() { { "", ("", attributeRank) } };

                            var previousPower = 1;

                            for (int i = 0; i < numberOfCompositionParts; i++)
                            {
                                var type = attribute.ConstructorArguments[i * 2].Value.ToString();
                                if (type.StartsWith("Quantify.NET.Quantities."))
                                {
                                    type = type.Remove(0, "Quantify.NET.Quantities.".Length);
                                }

                                var explicitTypesArgument = attribute.NamedArguments.SingleOrDefault(kv => kv.Key == "ExplicitGenericTypes").Value;

                                var explicitGenericTypes = (explicitTypesArgument.IsNull ? ImmutableArray<TypedConstant>.Empty : explicitTypesArgument.Values)
                                    .Select(s => ((string)s.Value).Split(':'))
                                    .ToDictionary(k => k[0], v => v[1]);

                                var quantityPower = (int)(attribute.ConstructorArguments[(i * 2) + 1].Value ?? 1);

                                var units = new Dictionary<string, (string Abbreviation, int Rank)>();
                                foreach (var unit in constructedUnits[type])
                                {
                                    var power = quantityPower;

                                    var propertyNameBuilder = new StringBuilder();
                                    var abbreviationBuilder = new StringBuilder();
                                    if (power < 0 && previousPower > 0)
                                    {
                                        propertyNameBuilder.Append("Per");
                                    }

                                    abbreviationBuilder.Append(".");

                                    var abbreviation = unit.Abbreviation;
                                    foreach (var genericType in explicitGenericTypes)
                                    {
                                        abbreviation = Regex.Replace(abbreviation, $"(<|,| )({genericType.Key})(>|,| )", $"$1{genericType.Value}$3");
                                    }

                                    var match = Regex.Match(abbreviation, @"\^(?<POWER>-?[0-9]+)$");
                                    if (match.Success && Math.Abs(power) == 1)
                                    {
                                        power *= int.Parse(match.Groups["POWER"].Value);
                                        abbreviation = Regex.Replace(abbreviation, @"\^(?<POWER>-?[0-9]+)$", "");

                                        propertyNameBuilder.Append(unit.PropertyName);
                                        abbreviationBuilder.Append(abbreviation).Append($"^{power}");
                                    }
                                    else
                                    {
                                        var accessor = unit.Accessor;
                                        foreach (var genericType in explicitGenericTypes)
                                        {
                                            accessor = Regex.Replace(accessor, $"(<|,| )({genericType.Key})(>|,| )", $"$1{genericType.Value}$3");
                                        }

                                        propertyNameBuilder.Append(unit.PropertyName);
                                        abbreviationBuilder.Append("{").Append(accessor).Append("}");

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

                                    units.Add(propertyNameBuilder.ToString(), (abbreviationBuilder.ToString(), attributeRank + unit.Rank));
                                }

                                previousPower = quantityPower;

                                unitBuilders = unitBuilders.SelectMany(u => units.Select(u2 => new
                                {
                                    Name = u.Key + u2.Key,
                                    Abbreviation = u.Value.Abbreviation + u2.Value.Abbreviation,
                                    Rank = u.Value.Rank + u2.Value.Rank
                                })).ToDictionary(k => k.Name, v => (v.Abbreviation, v.Rank));
                            }

                            bool shouldReformat = (bool)(attribute.NamedArguments.SingleOrDefault(kv => kv.Key == "RequiresReformatOfAbbreviation").Value.Value ?? false);

                            foreach (var unitPropertyName in unitBuilders.OrderBy(r => r.Value.Rank).Take(1000)/*.OrderBy(r => r.Key)*/)
                            {
                                if (usedPropertyNames.ContainsKey(unitPropertyName.Key))
                                {
                                    Debug.WriteLine($"Skipped duplicate: {unitPropertyName.Key}");
                                    continue;
                                }

                                var unitPropertyAbbreviation = unitPropertyName.Value.Abbreviation.TrimStart('.');

                                //#if DEBUG
                                //                                unitContainer.AppendLine($"// Rank: {unitPropertyName.Value.Rank}");
                                //#endif
                                unitContainer.AppendLine(CreateUnitProperty(unitPropertyName.Key, unitPropertyAbbreviation, unitContainerName, metadataSymbol, shouldReformat, genericTypeDefinition, out var accessor));
                                usedPropertyNames.Add(unitPropertyName.Key, (unitPropertyAbbreviation, accessor, unitPropertyName.Value.Rank));
                            }
                            break;
                        }
                }
            }

            unitContainer
                .AppendLine("\t}")
                .AppendLine("}");

            var fileName = GetFileName(metadataSymbol, unitContainerName);

            context.AddSource($"{fileName}.cs", SourceText.From(unitContainer.ToString(), Encoding.UTF8));

            return usedPropertyNames.Select(kv => new UnitProperty() { PropertyName = kv.Key, Abbreviation = kv.Value.Abbreviation, Accessor = kv.Value.PropertyAccessor, Rank = kv.Value.Rank }).ToArray();
        }

        private QuantityConstructionData CreateUnitContainerConstructionData(INamedTypeSymbol metadataSymbol, string simpleQuantityName, string quantityTypeName)
        {
            var genericTypeDefinition = GetGenericTypeDefinitions(metadataSymbol);

            var unitContainerName = $"{simpleQuantityName}Unit";
            var unitContainerType = metadataSymbol.IsGenericType ? $"{unitContainerName}{genericTypeDefinition}" : unitContainerName;

            List<string> typeDependencies = new List<string>();

            foreach (var attribute in metadataSymbol.GetAttributes())
            {
                switch (attribute.AttributeClass.ToDisplayString())
                {
                    case "Quantify.NET.Attributes.UnitDefinitionFromCompositionAttribute":
                        var numberOfCompositionParts = attribute.ConstructorArguments.Length / 2;

                        for (int i = 0; i < numberOfCompositionParts; i++)
                        {
                            var type = attribute.ConstructorArguments[i * 2].Value.ToString();
                            if (type.StartsWith("Quantify.NET.Quantities."))
                            {
                                type = type.Remove(0, "Quantify.NET.Quantities.".Length);
                            }
                            typeDependencies.Add(type);
                        }
                        break;
                }
            }

            const string GENERIC_TYPE_PART = "<(?<GenericType>[a-zA-Z0-9 ]+,?)+>";
            var genericTypesMatch = Regex.Match(quantityTypeName, GENERIC_TYPE_PART);
            if (genericTypesMatch.Success)
            {
                var captures = genericTypesMatch.Groups["GenericType"].Captures.Count;
                var unconstructedGenericPart = $"<{new string(',', captures - 1)}>";
                quantityTypeName = Regex.Replace(quantityTypeName, GENERIC_TYPE_PART, unconstructedGenericPart);
            }

            return new QuantityConstructionData()
            {
                UnitContainerTypeName = unitContainerType,
                SimpleQuantityName = simpleQuantityName,
                QuantityTypeName = quantityTypeName,
                MetadataSymbol = metadataSymbol,
                TypeDependencies = typeDependencies.ToArray()
            };
        }

        private string GetQuantityDefinition(string quantityName, INamedTypeSymbol metadataSymbol)
        {
            var definitionBuilder = new StringBuilder();

            var quantityTypeName = GetQuantityTypeName(quantityName, metadataSymbol);

            definitionBuilder.Append($"public readonly partial struct {quantityTypeName}");
            definitionBuilder.AppendLine($" : IQuantity<{quantityTypeName}, ##UNIT_TYPE##, {metadataSymbol.ToDisplayString()}>");

            if (metadataSymbol.IsGenericType)
            {
                definitionBuilder.AppendLine(GetTypeConstraints(metadataSymbol));
            }

            return definitionBuilder.ToString();
        }

        private IEnumerable<string> GetTypeConstraints(INamedTypeSymbol metadataSymbol)
        {
            foreach (var typeParameter in metadataSymbol.TypeParameters)
            {
                StringBuilder definitionBuilder = new StringBuilder();
                if (HasTypeConstraints(typeParameter))
                {
                    definitionBuilder.Append($"where {typeParameter.Name} :");
                    var constraints = new List<string>();

                    if (typeParameter.HasValueTypeConstraint)
                    {
                        constraints.Add("struct");
                    }

                    if (typeParameter.HasReferenceTypeConstraint)
                    {
                        constraints.Add("class");
                    }

                    if (typeParameter.HasUnmanagedTypeConstraint)
                    {
                        constraints.Add("unmanaged");
                    }

                    if (typeParameter.HasNotNullConstraint)
                    {
                        constraints.Add("notnull");
                    }

                    foreach (var typeConstraint in typeParameter.ConstraintTypes)
                    {
                        constraints.Add($" {typeConstraint.ToDisplayString()}");
                    }

                    if (typeParameter.HasConstructorConstraint)
                    {
                        constraints.Add("new()");
                    }

                    yield return string.Join(", ", constraints);
                }
            }
        }

        private bool HasTypeConstraints(ITypeParameterSymbol typeParameterSymbol)
        {
            return
                typeParameterSymbol.HasReferenceTypeConstraint ||
                typeParameterSymbol.HasValueTypeConstraint ||
                typeParameterSymbol.HasConstructorConstraint ||
                typeParameterSymbol.HasNotNullConstraint ||
                typeParameterSymbol.HasUnmanagedTypeConstraint ||
                !typeParameterSymbol.ConstraintTypes.IsEmpty;
        }

        private class UnitProperty
        {
            public string Abbreviation { get; set; }
            public string PropertyName { get; set; }
            public string Accessor { get; set; }
            public int Rank { get; set; }
        }
    }
}