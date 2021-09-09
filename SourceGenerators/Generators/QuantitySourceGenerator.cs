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
        private static readonly Dictionary<string, Assembly> LoadedExternalAssemblies = new Dictionary<string, Assembly>();

        private enum SourceCodes
        {
            Quantity,
            QuantityUnit,
            QuantityContainerExtensions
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

            var externalAssemblies = LoadExternalAssemblies(context.Compilation.References
                .OfType<PortableExecutableReference>()
                .ToDictionary(k => Path.GetFileNameWithoutExtension(k.FilePath), v => v.FilePath));

#if DEBUG_SOURCE_GENERATOR
            if (!Debugger.IsAttached)
            {
                Debugger.Launch();
            }
#endif
            try
            {
                var quantityConstructionDatas = GetQuantityConstructionDatas(quantitySyntax)
                    .OrderBy(q => q.QuantityDependencies.Length)
                    .ToList();

                //The order in which units get constructed is imported, due to the fact that
                //generic types that have not been generated yet will have a non-generic name
                //(e.g. Something<SomeType, int> will result in Something)
                //in the constructor arguments of the UnitDefinitionFromCompositionAttribute attribute
                //which will cause all sorts of problems
                Dictionary<string, QuantityConstructionData> constructedUnits = new Dictionary<string, QuantityConstructionData>();
                int unconstructableItems = 0;

                var quantitiesFromReferences = new HashSet<Type>(externalAssemblies
                    .Where(a => IsQuantityProvider(a, quantityConstructionDatas))
                    .SelectMany(a =>
                    {
                        try
                        {
                            return a.ExportedTypes.Where(IsQuantityType);
                        }
                        catch (Exception ex)
                        {
                            return Enumerable.Empty<Type>();
                        }
                    }));

                var quantityNamesFromReferences = new HashSet<string>(quantitiesFromReferences.Select(q => q.FullName));

                _unitPropertyGenerator = new UnitPropertyGenerator(quantitiesFromReferences.ToArray());

                while (quantityConstructionDatas.Any())
                {
                    var currentConstructionData = quantityConstructionDatas[0];
                    quantityConstructionDatas.RemoveAt(0);

                    bool canConstruct = currentConstructionData.QuantityDependencies.All(dependency =>
                        constructedUnits.ContainsKey(dependency) || quantityNamesFromReferences.Contains(dependency));

                    if (!canConstruct)
                    {
                        //Place the current data back into the line
                        quantityConstructionDatas.Add(currentConstructionData);
                        if (unconstructableItems++ >= quantityConstructionDatas.Count)
                        {
                            break;
                        }

                        continue;
                    }

                    unconstructableItems = 0;

                    ConstructQuantity(context, currentConstructionData);
                    var nameWithoutNamespace = $"{currentConstructionData.QuantityName}{currentConstructionData.UnconstructedGenericTypeDefinition}";
                    constructedUnits.Add($"{currentConstructionData.QuantityNamespace}.{nameWithoutNamespace}", currentConstructionData);
                }

                var extensionsData = new QuantityContainerExtensionData()
                {
                    ExtensionsNamespace = $"{context.Compilation.AssemblyName ?? constructedUnits.Values.FirstOrDefault()?.QuantityNamespace}.Extensions",
                    ExtensionMethods = GenerateExtensionMethods(constructedUnits.Values).ToArray(),
                    QuantityNamespaces = constructedUnits.Values.Select(c => $"using {c.QuantityNamespace};").Distinct().ToArray()
                };

                var extensionsSourceCode = GenerateSourceCode(SourceCodes.QuantityContainerExtensions, extensionsData);
                context.AddSource("QuantityContainerExtensions.cs", extensionsSourceCode);
            }
            catch (Exception ex)
            {
#if DEBUG
                throw new Exception(ex.ToString());
#endif
            }
        }

        private static bool IsMicrosoftAssembly(Assembly assembly)
        {
            return assembly.FullName.StartsWith("System.")
                   || assembly.FullName.StartsWith("mscorlib")
                   || assembly.FullName.StartsWith("netstandard")
                   || assembly.FullName.StartsWith("Microsoft");
        }

        private IEnumerable<Assembly> LoadExternalAssemblies(Dictionary<string, string> references)
        {
            Assembly CurrentDomainOnAssemblyResolve(object sender, ResolveEventArgs args)
            {
                return Assembly.Load(args.Name);
            }

            AppDomain.CurrentDomain.AssemblyResolve += CurrentDomainOnAssemblyResolve;
            
            foreach (var reference in references)
            {
                yield return LoadAssemblyFromFile(reference.Value);
            }

            AppDomain.CurrentDomain.AssemblyResolve -= CurrentDomainOnAssemblyResolve;
        }

        private static Assembly LoadAssemblyFromFile(string file)
        {
            if (!LoadedExternalAssemblies.ContainsKey(file))
            {
                var bytes = File.ReadAllBytes(file);

                var assembly = Assembly.Load(bytes);
                LoadedExternalAssemblies[file] = assembly;
            }

            return LoadedExternalAssemblies[file];
        }


        private bool IsQuantityType(Type type)
        {
            if (type == null)
            {
                return false;
            }

            try
            {
                return type.GetInterface("Quantify.NET.Contracts.IQuantity") != null || IsQuantityType(type.BaseType);
            }
            catch (Exception)
            {
                return false;
            }
        }

        private bool IsQuantityProvider(Assembly assembly, List<QuantityConstructionData> quantityConstructionDatas)
        {
            var assemblyName = assembly.GetName().Name;

            return quantityConstructionDatas.Any(d => d.MetadataNamespace.StartsWith(assemblyName));
        }

        private static string GetQuantitySourceCode(QuantityConstructionData data)
        {
            return GenerateSourceCode(SourceCodes.Quantity, data);
        }

        private static string GenerateSourceCode(SourceCodes source, object data)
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

                string key = $"##{fullCapsPropertyName}##";

                if (propertyValue is string[] arrayData)
                {
                    foreach (var whiteSpace in Regex
                        .Matches(sourceCode, @$"(?<WHITESPACE>[\t ]*){key}")
                        .Cast<Match>()
                        .Select(m => m.Groups["WHITESPACE"].Value)
                        .OrderByDescending(m => m.Length))
                    {
                        sourceCode = sourceCode.Replace($"{whiteSpace}{key}", $"{whiteSpace}{string.Join($"{Environment.NewLine}{whiteSpace}", arrayData)}");
                    }
                }
                else
                {
                    sourceCode = sourceCode.Replace(key, propertyValue.ToString());
                }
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

        private static string GetQuantityNamespace(string metadataNamespace)
        {
            return Regex.Replace(metadataNamespace, @"(\.\w*?Metadatas?)", "", RegexOptions.IgnoreCase);
        }

        private IEnumerable<string> GenerateExtensionMethods(IEnumerable<QuantityConstructionData> constructedUnitsValues)
        {
            return constructedUnitsValues.Select(data => $"public static {data.QuantityName}{data.GenericTypeDefinition} {data.QuantityName}{data.GenericTypeDefinition}(this QuantityContainer container) {string.Join(" ", data.GenericTypeConstraints)} => default;");
        }

        private string GetQuantityUnitSourceCode(GeneratorExecutionContext context, QuantityConstructionData data)
        {
            var constructionData = new QuantityUnitConstructionData(data);

            //var unitProperties = _unitPropertyGenerator.GenerateUnitProperties(data).ToArray();
            var unitCompositionParts = _unitPropertyGenerator.GenerateUnitCompositionProperties(context, data);

            constructionData.CompositionProperties = unitCompositionParts.CompositionProperties;
            constructionData.QuantityUnitParts = unitCompositionParts.QuanitityUnitParts;

            return GenerateSourceCode(SourceCodes.QuantityUnit, constructionData);
        }

        private void ConstructQuantity(GeneratorExecutionContext context, QuantityConstructionData constructionData)
        {
            var quantitySourceCode = GetQuantitySourceCode(constructionData);
            var unitSourceCode = GetQuantityUnitSourceCode(context, constructionData);
            context.AddSource(GetFileName(SourceCodes.Quantity, constructionData), quantitySourceCode);
            context.AddSource(GetFileName(SourceCodes.QuantityUnit, constructionData), unitSourceCode);
        }

        private IEnumerable<QuantityConstructionData> GetQuantityConstructionDatas(QuantityMetadataSyntaxReceiver quantitySyntax)
        {
            foreach (var metadataSymbol in quantitySyntax.Classes)
            {
                var dependencies = GetQuantityDependencies(metadataSymbol);
                yield return new QuantityConstructionData()
                {
                    MetadataSymbol = metadataSymbol,
                    QuantityName = metadataSymbol.Name.Replace("Metadata", string.Empty),
                    GenericTypeDefinition = GetGenericTypeDefinitions(metadataSymbol),
                    GenericTypeConstraints = GetTypeConstraints(metadataSymbol).ToArray(),
                    MetadataNamespace = metadataSymbol.ContainingNamespace.ToString(),
                    QuantityNamespace = GetQuantityNamespace(metadataSymbol.ContainingNamespace.ToString()),
                    QuantityDependencies = dependencies
                };
            }
        }

        private string[] GetQuantityDependencies(INamedTypeSymbol metadataSymbol)
        {
            var quantityNamespace = GetQuantityNamespace(metadataSymbol.ContainingNamespace.ToString());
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
                            if (!type.Contains("."))
                            {
                                type = $"{quantityNamespace}.{type}";
                            }
                            typeDependencies.Add(type);
                        }
                        break;
                }
            }

            return typeDependencies.ToArray();
        }

        private IEnumerable<string> GetTypeConstraints(INamedTypeSymbol metadataSymbol)
        {
            foreach (var typeParameter in metadataSymbol.TypeParameters)
            {
                if (!HasTypeConstraints(typeParameter))
                {
                    continue;
                }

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

                yield return $"where {typeParameter.Name} : {string.Join(", ", constraints)}";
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

        private class QuantityContainerExtensionData
        {
            public string[] QuantityNamespaces { get; set; }
            public string ExtensionsNamespace { get; set; }
            public string[] ExtensionMethods { get; set; }
        }
    }
}