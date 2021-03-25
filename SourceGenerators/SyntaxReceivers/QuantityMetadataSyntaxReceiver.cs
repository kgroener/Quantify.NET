using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Generic;
using System.Linq;

namespace Apocalibs.Units.SourceGenerators.SyntaxReceivers
{
    internal class QuantityMetadataSyntaxReceiver : ISyntaxContextReceiver
    {
        private readonly List<INamedTypeSymbol> _classes = new List<INamedTypeSymbol>();
        public IEnumerable<INamedTypeSymbol> Classes => _classes;

        public void OnVisitSyntaxNode(GeneratorSyntaxContext context)
        {
            if (!(context.Node is ClassDeclarationSyntax classDeclarationSyntax))
            {
                return;
            }

            var classSymbol = context.SemanticModel.GetDeclaredSymbol(classDeclarationSyntax) as INamedTypeSymbol;

            if (!classSymbol.IsAbstract && classSymbol.AllInterfaces.Any(i => i.ToDisplayString() == "Apocalibs.Units.Metadata.Contracts.IQuantityMetadata"))
            {
                _classes.Add(classSymbol);
            }
        }
    }
}