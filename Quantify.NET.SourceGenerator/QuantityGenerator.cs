using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Quantify.NET.SourceGenerator.Models;
using Quantify.NET.SourceGenerator.Source;

namespace Quantify.NET.SourceGenerator
{
    [Generator(LanguageNames.CSharp)]
    public class QuantityGenerator : IIncrementalGenerator
    {

        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
#if DEBUG_SOURCE_GENERATOR
            if (!System.Diagnostics.Debugger.IsAttached)
            {
                System.Diagnostics.Debugger.Launch();
            }
#endif

            IncrementalValuesProvider<QuantityToGenerate?> quantitiesToGenerate = context.SyntaxProvider.ForAttributeWithMetadataName(
                    "Quantify.NET.Attributes.GeneratedQuantityAttribute",
                    static (_, _) => true,
                    static (ctx, _) => GetQuantityToGenerate(ctx.SemanticModel, ctx.TargetNode))
                .Where(static m => m is not null);

            context.RegisterSourceOutput(quantitiesToGenerate, static (spc, source) => ExecuteQuantity(source, spc));
            context.RegisterSourceOutput(quantitiesToGenerate.Collect(), static (spc, quantities) => ExecuteBuilders(quantities, spc));
        }

        private static void ExecuteQuantity(QuantityToGenerate? quantity, SourceProductionContext spc)
        {
            if (quantity == null)
            {
                return;
            }

            string source = Sources.GetQuantitySource(quantity);
            spc.AddSource($"{quantity.HintName}.g.cs", SourceText.From(source, Encoding.UTF8));

            string? extensionsSource = Sources.GetQuantityExtensionsSource(quantity);
            if (extensionsSource is not null)
            {
                spc.AddSource($"{quantity.HintName}.Extensions.g.cs", SourceText.From(extensionsSource, Encoding.UTF8));
            }
        }

        private static void ExecuteBuilders(ImmutableArray<QuantityToGenerate?> quantities, SourceProductionContext spc)
        {
            string? source = Sources.GetQuantityBuilderExtensionsSource(quantities.Where(static q => q?.BuilderPaths.Length > 0).Select(static q => q!).ToArray());
            if (source is not null)
            {
                spc.AddSource("QuantityBuilderExtensions.g.cs", SourceText.From(source, Encoding.UTF8));
            }
        }

        private static QuantityToGenerate? GetQuantityToGenerate(SemanticModel semanticModel, SyntaxNode targetNode)
        {
            if (semanticModel.GetDeclaredSymbol(targetNode) is not INamedTypeSymbol symbol)
            {
                return null;
            }

            INamedTypeSymbol[] interfaceSymbols = symbol.AllInterfaces
                .Where(
                    i => i.ConstructedFrom.HasFullyQualifiedMetadataName("Quantify.NET.Quantities.Base.Contracts.IQuantity`5"))
                .ToArray();

            if (interfaceSymbols.Length != 1)
            {
                return null;
            }

            var interfaceSymbol = interfaceSymbols[0];
            var typeArguments = interfaceSymbol.TypeArguments;
            var name = symbol.Name;
            var namespaceValue = symbol.GetFullNamespace();

            INamedTypeSymbol unitSymbol = (INamedTypeSymbol)typeArguments[2];
            var unitNamespace = unitSymbol.GetFullNamespace();
            var unitName = unitSymbol.Name;

            var declaration = symbol.IsGenericType
                ? $"{name}<{string.Join(", ", symbol.TypeParameters.Select(t => t.Name))}>"
                : name;

            var typeConstraints = string.Join(" ", symbol.TypeParameters
                .Select(t => $"where {t.Name} : {(t.HasValueTypeConstraint ? "struct, " : "")}{(t.HasReferenceTypeConstraint ? "class, " : "")}{string.Join(", ", t.ConstraintTypes)}"));

            var quantity = new QuantityToGenerate
            {
                Name = name,
                Declaration = declaration,
                HintName = symbol.IsGenericType ? $"{name}`{symbol.Arity}" : name,
                Namespace = namespaceValue,
                TSelf = typeArguments[0].ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
                TValue = typeArguments[1].ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
                TUnit = unitSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
                TDelta = typeArguments[3].ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
                TDeltaUnit = typeArguments[4].ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
                TValueConstraints = typeConstraints,
                UnitNamespace = unitNamespace,
                UnitName = unitName
            };

            if (symbol.IsGenericType && symbol.Arity == 1)
            {
                quantity.GenericQuantityType = symbol.ConstructedFrom.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
                quantity.NonGenericQuantityType = symbol.ContainingNamespace.GetTypeMembers(name, 0)
                    .FirstOrDefault()
                    ?.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
                quantity.BuilderPaths = GetBuilderPaths(unitSymbol);
            }

            return quantity;
        }

        private static QuantityBuilderPath[] GetBuilderPaths(INamedTypeSymbol unitSymbol)
        {
            var paths = new Dictionary<string, QuantityBuilderPath>(StringComparer.Ordinal);
            foreach (IPropertySymbol property in GetProperties(unitSymbol, isStatic: true))
            {
                if (property.Name is "BaseUnit" or "SIBaseUnit" || Sources.MetricPrefixes.Contains(property.Name))
                {
                    continue;
                }

                var segments = new List<string> { property.Name };
                AddPaths(unitSymbol, property.Type, segments, new HashSet<ITypeSymbol>(SymbolEqualityComparer.Default), paths, 0);
            }

            AddCanonicalPath(unitSymbol, paths);

            foreach (QuantityBuilderPath path in paths.Values)
            {
                bool isPrefixablePath = path.Segments.Length > 0 && IsPrefixableRoot(unitSymbol, path.Segments[0]);
                if (isPrefixablePath)
                {
                    path.PrefixedUnitExpressionFormat = $"{unitSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)}.{{0}}.{string.Join(".", path.Segments)}";
                }
            }

            return paths.Values.OrderBy(static p => string.Join(".", p.Segments), StringComparer.Ordinal).ToArray();
        }

        private static void AddCanonicalPath(INamedTypeSymbol unitSymbol, Dictionary<string, QuantityBuilderPath> paths)
        {
            foreach (SyntaxReference syntaxReference in unitSymbol.DeclaringSyntaxReferences)
            {
                if (syntaxReference.GetSyntax() is not TypeDeclarationSyntax declaration)
                {
                    continue;
                }

                PropertyDeclarationSyntax? property = declaration.Members
                    .OfType<PropertyDeclarationSyntax>()
                    .FirstOrDefault(static p => p.Identifier.ValueText == "SIBaseUnit");
                ExpressionSyntax? expression = property?.Initializer?.Value ?? property?.ExpressionBody?.Expression;
                if (expression is null)
                {
                    continue;
                }

                var segments = new List<string>();
                if (!TryGetMemberPath(expression, segments))
                {
                    continue;
                }

                if (segments.Count > 1 && Sources.MetricPrefixes.Contains(segments[0]))
                {
                    segments.RemoveAt(0);
                }

                if (segments.Count == 0)
                {
                    continue;
                }

                string key = string.Join(".", segments);
                paths[key] = new QuantityBuilderPath
                {
                    Segments = segments.ToArray(),
                    UnitExpression = $"{unitSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)}.{key}"
                };
            }
        }

        private static bool TryGetMemberPath(ExpressionSyntax expression, List<string> segments)
        {
            switch (expression)
            {
                case IdentifierNameSyntax identifier:
                    segments.Add(identifier.Identifier.ValueText);
                    return true;
                case MemberAccessExpressionSyntax memberAccess when TryGetMemberPath(memberAccess.Expression, segments):
                    segments.Add(memberAccess.Name.Identifier.ValueText);
                    return true;
                default:
                    return false;
            }
        }

        private static bool IsPrefixableRoot(INamedTypeSymbol unitSymbol, string rootName)
        {
            foreach (IPropertySymbol property in GetProperties(unitSymbol, isStatic: true).Concat(GetProperties(unitSymbol, isStatic: false)))
            {
                if (!string.Equals(property.Name, rootName, StringComparison.Ordinal))
                {
                    continue;
                }

                if (property.HasAttributeWithFullyQualifiedMetadataName("Quantify.NET.Attributes.PrefixableAttribute"))
                {
                    return true;
                }

                if (IsPrefixBuilderType(property.Type))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsPrefixBuilderType(ITypeSymbol type)
        {
            foreach (INamedTypeSymbol namedType in EnumerateTypeAndBaseTypes(type))
            {
                if (namedType.Name.Contains("PrefixedCompositeUnitBuilder", StringComparison.Ordinal) ||
                    namedType.Name.Contains("IPrefixBuilder", StringComparison.Ordinal) ||
                    namedType.Name.Contains("IPrefixedUnitBuilder", StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private static IEnumerable<INamedTypeSymbol> EnumerateTypeAndBaseTypes(ITypeSymbol type)
        {
            if (type is INamedTypeSymbol namedType)
            {
                for (INamedTypeSymbol? current = namedType; current is not null; current = current.BaseType)
                {
                    yield return current;
                    foreach (INamedTypeSymbol interfaceType in current.AllInterfaces)
                    {
                        yield return interfaceType;
                    }
                }
            }
        }

        private static void AddPaths(
            INamedTypeSymbol targetUnit,
            ITypeSymbol currentType,
            List<string> segments,
            HashSet<ITypeSymbol> visitedTypes,
            Dictionary<string, QuantityBuilderPath> paths,
            int depth)
        {
            if (SymbolEqualityComparer.Default.Equals(currentType, targetUnit))
            {
                string key = string.Join(".", segments);
                paths[key] = new QuantityBuilderPath
                {
                    Segments = segments.ToArray(),
                    UnitExpression = $"{targetUnit.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)}.{key}"
                };
                return;
            }

            if (depth >= 8 || currentType is not INamedTypeSymbol namedType || !visitedTypes.Add(currentType))
            {
                return;
            }

            foreach (IPropertySymbol property in GetProperties(namedType, isStatic: false))
            {
                segments.Add(property.Name);
                AddPaths(targetUnit, property.Type, segments, visitedTypes, paths, depth + 1);
                segments.RemoveAt(segments.Count - 1);
            }

            visitedTypes.Remove(currentType);
        }

        private static bool CanResolvePath(ITypeSymbol startType, IReadOnlyList<string> segments, INamedTypeSymbol targetUnit)
        {
            return CanResolvePathInternal(startType, segments, targetUnit, 0);

            static bool CanResolvePathInternal(ITypeSymbol currentType, IReadOnlyList<string> segments, INamedTypeSymbol targetUnit, int index)
            {
                if (index == segments.Count)
                {
                    return SymbolEqualityComparer.Default.Equals(currentType, targetUnit);
                }

                if (currentType is ITypeParameterSymbol typeParameter)
                {
                    foreach (ITypeSymbol constraint in typeParameter.ConstraintTypes)
                    {
                        if (CanResolvePathInternal(constraint, segments, targetUnit, index))
                        {
                            return true;
                        }
                    }

                    return false;
                }

                if (currentType is not INamedTypeSymbol namedType)
                {
                    return false;
                }

                string segment = segments[index];
                IPropertySymbol? property = GetProperties(namedType, isStatic: true)
                    .FirstOrDefault(p => p.Name == segment)
                    ?? GetProperties(namedType, isStatic: false).FirstOrDefault(p => p.Name == segment);
                if (property is null)
                {
                    return false;
                }

                return CanResolvePathInternal(property.Type, segments, targetUnit, index + 1);
            }
        }

        private static IEnumerable<IPropertySymbol> GetProperties(INamedTypeSymbol type, bool isStatic)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            for (INamedTypeSymbol? current = type; current is not null; current = current.BaseType)
            {
                foreach (IPropertySymbol property in current.GetMembers().OfType<IPropertySymbol>())
                {
                    if (property.IsStatic == isStatic && property.DeclaredAccessibility == Accessibility.Public && !property.IsIndexer && seen.Add(property.Name))
                    {
                        yield return property;
                    }
                }
            }

            foreach (INamedTypeSymbol interfaceType in type.AllInterfaces)
            {
                foreach (IPropertySymbol property in interfaceType.GetMembers().OfType<IPropertySymbol>())
                {
                    if (property.IsStatic == isStatic && property.DeclaredAccessibility == Accessibility.Public && !property.IsIndexer && seen.Add(property.Name))
                    {
                        yield return property;
                    }
                }
            }
        }
    }
}
