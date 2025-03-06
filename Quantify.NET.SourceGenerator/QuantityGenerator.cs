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
        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
#if DEBUG_SOURCE_GENERATOR
            if (!Debugger.IsAttached)
            {
                Debugger.Launch();
            }
#endif
            context.RegisterPostInitializationOutput(
                ctx => ctx.AddSource(
                    "QuantityAttribute.g.cs",
                    SourceText.From(Sources.GetMarkerAttributeSource(), Encoding.UTF8)));

            IncrementalValuesProvider<QuantityToGenerate> quantitiesToGenerate = context.SyntaxProvider.ForAttributeWithMetadataName(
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

            spc.AddSource($"{quantity.Name}.g.cs", SourceText.From(source, Encoding.UTF8));
        }

        private static QuantityToGenerate? GetQuantityToGenerate(SemanticModel semanticModel, SyntaxNode targetNode)
        {
#if DEBUG_SOURCE_GENERATOR
            if (!Debugger.IsAttached)
            {
                Debugger.Launch();
            }
#endif 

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

            return new QuantityToGenerate
            {
                Name = name,
                Namespace = namespaceValue,
                TSelf = typeArguments[0].GetFullyQualifiedMetadataName(),
                TValue = typeArguments[1].GetFullyQualifiedMetadataName(),
                TUnit = typeArguments[2].GetFullyQualifiedMetadataName(),
                TDelta = typeArguments[3].GetFullyQualifiedMetadataName(),
                TDeltaUnit = typeArguments[4].GetFullyQualifiedMetadataName(),
            };

        }
    }
}
