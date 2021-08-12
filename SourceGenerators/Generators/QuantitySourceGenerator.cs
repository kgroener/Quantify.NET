using Quantify.NET.SourceGenerators.SyntaxReceivers;
using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Reflection;
using System.IO;
using System.Runtime.InteropServices.ComTypes;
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

        private UnitPropertyGenerator _unitPropertyGenerator;

        private enum SourceCodes
        {
            Quantity,
            QuantityUnit
        }

        public void Initialize(GeneratorInitializationContext context)
        {
            context.RegisterForSyntaxNotifications(() => new QuantityMetadataSyntaxReceiver());
            _unitPropertyGenerator = new UnitPropertyGenerator();
        }

        public void Execute(GeneratorExecutionContext context)
        {
            if (!(context.SyntaxContextReceiver is QuantityMetadataSyntaxReceiver quantitySyntax))
            {
                return;
            }

#if DEBUG_SOURCE_GENERATOR
            if (!Debugger.IsAttached)
            {
                Debugger.Launch();
            }
#endif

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

        private string GetQuantityUnitSourceCode(GeneratorExecutionContext context, QuantityConstructionData data)
        {
            var constructionData = new QuantityUnitConstructionData(data);

            //TODO set unit properties
            var unitProperties = _unitPropertyGenerator.GenerateUnitProperties(context, data);

            var sourceCode = GetSourceCode(SourceCodes.QuantityUnit, constructionData);

            return sourceCode.Replace("##UNIT_PROPERTIES##", string.Join(Environment.NewLine, unitProperties));
        }

        private static string GetSourceCode(SourceCodes source, QuantityConstructionData data)
        {
            var assembly = Assembly.GetAssembly(typeof(QuantitySourceGenerator));
            var sourceName = assembly.GetManifestResourceNames().Single(r => r.EndsWith($"{source}.src"));
            using var sourceFileStream = assembly.GetManifestResourceStream(sourceName) ?? throw new InvalidOperationException($"No resource stream found with name {sourceName}");
            using var streamReader = new StreamReader(sourceFileStream);
            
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

        private static string GetGenericTypeDefinitions(INamedTypeSymbol symbol)
        {
            if (!symbol.IsGenericType)
            {
                return string.Empty;
            }

            return $"<{string.Join(",", symbol.TypeParameters.Select(t => t.Name))}>";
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
            var quantitySourceCode = GetQuantitySourceCode(constructionData);
            var unitSourceCode = GetQuantityUnitSourceCode(context, constructionData);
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
    }
}