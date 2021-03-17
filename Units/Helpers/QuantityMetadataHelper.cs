using Apocalibs.Units.Attributes;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Extensions;
using Apocalibs.Units.Metadata.Contracts;
using Apocalibs.Units.Metadata.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Apocalibs.Units.Helpers
{
    internal static class QuantityMetadataHelper
    {
        private static readonly Lazy<IReadOnlyDictionary<SIDimensions, IQuantityMetadata>> DimensionMetadata;
        private static readonly ConcurrentDictionary<Type, IQuantityMetadata> QuantityMetadataCache = new ConcurrentDictionary<Type, IQuantityMetadata>();

        //public static readonly IReadOnlyDictionary<Type, Dictionary<string, UnitDefinitionAttribute>> Units;

        static QuantityMetadataHelper()
        {
            //Units = Assembly.GetExecutingAssembly()
            //    .GetCustomAttributes<UnitDefinitionAttribute>()
            //    .GroupBy(a => a.QuantityType)
            //    .ToDictionary(
            //        a => a.Key,
            //        a => a.ToDictionary(k => k.Abbreviation, v => v));

            DimensionMetadata = new Lazy<IReadOnlyDictionary<SIDimensions, IQuantityMetadata>>(() => Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => typeof(IQuantityMetadata).IsAssignableFrom(t)
                            && t.IsClass
                            && !t.IsAbstract
                            && !t.IsGenericType)
                .Select(t => QuantityMetadataCache.Select(c => c.Value).SingleOrDefault(c => c.GetType() == t) ?? (IQuantityMetadata)Activator.CreateInstance(t))
                .ToDictionary(k => k.Dimensions, v => v));
        }

        private static Lazy<UnitDefinition> CreateUnitDefinition<TQuantity, TUnit, TQuantityMetadata>(UnitDefinitionAttribute attribute)
            where TQuantityMetadata : IQuantityMetadata, new()
            where TQuantity : struct, IQuantity<TQuantity, TUnit, TQuantityMetadata>
            where TUnit : struct
        {
            if (attribute.IsConversionToSI)
            {
                return new Lazy<UnitDefinition>(
                    () => new UnitDefinition(
                        attribute.Name,
                        attribute.Factor,
                        attribute.PreOffset,
                        attribute.PostOffset,
                        attribute.AllowPrefixes ? UnitMetadataFlags.None : UnitMetadataFlags.NoPrefixAllowed));
            }

            return new Lazy<UnitDefinition>(() =>
            {
                var metadata = QuantityMetadataCache.GetOrAdd(typeof(TQuantity), k => new TQuantityMetadata());
                if (!metadata.Units.ContainsKey(attribute.UnitTo))
                {
                    throw new ArgumentException($"The {typeof(TQuantity).Name} unit '{attribute.UnitTo}' refered to in an {nameof(UnitDefinitionAttribute)} does not exist.");
                }

                var unitToDefinition = metadata.Units[attribute.UnitTo].Value;
                if (attribute.IsAlias)
                {
                    return unitToDefinition;
                }

                var f1 = attribute.Factor;
                var a1 = attribute.PreOffset;
                var b1 = attribute.PostOffset;

                var f2 = unitToDefinition.FactorToSI;
                var a2 = unitToDefinition.PreFactorOffset;
                var b2 = unitToDefinition.PostFactorOffset;

                var f = f1 * f2;
                var a = a2;
                var b = ((b2 + a1) * f1) + b1;

                return new UnitDefinition(
                        attribute.Name,
                        f,
                        a,
                        b,
                        attribute.AllowPrefixes ? UnitMetadataFlags.None : UnitMetadataFlags.NoPrefixAllowed);
            });
        }

        public static IEnumerable<SIDimensions> GetDimensionSubsets(SIDimensions dimensions)
        {
            return dimensions.GetDimensionParts().Subsets().Select(s => s.Aggregate((a, b) => a + b));
        }

        public static TQuantityMetadata GetMetadata<TQuantity, TUnit, TQuantityMetadata>()
            where TQuantityMetadata : IQuantityMetadata, new()
            where TQuantity : struct, IQuantity<TQuantity, TUnit, TQuantityMetadata>
            where TUnit : struct
        {
            return (TQuantityMetadata)QuantityMetadataCache.GetOrAdd(typeof(TQuantity), t => new TQuantityMetadata());
        }

        //public static IReadOnlyDictionary<string, Lazy<UnitDefinition>> GetUnitDefinitions<TQuantity, TQuantityMetadata>()
        //            where TQuantityMetadata : IQuantityMetadata, new()
        //    where TQuantity : struct, IQuantity<TQuantity, TQuantityMetadata>
        //{
        //    var type = typeof(TQuantity);
        //    if (!Units.ContainsKey(type))
        //    {
        //        return new Dictionary<string, Lazy<UnitDefinition>>();
        //    }

        //    return Units[type].ToDictionary(
        //        k => k.Key,
        //        v => CreateUnitDefinition<TQuantity, TQuantityMetadata>(v.Value));
        //}

        public static bool TryGetQuantityMetadataFromDimensions(SIDimensions dimensions, out IQuantityMetadata metadata)
        {
            return DimensionMetadata.Value.TryGetValue(dimensions, out metadata);
        }
    }
}