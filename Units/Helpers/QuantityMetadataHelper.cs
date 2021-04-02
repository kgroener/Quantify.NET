using Apocalibs.Units.Contracts;
using Apocalibs.Units.Metadata.Contracts;
using System;
using System.Collections.Concurrent;
using System.Reflection;

namespace Apocalibs.Units.Helpers
{
    internal static class QuantityMetadataHelper
    {

        public static TQuantityMetadata GetMetadata<TQuantity, TUnit, TQuantityMetadata>()
            where TQuantityMetadata : IQuantityMetadata, new()
            where TQuantity : struct, IQuantity<TQuantity, TUnit, TQuantityMetadata>
            where TUnit : struct
        {
            return (TQuantityMetadata) GetMetadata(typeof(TQuantity));
        }

        public static IQuantityMetadata GetMetadata(Type quantityType)
        {
            return quantityType.GetProperty("Metadata", BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null) as IQuantityMetadata;
        }
    }
}