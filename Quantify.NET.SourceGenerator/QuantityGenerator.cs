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

            context.RegisterSourceOutput(quantitiesToGenerate, (spc, source) => Execute(source, spc));
        }

        private void Execute(QuantityToGenerate? quantity, SourceProductionContext spc)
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

            return new QuantityToGenerate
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

        }
    }
}
