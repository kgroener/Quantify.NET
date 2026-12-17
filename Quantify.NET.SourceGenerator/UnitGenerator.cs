using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Quantify.NET.SourceGenerator.Models;
using Quantify.NET.SourceGenerator.Source;
using System;
using System.Collections.Generic;
using System.Text;

namespace Quantify.NET.SourceGenerator
{
    [Generator(LanguageNames.CSharp)]
    public class UnitGenerator : IIncrementalGenerator
    {
        private const string GeneratedUnitAttributeMetadataName = "Quantify.NET.Attributes.GeneratedUnitAttribute";

        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
#if DEBUG_SOURCE_GENERATOR
            if (!System.Diagnostics.Debugger.IsAttached)
            {
                System.Diagnostics.Debugger.Launch();
            }
#endif
            IncrementalValuesProvider<UnitToGenerate?> unitsToGenerate = context.SyntaxProvider.ForAttributeWithMetadataName(
                    "Quantify.NET.Attributes.GeneratedUnitAttribute",
                    static (_, _) => true,
                    static (ctx, _) => GetUnitToGenerate(ctx.SemanticModel, ctx.TargetNode, ctx.Attributes[0]))
                .Where(static m => m is not null);

            context.RegisterSourceOutput(unitsToGenerate, static (spc, source) => Execute(source, spc));

            // Every unit (generated or hand-written) gets its compositions generated, so they can be used without reflection
            IncrementalValuesProvider<UnitCompositionsToGenerate?> unitCompositionsToGenerate = context.SyntaxProvider.CreateSyntaxProvider(
                    static (node, _) => node is RecordDeclarationSyntax record && record.Modifiers.Any(SyntaxKind.PartialKeyword),
                    static (ctx, _) => GetUnitCompositionsToGenerate(ctx.SemanticModel, (RecordDeclarationSyntax)ctx.Node))
                .Where(static m => m is not null);

            context.RegisterSourceOutput(unitCompositionsToGenerate, static (spc, source) => ExecuteCompositions(source, spc));
        }

        private static void ExecuteCompositions(UnitCompositionsToGenerate? unit, SourceProductionContext spc)
        {
            if (unit == null)
            {
                return;
            }

            string source = Sources.GetUnitCompositionsSource(unit);

            spc.AddSource($"{unit.Name}.Compositions.g.cs", SourceText.From(source, Encoding.UTF8));
        }

        private static UnitCompositionsToGenerate? GetUnitCompositionsToGenerate(SemanticModel semanticModel, RecordDeclarationSyntax declaration)
        {
            if (semanticModel.GetDeclaredSymbol(declaration) is not INamedTypeSymbol { IsAbstract: false, IsGenericType: false, ContainingType: null } symbol)
            {
                return null;
            }

            // Only generate once for types split over multiple partial declarations
            if (symbol.DeclaringSyntaxReferences[0].SyntaxTree != declaration.SyntaxTree ||
                symbol.DeclaringSyntaxReferences[0].Span != declaration.Span)
            {
                return null;
            }

            if (!symbol.HasAttributeWithFullyQualifiedMetadataName(GeneratedUnitAttributeMetadataName) &&
                !symbol.AllInterfaces.Any(i => IsUnitMetadataOf(symbol, i)))
            {
                return null;
            }

            List<string[]> compositions = [];
            foreach (var interfaceSymbol in symbol.AllInterfaces)
            {
                if (IsUnitComposition(symbol, interfaceSymbol))
                {
                    compositions.Add(interfaceSymbol.TypeArguments.Select(t => t.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)).ToArray());
                }
            }

            return new UnitCompositionsToGenerate
            {
                Name = symbol.Name,
                Namespace = symbol.ContainingNamespace.IsGlobalNamespace ? null : symbol.ContainingNamespace.ToDisplayString(),
                Compositions = [.. compositions]
            };
        }

        private static bool IsUnitMetadataOf(INamedTypeSymbol unit, INamedTypeSymbol interfaceSymbol)
        {
            return interfaceSymbol is { Name: "IUnitMetadata", TypeArguments.Length: 1 } &&
                   interfaceSymbol.ContainingNamespace?.ToDisplayString() == "Quantify.NET.Quantities.Units.Base.Contracts" &&
                   SymbolEqualityComparer.Default.Equals(interfaceSymbol.TypeArguments[0], unit);
        }

        private static void Execute(UnitToGenerate? unit, SourceProductionContext spc)
        {
            if (unit == null)
            {
                return;
            }

            string source = Sources.GetUnitSource(unit);

            spc.AddSource($"{unit.Name}.g.cs", SourceText.From(source, Encoding.UTF8));
        }

        private static UnitToGenerate? GetUnitToGenerate(SemanticModel semanticModel, SyntaxNode targetNode, AttributeData attributeData)
        {
            if (semanticModel.GetDeclaredSymbol(targetNode) is not INamedTypeSymbol symbol)
            {
                return null;
            }

            List<string> prefixableUnits = [];
            List<string> nonPrefixableUnits = [];
            List<string> nonCompositeUnits = [];
            List<string[]> compositions = [];
            var aliasUnits = new Dictionary<string, List<(string, string?, bool)>>();
            var unitNames = new Dictionary<string, (string, string?)>();

            foreach (var interfaceSymbol in symbol.Interfaces)
            {
                if (interfaceSymbol.Name == "ICompositeUnit")
                {
                    compositions.Add(interfaceSymbol.TypeArguments.Select(t => t.Name).ToArray());
                }
            }

            foreach (var member in symbol.GetMembers())
            {
                if (member is not IPropertySymbol { IsStatic: true } propertySymbol)
                {
                    continue;
                }

                // Only consider direct properties declared on the unit itself. Nested builder/helper types
                // (for example CompositeAreaBuilder<TUnitIn, TCompositeUnit>) are implementation details and
                // must not be treated as unit definitions while generating the synthetic unit source.
                if (!SymbolEqualityComparer.Default.Equals(propertySymbol.ContainingType, symbol))
                {
                    continue;
                }

                if (!propertySymbol.Type.HasOrInheritsFromType(propertySymbol.ContainingType) || propertySymbol.Name.EndsWith("BaseUnit"))
                {
                    bool isUnitContainer = propertySymbol.HasAttributeWithFullyQualifiedMetadataName("Quantify.NET.Attributes.UnitContainerAttribute");
                    if (isUnitContainer)
                    {
                        var members = propertySymbol.Type.GetMembers();
                        foreach (var nestedMember in members)
                        {
                            if (nestedMember is IPropertySymbol { IsStatic: false } nestedPropertySymbol)
                            {
                                if (!nestedPropertySymbol.Type.HasOrInheritsFromType(propertySymbol.ContainingType))
                                {
                                    continue;
                                }

                                var nestedUnitConstructorArguments = GetUnitConstructorArguments(nestedPropertySymbol, semanticModel);
                                if (nestedUnitConstructorArguments.Abbreviation is not null && nestedUnitConstructorArguments.Name is not null)
                                {
                                    unitNames.Add($"{propertySymbol.Name}.{nestedPropertySymbol.Name}", nestedUnitConstructorArguments);
                                }

                                // Process nested properties
                                bool isNestedNonCompositeUnit = nestedPropertySymbol.HasAttributeWithFullyQualifiedMetadataName("Quantify.NET.Attributes.NonCompositeUnitAttribute");
                                if (isNestedNonCompositeUnit)
                                {
                                    nonCompositeUnits.Add($"{propertySymbol.Name}.{nestedPropertySymbol.Name}");
                                }
                                else
                                {
                                    bool isPrefixable = nestedPropertySymbol.HasAttributeWithFullyQualifiedMetadataName("Quantify.NET.Attributes.PrefixableAttribute");
                                    if (isPrefixable)
                                    {
                                        prefixableUnits.Add($"{propertySymbol.Name}.{nestedPropertySymbol.Name}");
                                    }
                                    else
                                    {
                                        nonPrefixableUnits.Add($"{propertySymbol.Name}.{nestedPropertySymbol.Name}");
                                    }
                                }

                                List<(string, string?, bool)> nestedAliases = [];
                                aliasUnits.Add($"{propertySymbol.Name}.{nestedPropertySymbol.Name}", nestedAliases);
                                foreach (var attribute in nestedPropertySymbol.GetAttributes())
                                {
                                    if (attribute.AttributeClass?.HasOrInheritsFromFullyQualifiedMetadataName("Quantify.NET.Attributes.UnitAliasAttribute") == false)
                                    {
                                        continue;
                                    }

                                    nestedAliases.Add(GetUnitAlias(attribute));
                                }
                            }
                        }
                    }

                    continue;
                }

                var unitConstructorArguments = GetUnitConstructorArguments(propertySymbol, semanticModel);
                if (unitConstructorArguments.Abbreviation is not null && unitConstructorArguments.Name is not null)
                {
                    unitNames.Add(propertySymbol.Name, unitConstructorArguments);
                }
                
                bool isNonCompositeUnit = propertySymbol.HasAttributeWithFullyQualifiedMetadataName("Quantify.NET.Attributes.NonCompositeUnitAttribute");
                if (isNonCompositeUnit)
                {
                    nonCompositeUnits.Add(propertySymbol.Name);
                }
                else
                {
                    bool isPrefixable = propertySymbol.HasAttributeWithFullyQualifiedMetadataName("Quantify.NET.Attributes.PrefixableAttribute");
                    if (isPrefixable)
                    {
                        prefixableUnits.Add(propertySymbol.Name);
                    }
                    else
                    {
                        nonPrefixableUnits.Add(propertySymbol.Name);
                    }
                }

                List<(string, string?, bool)> aliases = [];
                aliasUnits.Add(propertySymbol.Name, aliases);
                var attributes = propertySymbol.GetAttributes();
                foreach (var attribute in attributes)
                {
                    if (attribute.AttributeClass?.HasOrInheritsFromFullyQualifiedMetadataName("Quantify.NET.Attributes.UnitAliasAttribute") == false)
                    {
                        continue;
                    }

                    aliases.Add(GetUnitAlias(attribute));
                }
            }

            var name = symbol.Name;
            var namespaceValue = symbol.GetFullNamespace();

            return new UnitToGenerate
            {
                Name = name,
                Namespace = namespaceValue,
                PrefixableUnits = [.. prefixableUnits],
                NonPrefixableUnits = [.. nonPrefixableUnits],
                NonCompositeUnits = [.. nonCompositeUnits],
                AliasUnits = aliasUnits,
                UnitNames = unitNames,
                Compositions = [.. compositions],
                ValueType = attributeData.NamedArguments.SingleOrDefault(n => n.Key == "ValueType").Value.Value?.ToString() ?? "Rational128"
            };

        }

        private static (string Abbreviation, string? Name, bool OmitValueSeparator) GetUnitAlias(AttributeData attribute)
        {
            var abbreviation = attribute.ConstructorArguments[0].Value as string ?? string.Empty;
            var name = attribute.ConstructorArguments[1].Value as string;
            var omitValueSeparator = attribute.NamedArguments.FirstOrDefault(n => n.Key == "OmitValueSeparator").Value.Value is true;

            return (abbreviation, name, omitValueSeparator);
        }

        private static (string? Abbreviation, string? Name) GetUnitConstructorArguments(IPropertySymbol propertySymbol, SemanticModel semanticModel, CancellationToken ct = default)
        {
            foreach (SyntaxReference reference in propertySymbol.DeclaringSyntaxReferences)
            {
                if (reference.GetSyntax(ct) is not PropertyDeclarationSyntax declaration)
                {
                    continue;
                }

                // `{ get; } = new(...)` -> Initializer, `=> new(...)` -> ExpressionBody
                ExpressionSyntax? value = declaration.Initializer?.Value ?? declaration.ExpressionBody?.Expression;

                // Matches both `new(...)` (ImplicitObjectCreationExpressionSyntax) and `new PressureUnit(...)`
                if (value is not BaseObjectCreationExpressionSyntax { ArgumentList.Arguments: { Count: >= 2 } args })
                {
                    continue;
                }

                // A partial type can be split over several files, so use the model for the right tree
                SemanticModel model = semanticModel.SyntaxTree == declaration.SyntaxTree
                    ? semanticModel
                    : semanticModel.Compilation.GetSemanticModel(declaration.SyntaxTree);

                // GetConstantValue also resolves consts, nameof(...), "a" + "b", etc.
                string? first = model.GetConstantValue(args[0].Expression, ct).Value as string;
                string? second = model.GetConstantValue(args[1].Expression, ct).Value as string;

                return (first, second);
            }

            return (null, null);
        }

        /// <summary>
        /// Determines whether the interface is a composition the unit can be created from, i.e. an <c>ICompositeUnit</c>
        /// that neither refers to the unit itself nor to an intermediate composed unit.
        /// </summary>
        private static bool IsUnitComposition(INamedTypeSymbol unit, INamedTypeSymbol interfaceSymbol)
        {
            if (interfaceSymbol.Name != "ICompositeUnit" ||
                interfaceSymbol.TypeArguments.Length is < 2 or > 4 ||
                interfaceSymbol.ContainingNamespace?.ToDisplayString() != "Quantify.NET.Quantities.Units.Base.Composition.Contracts")
            {
                return false;
            }

            foreach (var typeArgument in interfaceSymbol.TypeArguments)
            {
                if (SymbolEqualityComparer.Default.Equals(typeArgument, unit))
                {
                    return false;
                }

                if (typeArgument is INamedTypeSymbol { IsGenericType: true, Name: "IntermediateComposedUnit" } intermediate &&
                    intermediate.ContainingNamespace?.ToDisplayString() == "Quantify.NET.Quantities.Units.Base.Composition")
                {
                    return false;
                }
            }

            return true;
        }
    }
}
