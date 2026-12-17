using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Quantify.NET.SourceGenerator.Models;
using Quantify.NET.SourceGenerator.Source;

namespace Quantify.NET.SourceGenerator
{
    [Generator(LanguageNames.CSharp)]
    public class QuantityGenerator : IIncrementalGenerator
    {
        private const string PrefixableAttributeMetadataName = "Quantify.NET.Attributes.PrefixableAttribute";
        private const string GeneratedUnitAttributeMetadataName = "Quantify.NET.Attributes.GeneratedUnitAttribute";
        private const string UnitContainerAttributeMetadataName = "Quantify.NET.Attributes.UnitContainerAttribute";
        private const string NonCompositeUnitAttributeMetadataName = "Quantify.NET.Attributes.NonCompositeUnitAttribute";
        private const string GeneratedCompositeUnitBuilderName = "CompositeUnitBuilder";
        private const string PrefixableUnitMetadataName = "Quantify.NET.Quantities.Units.Base.Composition.PrefixableUnit`3";
        private const string PrefixedCompositeUnitBuilderMetadataName = "Quantify.NET.Quantities.Units.Base.Composition.PrefixedCompositeUnitBuilder`1";
        private const string UnitInterfaceMetadataName = "Quantify.NET.Quantities.Units.Base.Contracts.IUnit";
        private const int MaxBuilderPathLength = 8;

        private static readonly string[] PrefixBuilderTypeMetadataNames =
        [
            PrefixedCompositeUnitBuilderMetadataName,
            "Quantify.NET.Quantities.Units.Base.Composition.Contracts.IPrefixBuilder`2",
            "Quantify.NET.Quantities.Units.Base.Composition.Contracts.IPrefixedUnitBuilder`2",
        ];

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

            source = Sources.GetQuantityListSource([.. quantities.Where(static q => q?.GenericQuantityType is not null).Select(static q => q!)]);
            if (source is not null)
            {
                spc.AddSource("QuantityList.g.cs", SourceText.From(source, Encoding.UTF8));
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
            ITypeSymbol deltaUnitSymbol = typeArguments[4];
            var unitNamespace = unitSymbol.GetFullNamespace();

            // The delta unit is normally provided by the delta unit type itself (TDeltaUnit : IDeltaUnit<TDeltaUnit, TUnit>).
            // When the quantity unit provides it instead (TUnit : IDeltaUnit<TDeltaUnit, TUnit>), e.g. PressureUnit<TReference>,
            // AsDelta<TDeltaUnit>() cannot be used and the unit's CreateFrom is called directly.
            var isDeltaUnitProvidedByUnit = !SymbolEqualityComparer.Default.Equals(unitSymbol, deltaUnitSymbol) &&
                unitSymbol.AllInterfaces.Any(i =>
                    i.ConstructedFrom.HasFullyQualifiedMetadataName("Quantify.NET.Quantities.Units.Base.Composition.Contracts.IDeltaUnit`2") &&
                    SymbolEqualityComparer.Default.Equals(i.TypeArguments[0], deltaUnitSymbol) &&
                    SymbolEqualityComparer.Default.Equals(i.TypeArguments[1], unitSymbol));
            var unitName = unitSymbol.Name;

            var declaration = symbol.IsGenericType
                ? $"{name}<{string.Join(", ", symbol.TypeParameters.Select(t => t.Name))}>"
                : name;

            var selfSymbol = typeArguments[0];
            var valueSymbol = typeArguments[1];
            var selfDisplayString = selfSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
            var isValueTypeParameter = valueSymbol is ITypeParameterSymbol;
            var otherSelf = isValueTypeParameter
                ? GetDisplayStringWithReplacedTypeArgument(selfSymbol, valueSymbol, "TOther")
                : $"{selfDisplayString}<TOther>";
            var includeGenericQuantityMethods = isValueTypeParameter &&
                selfSymbol is INamedTypeSymbol { TypeArguments.Length: 1 };

            var typeConstraints = string.Join(" ", symbol.TypeParameters
                .Select(t => $"where {t.Name} : {(t.HasValueTypeConstraint ? "struct, " : "")}{(t.HasReferenceTypeConstraint ? "class, " : "")}{string.Join(", ", t.ConstraintTypes)}"));

            var valueDisplayString = valueSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

            // Only quantities that are their own delta (no reference point, unlike e.g. temperature or gauge pressure) scale linearly with a ratio
            var isLinear = SymbolEqualityComparer.Default.Equals(typeArguments[3], selfSymbol);

            // Double based quantities accept the non-generic Ratio, which Ratio<double> implicitly converts to
            var ratioType = !isValueTypeParameter && valueSymbol.SpecialType == SpecialType.System_Double
                ? "global::Quantify.NET.Quantities.Ratio"
                : $"global::Quantify.NET.Quantities.Ratio<{valueDisplayString}>";

            var quantity = new QuantityToGenerate
            {
                Name = name,
                Declaration = declaration,
                HintName = symbol.IsGenericType ? $"{name}`{symbol.Arity}" : name,
                Namespace = namespaceValue,
                TSelf = selfDisplayString,
                TValue = valueDisplayString,
                TOtherSelf = otherSelf,
                IncludeGenericQuantityMethods = includeGenericQuantityMethods,
                TUnit = unitSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
                TDelta = typeArguments[3].ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
                TDeltaUnit = deltaUnitSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
                IsDeltaUnitProvidedByUnit = isDeltaUnitProvidedByUnit,
                IsLinear = isLinear,
                TRatio = ratioType,
                TValueConstraints = typeConstraints,
                UnitNamespace = unitNamespace,
                UnitName = unitName,
                ParsePriority = GetParsePriority(symbol)
            };

            if (symbol.IsGenericType && symbol.Arity == 1)
            {
                // The builder extensions use TValue as type parameter, independent of the name used by the quantity (e.g. Ratio<T>)
                quantity.GenericQuantityType = GetDisplayStringWithReplacedTypeArgument(symbol, symbol.TypeParameters[0], "TValue");
                quantity.NonGenericQuantityType = symbol.ContainingNamespace.GetTypeMembers(name, 0)
                    .FirstOrDefault()
                    ?.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
                quantity.BuilderPaths = GetBuilderPaths(semanticModel.Compilation, unitSymbol);
            }

            return quantity;
        }

        private static int GetParsePriority(INamedTypeSymbol symbol)
        {
            var attribute = symbol.GetAttributes()
                .FirstOrDefault(a => a.AttributeClass?.HasFullyQualifiedMetadataName("Quantify.NET.Attributes.GeneratedQuantityAttribute") == true);

            return attribute?.NamedArguments.FirstOrDefault(n => n.Key == "ParsePriority").Value.Value is int priority
                ? priority
                : 0;
        }

        /// <summary>
        /// Returns the fully qualified display string of <paramref name="type"/> in which every type argument equal to
        /// <paramref name="typeArgument"/> is replaced by <paramref name="replacement"/> (e.g. <c>Pressure&lt;T, TReference&gt;</c>
        /// becomes <c>Pressure&lt;TOther, TReference&gt;</c>). Namespaces and type names are left untouched.
        /// </summary>
        private static string GetDisplayStringWithReplacedTypeArgument(ITypeSymbol type, ITypeSymbol typeArgument, string replacement)
        {
            if (SymbolEqualityComparer.Default.Equals(type, typeArgument))
            {
                return replacement;
            }

            if (type is not INamedTypeSymbol namedType || !ContainsTypeArgument(namedType, typeArgument))
            {
                return type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
            }

            string prefix = namedType.ContainingType is not null
                ? $"{GetDisplayStringWithReplacedTypeArgument(namedType.ContainingType, typeArgument, replacement)}."
                : namedType.ContainingNamespace is null || namedType.ContainingNamespace.IsGlobalNamespace
                    ? "global::"
                    : $"{namedType.ContainingNamespace.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)}.";

            string typeArguments = namedType.TypeArguments.Length > 0
                ? $"<{string.Join(", ", namedType.TypeArguments.Select(t => GetDisplayStringWithReplacedTypeArgument(t, typeArgument, replacement)))}>"
                : string.Empty;

            return $"{prefix}{namedType.Name}{typeArguments}";
        }

        private static bool ContainsTypeArgument(INamedTypeSymbol type, ITypeSymbol typeArgument)
        {
            foreach (ITypeSymbol argument in type.TypeArguments)
            {
                if (SymbolEqualityComparer.Default.Equals(argument, typeArgument) ||
                    (argument is INamedTypeSymbol namedArgument && ContainsTypeArgument(namedArgument, typeArgument)))
                {
                    return true;
                }
            }

            return type.ContainingType is not null && ContainsTypeArgument(type.ContainingType, typeArgument);
        }

        private static QuantityBuilderPath[] GetBuilderPaths(Compilation compilation, INamedTypeSymbol unitSymbol)
        {
            var paths = new Dictionary<string, QuantityBuilderPath>(StringComparer.Ordinal);
            foreach (IPropertySymbol property in GetPublicProperties(unitSymbol, isStatic: true))
            {
                if (property.Name is "BaseUnit" or "SIBaseUnit")
                {
                    continue;
                }

                if (SymbolEqualityComparer.Default.Equals(property.Type, unitSymbol))
                {
                    AddPath(unitSymbol, paths, [property.Name]);
                }
                else if (property.Type is INamedTypeSymbol containerType &&
                         property.HasAttributeWithFullyQualifiedMetadataName(UnitContainerAttributeMetadataName))
                {
                    foreach (IPropertySymbol containedUnit in GetPublicProperties(containerType, isStatic: false))
                    {
                        if (SymbolEqualityComparer.Default.Equals(containedUnit.Type, unitSymbol))
                        {
                            AddPath(unitSymbol, paths, [property.Name, containedUnit.Name]);
                        }
                    }
                }
                else
                {
                    AddBuilderPropertyPaths(unitSymbol, property.Type, [property.Name], new HashSet<ITypeSymbol>(SymbolEqualityComparer.Default), paths);
                }
            }

            // Builders emitted by the UnitGenerator are not visible here; the SIBaseUnit and BaseUnit initializers provide their paths
            // (e.g. Kilo.Gram.Meter.Per.Second and Newton.Second for impulse).
            foreach (string canonicalPropertyName in new[] { "SIBaseUnit", "BaseUnit" })
            {
                string? canonicalPath = AddCanonicalPath(unitSymbol, paths, canonicalPropertyName);
                ExpandPrefixedDenominatorPaths(compilation, unitSymbol, paths, canonicalPath);
            }

            bool hasPrefixedUnitsLookup = DerivesFromPrefixableUnit(unitSymbol);
            foreach (QuantityBuilderPath path in paths.Values)
            {
                bool isPrefixablePath = path.Segments.Length > 0 && IsPrefixableRoot(compilation, unitSymbol, path.Segments[0]);
                if (isPrefixablePath)
                {
                    path.PrefixedUnitExpressionFormat = $"{unitSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)}.{{0}}.{string.Join(".", path.Segments)}";
                    if (hasPrefixedUnitsLookup)
                    {
                        path.PrefixedUnitLookupExpression = $"{unitSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)}.GetPrefixedUnits(_prefix).{string.Join(".", path.Segments)}";
                    }
                }
            }

            return [.. paths.Values.OrderBy(static p => string.Join(".", p.Segments), StringComparer.Ordinal)];
        }

        /// <summary>
        /// Follows the public instance properties of a resolvable builder (e.g. <c>AreaUnit.Foot</c>, a
        /// <c>SquaredUnitBuilder&lt;LengthUnit, AreaUnit&gt;</c>) and adds every chain that ends in <paramref name="unitSymbol"/>
        /// (e.g. <c>Foot.Squared</c>). The traversal is bounded by <see cref="MaxBuilderPathLength"/> and skips types already on the current chain.
        /// </summary>
        private static void AddBuilderPropertyPaths(
            INamedTypeSymbol unitSymbol,
            ITypeSymbol builderType,
            List<string> segments,
            HashSet<ITypeSymbol> visitedTypes,
            Dictionary<string, QuantityBuilderPath> paths)
        {
            if (segments.Count >= MaxBuilderPathLength ||
                builderType is not INamedTypeSymbol namedBuilderType)
            {
                return;
            }

            if (TryGetGeneratedCompositeUnitBuilder(namedBuilderType, out INamedTypeSymbol ownerUnit, out ITypeSymbol compositeUnit))
            {
                // Only expand the final step (e.g. Newton -> Second, Hour, ... for impulse). Expanding intermediate generated builders
                // (e.g. Gram -> Meter -> Per -> Second) multiplies the unit counts of every dimension and explodes the generated source;
                // those chains are covered by the canonical SIBaseUnit/BaseUnit paths instead.
                if (SymbolEqualityComparer.Default.Equals(compositeUnit, unitSymbol))
                {
                    foreach (string unitName in GetComposableUnitNames(ownerUnit))
                    {
                        AddBuilderSegmentPaths(unitSymbol, unitName, compositeUnit, segments, visitedTypes, paths);
                    }
                }

                return;
            }

            if (!IsTraversableBuilderType(unitSymbol, namedBuilderType) ||
                !visitedTypes.Add(namedBuilderType))
            {
                return;
            }

            foreach (IPropertySymbol property in GetPublicProperties(namedBuilderType, isStatic: false))
            {
                AddBuilderSegmentPaths(unitSymbol, property.Name, property.Type, segments, visitedTypes, paths);
            }

            visitedTypes.Remove(namedBuilderType);
        }

        private static void AddBuilderSegmentPaths(
            INamedTypeSymbol unitSymbol,
            string segment,
            ITypeSymbol segmentType,
            List<string> segments,
            HashSet<ITypeSymbol> visitedTypes,
            Dictionary<string, QuantityBuilderPath> paths)
        {
            segments.Add(segment);
            if (SymbolEqualityComparer.Default.Equals(segmentType, unitSymbol))
            {
                AddPath(unitSymbol, paths, [.. segments]);
            }
            else
            {
                AddBuilderPropertyPaths(unitSymbol, segmentType, segments, visitedTypes, paths);
            }

            segments.RemoveAt(segments.Count - 1);
        }

        /// <summary>
        /// Recognizes the nested <c>CompositeUnitBuilder&lt;..., TCompositeUnit&gt;</c> types the UnitGenerator emits for a [GeneratedUnit]
        /// (e.g. <c>TimeUnit.CompositeUnitBuilder&lt;ForceUnit, ImpulseUnit&gt;</c>). They are not visible to this generator (error types),
        /// but by contract expose a <c>TCompositeUnit</c> property for every composable unit of the owning unit (see <see cref="GetComposableUnitNames"/>).
        /// </summary>
        private static bool TryGetGeneratedCompositeUnitBuilder(
            INamedTypeSymbol type,
            out INamedTypeSymbol ownerUnit,
            out ITypeSymbol compositeUnit)
        {
            if (type.TypeKind == TypeKind.Error &&
                type.Name == GeneratedCompositeUnitBuilderName &&
                type.TypeArguments.Length >= 2 &&
                type.ContainingType is { } containingType &&
                containingType.HasAttributeWithFullyQualifiedMetadataName(GeneratedUnitAttributeMetadataName))
            {
                ownerUnit = containingType;
                compositeUnit = type.TypeArguments[type.TypeArguments.Length - 1];
                return true;
            }

            ownerUnit = null!;
            compositeUnit = null!;
            return false;
        }

        /// <summary>
        /// The units the UnitGenerator exposes on the composite builders of a unit (<c>IBase{Unit}s</c>): its directly declared
        /// static unit properties, excluding <c>BaseUnit</c>/<c>SIBaseUnit</c>, [NonCompositeUnit] units and unit containers.
        /// </summary>
        private static IEnumerable<string> GetComposableUnitNames(INamedTypeSymbol ownerUnit)
        {
            foreach (ISymbol member in ownerUnit.GetMembers())
            {
                if (member is IPropertySymbol { IsStatic: true } property &&
                    SymbolEqualityComparer.Default.Equals(property.ContainingType, ownerUnit) &&
                    !property.Name.EndsWith("BaseUnit", StringComparison.Ordinal) &&
                    property.Type.HasOrInheritsFromType(ownerUnit) &&
                    !property.HasAttributeWithFullyQualifiedMetadataName(NonCompositeUnitAttributeMetadataName))
                {
                    yield return property.Name;
                }
            }
        }

        /// <summary>
        /// A builder is a fully resolved class of the unit's own assembly that is neither a unit (units end a chain)
        /// nor a metric prefix builder (prefixes are applied through <see cref="QuantityBuilderPath.PrefixedUnitExpressionFormat"/>).
        /// Interfaces, type parameters and types emitted by other generators (error types) are not traversed.
        /// </summary>
        private static bool IsTraversableBuilderType(INamedTypeSymbol unitSymbol, INamedTypeSymbol type)
        {
            return type.TypeKind == TypeKind.Class &&
                SymbolEqualityComparer.Default.Equals(type.ContainingAssembly, unitSymbol.ContainingAssembly) &&
                !type.AllInterfaces.Any(static i => i.HasFullyQualifiedMetadataName(UnitInterfaceMetadataName)) &&
                !IsPrefixBuilderType(type);
        }

        private static string? AddCanonicalPath(INamedTypeSymbol unitSymbol, Dictionary<string, QuantityBuilderPath> paths, string propertyName)
        {
            foreach (IPropertySymbol canonicalUnit in unitSymbol.GetMembers(propertyName).OfType<IPropertySymbol>())
            {
                foreach (SyntaxReference syntaxReference in canonicalUnit.DeclaringSyntaxReferences)
                {
                    if (syntaxReference.GetSyntax() is not PropertyDeclarationSyntax declaration)
                    {
                        continue;
                    }

                    ExpressionSyntax? expression = declaration.Initializer?.Value ?? declaration.ExpressionBody?.Expression;
                    var segments = new List<string>();
                    if (expression is null || !TryGetMemberPath(expression, segments))
                    {
                        continue;
                    }

                    if (segments.Count > 1 && Sources.MetricPrefixes.Contains(segments[0]))
                    {
                        segments.RemoveAt(0);
                    }

                    // Only accept the path if it actually navigates (through public properties) to the unit itself.
                    if (!IsPathToUnit(unitSymbol, segments))
                    {
                        continue;
                    }

                    return AddPath(unitSymbol, paths, [.. segments]);
                }
            }

            return null;
        }

        /// <summary>
        /// For canonical paths shaped like <c>X.Per.Y.Z</c> (e.g. <c>Meter.Per.Second.Squared</c>, <c>Meter.Per.Second.Cubed</c>
        /// or <c>Gram.Per.Meter.Second</c>), adds a path for every metric prefix applied to the denominator
        /// (e.g. <c>Meter.Per.Milli.Second.Squared</c>) when the denominator unit <c>Y</c> is prefixable.
        /// </summary>
        private static void ExpandPrefixedDenominatorPaths(
            Compilation compilation,
            INamedTypeSymbol unitSymbol,
            Dictionary<string, QuantityBuilderPath> paths,
            string? canonicalPath)
        {
            if (canonicalPath is null ||
                !paths.TryGetValue(canonicalPath, out QuantityBuilderPath? path) ||
                path.Segments.Length != 4 ||
                !string.Equals(path.Segments[1], "Per", StringComparison.Ordinal) ||
                !IsPrefixableDenominator(unitSymbol, path.Segments[0], path.Segments[2]))
            {
                return;
            }

            // The 'Per' builders derive from PrefixedCompositeUnitBuilder, so the prefixes it exposes are the supported ones.
            INamedTypeSymbol? prefixedCompositeUnitBuilder = compilation.GetTypeByMetadataName(PrefixedCompositeUnitBuilderMetadataName);
            if (prefixedCompositeUnitBuilder is null)
            {
                return;
            }

            foreach (string prefix in Sources.MetricPrefixes)
            {
                if (FindPublicProperty(prefixedCompositeUnitBuilder, prefix) is null)
                {
                    continue;
                }

                string[] prefixedSegments = [path.Segments[0], path.Segments[1], prefix, path.Segments[2], path.Segments[3]];
                if (!paths.ContainsKey(string.Join(".", prefixedSegments)))
                {
                    AddPath(unitSymbol, paths, prefixedSegments);
                }
            }
        }

        private static bool IsPrefixableDenominator(INamedTypeSymbol unitSymbol, string numerator, string denominator)
        {
            ITypeSymbol? numeratorType = FindPublicProperty(unitSymbol, numerator)?.Type;
            ITypeSymbol? perType = numeratorType is null ? null : FindPublicProperty(numeratorType, "Per")?.Type;
            if (perType is null)
            {
                return false;
            }

            // Generated denominator builders are not visible to this generator, but always derive from PrefixedCompositeUnitBuilder.
            if (perType.TypeKind != TypeKind.Error && !IsPrefixBuilderType(perType))
            {
                return false;
            }

            // After a prefix, only the [Prefixable] units of the denominator unit type (the builder's containing type) are available.
            INamedTypeSymbol? denominatorUnitType = perType.ContainingType;
            IPropertySymbol? denominatorUnit = denominatorUnitType is null ? null : FindPublicProperty(denominatorUnitType, denominator);
            return denominatorUnit is not null &&
                denominatorUnit.HasAttributeWithFullyQualifiedMetadataName(PrefixableAttributeMetadataName);
        }

        private static string AddPath(INamedTypeSymbol unitSymbol, Dictionary<string, QuantityBuilderPath> paths, string[] segments)
        {
            string key = string.Join(".", segments);
            paths[key] = new QuantityBuilderPath
            {
                Segments = segments,
                UnitExpression = $"{unitSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)}.{key}"
            };
            return key;
        }

        /// <summary>
        /// Returns <see langword="false"/> when the member path provably does not navigate to <paramref name="unitSymbol"/>.
        /// Types emitted by other source generators (e.g. the nested <c>CompositeUnitBuilder</c> types of generated units)
        /// are not visible to this generator; resolution stops there and the remainder of the path is trusted.
        /// </summary>
        private static bool IsPathToUnit(INamedTypeSymbol unitSymbol, IReadOnlyList<string> segments)
        {
            if (segments.Count == 0)
            {
                return false;
            }

            ITypeSymbol currentType = unitSymbol;
            foreach (string segment in segments)
            {
                if (currentType.TypeKind == TypeKind.Error)
                {
                    return true;
                }

                IPropertySymbol? property = FindPublicProperty(currentType, segment);
                if (property is null)
                {
                    return false;
                }

                currentType = property.Type;
            }

            return currentType.TypeKind == TypeKind.Error || SymbolEqualityComparer.Default.Equals(currentType, unitSymbol);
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

        /// <summary>
        /// Determines whether <c>Unit.{Prefix}.{rootName}</c> exists, i.e. whether the type returned by the unit's static
        /// metric prefix properties (e.g. <c>Unit.Kilo</c>) exposes <paramref name="rootName"/>.
        /// </summary>
        private static bool IsPrefixableRoot(Compilation compilation, INamedTypeSymbol unitSymbol, string rootName)
        {
            IPropertySymbol? property = FindPublicProperty(unitSymbol, rootName);
            if (property is null)
            {
                return false;
            }

            if (property.HasAttributeWithFullyQualifiedMetadataName(PrefixableAttributeMetadataName))
            {
                return true;
            }

            var resolver = new PrefixableRootResolver(compilation, rootName);
            foreach (string prefix in Sources.MetricPrefixes)
            {
                if (FindPublicProperty(unitSymbol, prefix) is { IsStatic: true } prefixProperty)
                {
                    return resolver.IsExposedBy(prefixProperty.Type, referencedFrom: null);
                }
            }

            // The base type of a [GeneratedUnit] is emitted by the UnitGenerator (not visible here):
            // PrefixableUnit<TUnit, CompositeUnitBuilder, IPrefixable{TUnit}s<TUnit>>.
            return unitSymbol.HasAttributeWithFullyQualifiedMetadataName(GeneratedUnitAttributeMetadataName) &&
                resolver.IsExposedByGeneratedInterface(unitSymbol, Sources.GetPrefixableUnitsInterfaceName(unitSymbol.Name));
        }

        /// <summary>
        /// Resolves whether a root unit name is exposed by a "prefixable units" interface. Interfaces emitted by the
        /// UnitGenerator are not visible to this generator, so their content is derived from the UnitGenerator contract:
        /// <c>IPrefixableBase{Unit}s</c> holds the unit's [Prefixable] units and <c>IPrefixable{Unit}s</c> additionally
        /// holds whatever its source-declared partial declaration inherits.
        /// </summary>
        private sealed class PrefixableRootResolver(Compilation compilation, string rootName)
        {
            private readonly HashSet<ITypeSymbol> _visited = new(SymbolEqualityComparer.Default);

            public bool IsExposedBy(ITypeSymbol prefixableUnitsType, ITypeSymbol? referencedFrom)
            {
                if (!_visited.Add(prefixableUnitsType))
                {
                    return false;
                }

                if (prefixableUnitsType.TypeKind == TypeKind.Error)
                {
                    foreach (INamedTypeSymbol owner in GetCandidateOwners(prefixableUnitsType, referencedFrom))
                    {
                        if (IsExposedByGeneratedInterface(owner, prefixableUnitsType.Name))
                        {
                            return true;
                        }
                    }

                    return false;
                }

                if (FindPublicProperty(prefixableUnitsType, rootName) is not null)
                {
                    return true;
                }

                foreach (INamedTypeSymbol baseInterface in prefixableUnitsType.Interfaces)
                {
                    if (IsExposedBy(baseInterface, prefixableUnitsType))
                    {
                        return true;
                    }
                }

                return false;
            }

            public bool IsExposedByGeneratedInterface(INamedTypeSymbol owner, string interfaceName)
            {
                bool isPrefixableUnits = interfaceName == Sources.GetPrefixableUnitsInterfaceName(owner.Name);
                if (!isPrefixableUnits && interfaceName != Sources.GetPrefixableBaseUnitsInterfaceName(owner.Name))
                {
                    return false;
                }

                if (FindPublicProperty(owner, rootName) is { } property &&
                    property.HasAttributeWithFullyQualifiedMetadataName(PrefixableAttributeMetadataName))
                {
                    return true;
                }

                if (isPrefixableUnits)
                {
                    foreach (INamedTypeSymbol declaredPart in owner.GetTypeMembers(interfaceName))
                    {
                        if (declaredPart.TypeKind == TypeKind.Interface && IsExposedBy(declaredPart, referencedFrom: null))
                        {
                            return true;
                        }
                    }
                }

                return false;
            }

            /// <summary>
            /// An unresolved generated interface is either qualified (e.g. <c>MassUnit.IPrefixableBaseMassUnits&lt;...&gt;</c>, which keeps
            /// <c>MassUnit</c> as containing type) or referenced by its simple name through an enclosing type or a <c>using static</c> directive.
            /// </summary>
            private IEnumerable<INamedTypeSymbol> GetCandidateOwners(ITypeSymbol errorType, ITypeSymbol? referencedFrom)
            {
                if (errorType.ContainingType is { } containingType)
                {
                    yield return containingType;
                    yield break;
                }

                if (referencedFrom is null)
                {
                    yield break;
                }

                for (INamedTypeSymbol? enclosing = referencedFrom.ContainingType; enclosing is not null; enclosing = enclosing.ContainingType)
                {
                    yield return enclosing;
                }

                foreach (SyntaxReference reference in referencedFrom.DeclaringSyntaxReferences)
                {
                    SemanticModel? semanticModel = null;
                    foreach (SyntaxNode ancestor in reference.GetSyntax().Ancestors())
                    {
                        SyntaxList<UsingDirectiveSyntax> usings = ancestor switch
                        {
                            CompilationUnitSyntax compilationUnit => compilationUnit.Usings,
                            BaseNamespaceDeclarationSyntax namespaceDeclaration => namespaceDeclaration.Usings,
                            _ => default,
                        };

                        foreach (UsingDirectiveSyntax usingDirective in usings)
                        {
                            if (!usingDirective.StaticKeyword.IsKind(SyntaxKind.StaticKeyword))
                            {
                                continue;
                            }

                            semanticModel ??= compilation.GetSemanticModel(reference.SyntaxTree);
                            if (semanticModel.GetSymbolInfo(usingDirective.NamespaceOrType).Symbol is INamedTypeSymbol importedType)
                            {
                                yield return importedType;
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Whether the unit inherits <c>PrefixableUnit.GetPrefixedUnits</c>. The base type of a [GeneratedUnit] is emitted by the
        /// UnitGenerator (not visible here), but always is <c>PrefixableUnit&lt;...&gt;</c>.
        /// </summary>
        private static bool DerivesFromPrefixableUnit(INamedTypeSymbol unitSymbol)
        {
            if (unitSymbol.HasAttributeWithFullyQualifiedMetadataName(GeneratedUnitAttributeMetadataName))
            {
                return true;
            }

            for (INamedTypeSymbol? current = unitSymbol.BaseType; current is not null; current = current.BaseType)
            {
                if (current.OriginalDefinition.HasFullyQualifiedMetadataName(PrefixableUnitMetadataName))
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
                foreach (string metadataName in PrefixBuilderTypeMetadataNames)
                {
                    if (namedType.OriginalDefinition.HasFullyQualifiedMetadataName(metadataName))
                    {
                        return true;
                    }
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

        /// <summary>
        /// Finds a public, non-indexer property by name as accessible through <paramref name="type"/>:
        /// the class hierarchy for classes/records, or the interface and its base interfaces for interfaces.
        /// </summary>
        private static IPropertySymbol? FindPublicProperty(ITypeSymbol type, string name)
        {
            IEnumerable<ITypeSymbol> candidates = type.TypeKind == TypeKind.Interface
                ? [type, .. type.AllInterfaces]
                : EnumerateBaseTypes(type);

            foreach (ITypeSymbol candidate in candidates)
            {
                foreach (IPropertySymbol property in candidate.GetMembers(name).OfType<IPropertySymbol>())
                {
                    if (property.DeclaredAccessibility == Accessibility.Public && !property.IsIndexer)
                    {
                        return property;
                    }
                }
            }

            return null;
        }

        private static IEnumerable<ITypeSymbol> EnumerateBaseTypes(ITypeSymbol type)
        {
            for (ITypeSymbol? current = type; current is not null; current = current.BaseType)
            {
                yield return current;
            }
        }

        private static IEnumerable<IPropertySymbol> GetPublicProperties(INamedTypeSymbol type, bool isStatic)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (ITypeSymbol current in EnumerateBaseTypes(type))
            {
                foreach (IPropertySymbol property in current.GetMembers().OfType<IPropertySymbol>())
                {
                    if (property.ExplicitInterfaceImplementations.Length == 0 &&
                        property.IsStatic == isStatic &&
                        property.DeclaredAccessibility == Accessibility.Public &&
                        !property.IsIndexer &&
                        seen.Add(property.Name))
                    {
                        yield return property;
                    }
                }
            }
        }
    }
}
