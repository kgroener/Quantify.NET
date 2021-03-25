using Apocalibs.Units.Contracts;
using Apocalibs.Units.Metadata.Contracts;
using System;
using System.Collections.Concurrent;

namespace Apocalibs.Units.Helpers
{
    internal static class QuantityMetadataHelper
    {
        private static readonly ConcurrentDictionary<Type, IQuantityMetadata> QuantityMetadataCache = new ConcurrentDictionary<Type, IQuantityMetadata>();

        public static TQuantityMetadata GetMetadata<TQuantity, TUnit, TQuantityMetadata>()
            where TQuantityMetadata : IQuantityMetadata, new()
            where TQuantity : struct, IQuantity<TQuantity, TUnit, TQuantityMetadata>
            where TUnit : struct
        {
            return (TQuantityMetadata)QuantityMetadataCache.GetOrAdd(typeof(TQuantity), t => new TQuantityMetadata());
        }
    }
}