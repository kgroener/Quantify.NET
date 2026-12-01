using Microsoft.CodeAnalysis;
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
            var aliasUnits = new Dictionary<string, List<(string, string?)>>();

            foreach(var interfaceSymbol in symbol.Interfaces)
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

                                List<(string, string?)> nestedAliases = [];
                                aliasUnits.Add($"{propertySymbol.Name}.{nestedPropertySymbol.Name}", nestedAliases);
                                foreach (var attribute in nestedPropertySymbol.GetAttributes())
                                {
                                    if (attribute.AttributeClass?.HasOrInheritsFromFullyQualifiedMetadataName("Quantify.NET.Attributes.UnitAliasAttribute") == false)
                                    {
                                        continue;
                                    }

                                    var aliasAbbreviation = attribute.ConstructorArguments[0].Value as string ?? string.Empty;
                                    var aliasName = attribute.ConstructorArguments[1].Value as string;

                                    nestedAliases.Add((aliasAbbreviation, aliasName));
                                }
                            }
                        }
                    }

                    continue;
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

                List<(string, string?)> aliases = [];
                aliasUnits.Add(propertySymbol.Name, aliases);
                var attributes = propertySymbol.GetAttributes();
                foreach (var attribute in attributes)
                {
                    if (attribute.AttributeClass?.HasOrInheritsFromFullyQualifiedMetadataName("Quantify.NET.Attributes.UnitAliasAttribute") == false)
                    {
                        continue;
                    }

                    var aliasAbbreviation = attribute.ConstructorArguments[0].Value as string ?? string.Empty;
                    var aliasName = attribute.ConstructorArguments[1].Value as string;

                    aliases.Add((aliasAbbreviation, aliasName));
                }
            }

            var name = symbol.Name;
            var namespaceValue = symbol.GetFullNamespace();

            return new UnitToGenerate
            {
                Name               = name,
                Namespace          = namespaceValue,
                PrefixableUnits    = [.. prefixableUnits],
                NonPrefixableUnits = [.. nonPrefixableUnits],
                NonCompositeUnits  = [.. nonCompositeUnits],
                AliasUnits         = aliasUnits,
                Compositions       = [.. compositions],
                ValueType          = attributeData.NamedArguments.SingleOrDefault(n => n.Key == "ValueType").Value.Value?.ToString() ?? "Rational128"
            };

        }
    }
}
