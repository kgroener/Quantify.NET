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
        }

        private static void ExecuteBuilders(ImmutableArray<QuantityToGenerate?> quantities, SourceProductionContext spc)
        {
            string? source = Sources.GetQuantityBuilderExtensionsSource([.. quantities.Where(static q => q?.BuilderPaths.Length > 0).Select(static q => q!)]);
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

            INamedTypeSymbol[] interfaceSymbols =
            [
                .. symbol.AllInterfaces
                    .Where(i => i.ConstructedFrom.HasFullyQualifiedMetadataName("Quantify.NET.Quantities.Base.Contracts.IQuantity`5")),
            ];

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
                if (property.Name is "BaseUnit" or "SIBaseUnit")
                {
                    continue;
                }

                bool isRootMetricPrefix = SymbolEqualityComparer.Default.Equals(property.ContainingType, unitSymbol)
                    && Sources.MetricPrefixes.Contains(property.Name);
                if (isRootMetricPrefix)
                {
                    continue;
                }

                AddPaths(unitSymbol, property.Type, [property.Name], new HashSet<ITypeSymbol>(SymbolEqualityComparer.Default), paths, 0);
            }

            string? canonicalPath = AddCanonicalPath(unitSymbol, paths);
            ExpandPrefixedDenominatorPaths(unitSymbol, paths, canonicalPath);
            FilterInvalidBuilderPaths(paths);

            foreach (QuantityBuilderPath path in paths.Values)
            {
                bool isPrefixablePath = path.Segments.Length > 0 && IsPrefixableRoot(unitSymbol, path.Segments[0]);
                if (isPrefixablePath)
                {
                    path.PrefixedUnitExpressionFormat = $"{unitSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)}.{{0}}.{string.Join(".", path.Segments)}";
                }
            }

            return [.. paths.Values.OrderBy(static p => string.Join(".", p.Segments), StringComparer.Ordinal)];
        }

        private static string? AddCanonicalPath(INamedTypeSymbol unitSymbol, Dictionary<string, QuantityBuilderPath> paths)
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

                if (segments.Count > 0)
                {
                    IPropertySymbol? rootProperty = FindPropertyByName(unitSymbol, segments[0]);
                    if (rootProperty is not null && rootProperty.Type is INamedTypeSymbol namedRootType && namedRootType.TypeKind == TypeKind.Interface)
                    {
                        continue;
                    }
                }

                if (segments.Any(static s => ContainsContractLikeMarker(s, allowBase: true)))
                {
                    continue;
                }

                if (segments.Count == 0)
                {
                    continue;
                }

                string key = string.Join(".", segments);
                paths[key] = new QuantityBuilderPath
                {
                    Segments = [.. segments],
                    UnitExpression = $"{unitSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)}.{key}"
                };
                return key;
            }

            return null;
        }

        private static void ExpandPrefixedDenominatorPaths(
            INamedTypeSymbol unitSymbol,
            Dictionary<string, QuantityBuilderPath> paths,
            string? canonicalPath)
        {
            if (canonicalPath is null ||
                !paths.TryGetValue(canonicalPath, out QuantityBuilderPath? path) ||
                path.Segments.Length != 4 ||
                !string.Equals(path.Segments[1], "Per", StringComparison.Ordinal) ||
                !string.Equals(path.Segments[2], "Second", StringComparison.Ordinal) ||
                !string.Equals(path.Segments[3], "Squared", StringComparison.Ordinal))
            {
                return;
            }

            foreach (string prefix in Sources.MetricPrefixes.Where(IsSupportedCompositePrefix))
            {
                string[] prefixedSegments = [path.Segments[0], path.Segments[1], prefix, path.Segments[2], path.Segments[3]];
                string newKey = string.Join(".", prefixedSegments);
                if (!paths.ContainsKey(newKey))
                {
                    paths[newKey] = new QuantityBuilderPath
                    {
                        Segments = prefixedSegments,
                        UnitExpression = $"{unitSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)}.{newKey}"
                    };
                }
            }
        }

        private static bool IsSupportedCompositePrefix(string prefix)
        {
            return prefix is not ("Quetta" or "Ronna" or "Ronto" or "Quecto");
        }

        private static bool TryGetMemberPath(ExpressionSyntax expression, List<string> segments)
        {
            switch (expression)
            {
                case IdentifierNameSyntax identifier:
                    if (ContainsContractLikeMarker(identifier.Identifier.ValueText, allowBase: true))
                    {
                        return false;
                    }

                    segments.Add(identifier.Identifier.ValueText);
                    return true;
                case MemberAccessExpressionSyntax memberAccess when TryGetMemberPath(memberAccess.Expression, segments):
                    if (ContainsContractLikeMarker(memberAccess.Name.Identifier.ValueText, allowBase: true))
                    {
                        return false;
                    }

                    segments.Add(memberAccess.Name.Identifier.ValueText);
                    return true;
                default:
                    return false;
            }
        }

        private static bool IsInterfaceContractSegment(string segment)
        {
            return ContainsContractLikeMarker(segment, allowBase: true);
        }

        private static bool IsPrefixableRoot(INamedTypeSymbol unitSymbol, string rootName)
        {
            IPropertySymbol? property = FindPropertyByName(unitSymbol, rootName);
            if (property is null)
            {
                return false;
            }

            return property.HasAttributeWithFullyQualifiedMetadataName("Quantify.NET.Attributes.PrefixableAttribute") ||
                IsPrefixBuilderType(property.Type);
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
            if (currentType is ITypeParameterSymbol)
            {
                return;
            }

            if (currentType is INamedTypeSymbol namedCurrentType && namedCurrentType.TypeKind == TypeKind.Interface)
            {
                return;
            }

            if (SymbolEqualityComparer.Default.Equals(currentType, targetUnit))
            {
                string key = string.Join(".", segments);
                paths[key] = new QuantityBuilderPath
                {
                    Segments = [.. segments],
                    UnitExpression = $"{targetUnit.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)}.{key}"
                };
                return;
            }

            if (depth >= 8 || currentType is not INamedTypeSymbol namedType || namedType.TypeKind == TypeKind.Interface || !visitedTypes.Add(currentType))
            {
                return;
            }

            foreach (IPropertySymbol property in GetProperties(namedType, isStatic: false))
            {
                if (IsNonConcreteBuilderType(property.Type))
                {
                    continue;
                }

                segments.Add(property.Name);
                AddPaths(targetUnit, property.Type, segments, visitedTypes, paths, depth + 1);
                segments.RemoveAt(segments.Count - 1);
            }

            visitedTypes.Remove(currentType);
        }

        private static void FilterInvalidBuilderPaths(Dictionary<string, QuantityBuilderPath> paths)
        {
            foreach (string key in paths.Keys.ToArray())
            {
                QuantityBuilderPath path = paths[key];
                bool invalid = path.Segments.Any(static s => IsHelperRootSegment(s) || ContainsContractLikeMarker(s, allowBase: true));
                if (invalid)
                {
                    paths.Remove(key);
                }
            }
        }

        private static bool IsHelperRootSegment(string segment)
        {
            return !string.IsNullOrEmpty(segment) &&
                (segment.Contains("Builder", StringComparison.Ordinal) ||
                 segment.Contains("Composite", StringComparison.Ordinal) ||
                 segment.Contains("Prefixable", StringComparison.Ordinal) ||
                 segment.Contains("Prefixed", StringComparison.Ordinal) ||
                 segment.Contains("Intermediate", StringComparison.Ordinal) ||
                 segment.Contains("IPrefix", StringComparison.Ordinal) ||
                 segment.Contains("IBase", StringComparison.Ordinal) ||
                 segment.Contains("UnitBuilder", StringComparison.Ordinal));
        }

        private static bool IsNonConcreteBuilderType(ITypeSymbol type)
        {
            if (type is ITypeParameterSymbol typeParameter)
            {
                if ((typeParameter.Name is "TCompositeBuilder" or "TBuilder" or "TUnitBuilder") &&
                    typeParameter.ContainingType is INamedTypeSymbol containingType &&
                    !ContainsContractLikeMarker(containingType.Name, allowBase: true) &&
                    !IsHelperTypeDisplayName(containingType.Name))
                {
                    return false;
                }

                if (ContainsContractLikeMarker(typeParameter.Name, allowBase: true))
                {
                    return true;
                }

                foreach (ITypeSymbol constraintType in typeParameter.ConstraintTypes)
                {
                    if (IsNonConcreteBuilderType(constraintType))
                    {
                        return true;
                    }
                }

                return false;
            }

            if (type.TypeKind == TypeKind.Error)
            {
                return true;
            }

            if (type is IAliasSymbol aliasSymbol)
            {
                if (IsHelperTypeDisplayName(aliasSymbol.Name) ||
                    (aliasSymbol.Target is ITypeSymbol aliasTarget && IsNonConcreteBuilderType(aliasTarget)))
                {
                    return true;
                }
            }

            if (type is INamedTypeSymbol namedType)
            {
                if (namedType.TypeKind == TypeKind.Interface)
                {
                    return true;
                }

                string displayName = type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
                string name = namedType.Name;

                if (name is "Per" or "Squared" or "Cubed")
                {
                    return false;
                }

                if (ContainsContractLikeMarker(displayName, allowBase: true) ||
                    ContainsContractLikeMarker(name, allowBase: true) ||
                    IsHelperTypeDisplayName(displayName) ||
                    IsHelperTypeDisplayName(name))
                {
                    return true;
                }

                foreach (ITypeSymbol typeArgument in namedType.TypeArguments)
                {
                    if (IsNonConcreteBuilderType(typeArgument))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static bool IsHelperTypeDisplayName(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            return value.Contains("IPrefixableBase", StringComparison.Ordinal) ||
                   value.Contains("IPrefixable", StringComparison.Ordinal) ||
                   value.Contains("IPrefixed", StringComparison.Ordinal) ||
                   value.Contains("IBase", StringComparison.Ordinal) ||
                   value.Contains("PrefixableUnit", StringComparison.Ordinal) ||
                   value.Contains("PrefixableBase", StringComparison.Ordinal) ||
                   value.Contains("ICompositeUnitBuilder", StringComparison.Ordinal) ||
                   value.Contains("IPrefixBuilder", StringComparison.Ordinal) ||
                   value.Contains("TPrefixable", StringComparison.Ordinal) ||
                   value.Contains("TPrefixed", StringComparison.Ordinal) ||
                   value.Contains("PerCompositeBuilder", StringComparison.Ordinal) ||
                   value.Contains("CompositeUnitBuilder", StringComparison.Ordinal) ||
                   value.Contains("CompositeBuilder", StringComparison.Ordinal) ||
                   value.Contains("SquaredUnitBuilder", StringComparison.Ordinal) ||
                   value.Contains("CubedUnitBuilder", StringComparison.Ordinal) ||
                   value.Contains("IntermediateComposedUnit", StringComparison.Ordinal) ||
                   (value.Contains("Builder", StringComparison.Ordinal) &&
                    (value.Contains("Prefixable", StringComparison.Ordinal) ||
                     value.Contains("Prefixed", StringComparison.Ordinal) ||
                     value.Contains("Intermediate", StringComparison.Ordinal) ||
                     value.Contains("Composite", StringComparison.Ordinal) ||
                     value.Contains("Base", StringComparison.Ordinal) ||
                     value.Contains("Squared", StringComparison.Ordinal) ||
                     value.Contains("Cubed", StringComparison.Ordinal)));
        }

        private static bool ContainsContractLikeMarker(string value, bool allowBase)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            if (value is "Per" or "Squared" or "Cubed")
            {
                return false;
            }

            bool isCompositeBuilderMarker = value.Contains("Composite", StringComparison.Ordinal) &&
                value.Contains("Builder", StringComparison.Ordinal) &&
                !value.Contains(".Composition.", StringComparison.Ordinal);

            bool isSquaredOrCubedBuilderHelperMarker = value.Contains("Builder", StringComparison.Ordinal) &&
                (value.Contains("Squared", StringComparison.Ordinal) ||
                 value.Contains("Cubed", StringComparison.Ordinal));

            bool isBuilderHelperMarker = value.Contains("Builder", StringComparison.Ordinal) &&
                (value.Contains("Composite", StringComparison.Ordinal) ||
                 value.Contains("Intermediate", StringComparison.Ordinal) ||
                 value.Contains("Prefixable", StringComparison.Ordinal) ||
                 value.Contains("Prefixed", StringComparison.Ordinal) ||
                 value.Contains("Base", StringComparison.Ordinal));

            if (value.Contains("IPrefix", StringComparison.Ordinal) ||
                value.Contains("IBase", StringComparison.Ordinal) ||
                value.Contains("IPrefixable", StringComparison.Ordinal) ||
                value.Contains("IPrefixed", StringComparison.Ordinal) ||
                value.Contains("TPrefixable", StringComparison.Ordinal) ||
                value.Contains("TPrefixed", StringComparison.Ordinal) ||
                value.Contains("Prefixable", StringComparison.Ordinal) ||
                value.Contains("Prefixed", StringComparison.Ordinal) ||
                value.Contains("UnitBuilder", StringComparison.Ordinal) ||
                value.Contains("CompositeBuilder", StringComparison.Ordinal) ||
                value.Contains("CompositeUnitBuilder", StringComparison.Ordinal) ||
                value.Contains("PrefixedCompositeUnitBuilder", StringComparison.Ordinal) ||
                value.Contains("PrefixableUnit", StringComparison.Ordinal) ||
                value.Contains("IntermediateComposedUnit", StringComparison.Ordinal) ||
                value.Contains("PerCompositeBuilder", StringComparison.Ordinal) ||
                value.Contains("Contract", StringComparison.Ordinal) ||
                isCompositeBuilderMarker ||
                isSquaredOrCubedBuilderHelperMarker ||
                isBuilderHelperMarker)
            {
                return true;
            }

            if (allowBase && (value.Contains("Prefix", StringComparison.Ordinal) ||
                value.Contains("Base", StringComparison.Ordinal)))
            {
                return true;
            }

            return false;
        }

        private static IPropertySymbol? FindPropertyByName(INamedTypeSymbol type, string name)
        {
            for (INamedTypeSymbol? current = type; current is not null; current = current.BaseType)
            {
                foreach (IPropertySymbol property in current.GetMembers().OfType<IPropertySymbol>())
                {
                    if (property.ExplicitInterfaceImplementations.Length > 0)
                    {
                        continue;
                    }

                    if (string.Equals(property.Name, name, StringComparison.Ordinal))
                    {
                        return property;
                    }
                }
            }

            return null;
        }

        private static IEnumerable<IPropertySymbol> GetProperties(INamedTypeSymbol type, bool isStatic)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            for (INamedTypeSymbol? current = type; current is not null; current = current.BaseType)
            {
                foreach (IPropertySymbol property in current.GetMembers().OfType<IPropertySymbol>())
                {
                    if (property.ExplicitInterfaceImplementations.Length > 0)
                    {
                        continue;
                    }

                    if (property.ContainingType is not null && property.ContainingType.TypeKind == TypeKind.Interface)
                    {
                        continue;
                    }

                    if (property.ContainingType is not null &&
                        (property.ContainingType.Name.Contains("CompositeUnitBuilder", StringComparison.Ordinal) ||
                         property.ContainingType.Name.Contains("PerCompositeBuilder", StringComparison.Ordinal) ||
                         property.ContainingType.Name.Contains("PrefixedCompositeUnitBuilder", StringComparison.Ordinal) ||
                         property.ContainingType.Name.Contains("IntermediateComposedUnit", StringComparison.Ordinal) ||
                         property.ContainingType.Name.Contains("Prefixable", StringComparison.Ordinal) ||
                         property.ContainingType.Name.Contains("Prefixed", StringComparison.Ordinal) ||
                         property.ContainingType.Name.Contains("Builder", StringComparison.Ordinal) &&
                            property.ContainingType.Name.Contains("Composite", StringComparison.Ordinal)))
                    {
                        continue;
                    }

                    string propertyName = property.Name;
                    string propertyTypeDisplay = property.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
                    if (IsHelperTypeDisplayName(propertyTypeDisplay) ||
                        IsHelperTypeDisplayName(property.Type.Name))
                    {
                        continue;
                    }

                    if (property.IsStatic == isStatic && property.DeclaredAccessibility == Accessibility.Public && !property.IsIndexer && seen.Add(property.Name))
                    {
                        yield return property;
                    }
                }
            }
        }
    }
}
