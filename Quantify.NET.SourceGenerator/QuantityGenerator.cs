using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using Quantify.NET.SourceGenerator.Models;
using Quantify.NET.SourceGenerator.Source;

namespace Quantify.NET.SourceGenerator
{
    [Generator(LanguageNames.CSharp)]
    public class QuantityGenerator : IIncrementalGenerator
    {
        private static readonly HashSet<string> _unitsGenerated = new();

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
                    "QuantityAttribute.g.cs",
                    SourceText.From(Sources.GetQuantityAttributeSource(), Encoding.UTF8)));

            IncrementalValuesProvider<QuantityToGenerate?> quantitiesToGenerate = context.SyntaxProvider.ForAttributeWithMetadataName(
                    "Quantify.NET.Attributes.GeneratedQuantityAttribute",
                    static (_, _) => true,
                    static (ctx, _) => GetQuantityToGenerate(ctx.SemanticModel, ctx.TargetNode))
                .Where(static m => m is not null);

            context.RegisterSourceOutput(quantitiesToGenerate, static (spc, source) => Execute(source, spc));
        }

        private static void Execute(QuantityToGenerate? quantity, SourceProductionContext spc)
        {
            if (quantity == null)
            {
                return;
            }

            string source = Sources.GetQuantitySource(quantity);

            string quantityFromUnitSource = Sources.GetQuantityFromUnitSource(quantity, _unitsGenerated.Add(quantity.UnitName + quantity.TValue));

            spc.AddSource($"{quantity.Name}.g.cs", SourceText.From(source, Encoding.UTF8));
            spc.AddSource($"{quantity.Name}From{quantity.UnitName}.g.cs", SourceText.From(quantityFromUnitSource, Encoding.UTF8));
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

            return new QuantityToGenerate
            {
                Name = name,
                Namespace = namespaceValue,
                TSelf = typeArguments[0].GetFullyQualifiedMetadataName(),
                TValue = typeArguments[1].GetFullyQualifiedMetadataName(),
                TUnit = unitSymbol.GetFullyQualifiedMetadataName(),
                TDelta = typeArguments[3].GetFullyQualifiedMetadataName(),
                TDeltaUnit = typeArguments[4].GetFullyQualifiedMetadataName(),
                UnitNamespace = unitNamespace,
                UnitName = unitName
            };

        }
    }
}
