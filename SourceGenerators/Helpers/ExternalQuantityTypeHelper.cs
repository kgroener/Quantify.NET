using System.Linq;
using Microsoft.CodeAnalysis;

namespace Quantify.NET.SourceGenerators.Helpers
{
    public static class ExternalQuantityTypeHelper
    {
        public static INamedTypeSymbol GetMetadataSymbolFromQuantitySymbol(INamedTypeSymbol quantityType)
        {
            return quantityType.AllInterfaces.SingleOrDefault(i => 
                i.IsGenericType 
                && i.ConstructedFrom.ToString() == "Quantify.NET.Contracts.IQuantity<TQuantity, TQuantityUnit, TMetadata>")
                ?.TypeArguments[2] as INamedTypeSymbol; 
        }
    }
}
