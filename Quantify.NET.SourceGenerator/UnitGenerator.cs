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
            context.RegisterPostInitializationOutput(
                ctx => ctx.AddSource(
                    "GeneratedUnitAttribute.g.cs",
                    SourceText.From(Sources.GetUnitAttributeSource(), Encoding.UTF8)));

            context.RegisterPostInitializationOutput(
                ctx => ctx.AddSource(
                    "PrefixableAttribute.g.cs",
                    SourceText.From(Sources.GetPrefixableAttributeSource(), Encoding.UTF8)));

            context.RegisterPostInitializationOutput(
                ctx => ctx.AddSource(
                    "NonCompositeUnitAttribute.g.cs",
                    SourceText.From(Sources.GetNonCompositeUnitAttributeSource(), Encoding.UTF8)));

            context.RegisterPostInitializationOutput(
                ctx => ctx.AddSource(
                    "UnitAliasAttribute.g.cs",
                    SourceText.From(Sources.GetUnitAliasAttributeSource(), Encoding.UTF8)));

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

            List<string> prefixableUnits = new List<string>();
            List<string> nonPrefixableUnits = new List<string>();
            List<string> nonCompositeUnits = new List<string>();
            Dictionary<string, List<(string, string?)>> aliasUnits = new Dictionary<string, List<(string, string?)>>();

            foreach (var member in symbol.GetMembers())
            {
                if (member is not IPropertySymbol { IsStatic: true } propertySymbol)
                {
                    continue;
                }

                if (!propertySymbol.Type.HasOrInheritsFromType(propertySymbol.ContainingType) || propertySymbol.Name.EndsWith("BaseUnit"))
                {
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

                List<(string, string?)> aliases = new();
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
                Name = name,
                Namespace = namespaceValue,
                PrefixableUnits = prefixableUnits.ToArray(),
                NonPrefixableUnits = nonPrefixableUnits.ToArray(),
                NonCompositeUnits = nonCompositeUnits.ToArray(),
                AliasUnits = aliasUnits,
                ValueType = attributeData.NamedArguments.SingleOrDefault(n => n.Key == "ValueType").Value.Value?.ToString() ?? "double"
            };

        }
    }
}
