using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Apocalibs.Units.Attributes;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Metadata.Contracts;
using Apocalibs.Units.Metadata.Models;

namespace Apocalibs.Units.Helpers
{
    internal static class QuantityMetadataHelper
    {
        private static readonly Lazy<IReadOnlyDictionary<SIDimensions, IQuantityMetadata>> DimensionMetadata;
        private static readonly ConcurrentDictionary<Type, IQuantityMetadata> QuantityMetadataCache = new ConcurrentDictionary<Type, IQuantityMetadata>();

        public static readonly IReadOnlyDictionary<Type, Dictionary<string, UnitDefinitionAttribute>> Units;

        static QuantityMetadataHelper()
        {
            Units = Assembly.GetExecutingAssembly()
                .GetCustomAttributes<UnitDefinitionAttribute>()
                .GroupBy(a => a.UnitType)
                .ToDictionary(
                    a => a.Key,
                    a => a.ToDictionary(k => k.Unit, v => v));

            DimensionMetadata = new Lazy<IReadOnlyDictionary<SIDimensions, IQuantityMetadata>>(() => Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => typeof(IQuantityMetadata).IsAssignableFrom(t)
                            && t.IsClass
                            && !t.IsAbstract
                            && !t.IsGenericType)
                .Select(t => QuantityMetadataCache.Select(c => c.Value).SingleOrDefault(c => c.GetType() == t) ?? (IQuantityMetadata) Activator.CreateInstance(t))
                .ToDictionary(k => k.Dimensions, v => v));
        }

        private static Lazy<UnitDefinition> CreateUnitDefinition<TQuantity, TQuantityMetadata>(UnitDefinitionAttribute attribute)
            where TQuantityMetadata : IQuantityMetadata, new()
            where TQuantity : struct, IQuantity<TQuantity, TQuantityMetadata>
        {
            if (attribute.IsConversionToSI)
            {
                return new Lazy<UnitDefinition>(
                    () => new UnitDefinition(
                        attribute.FullName,
                        v => ((v + attribute.PreOffset) * attribute.Factor) + attribute.PostOffset,
                        si => ((si - attribute.PostOffset) / attribute.Factor) - attribute.PreOffset,
                        attribute.AllowPrefixes ? UnitMetadataFlags.None : UnitMetadataFlags.NoPrefixAllowed,
                        attribute.PreOffset != 0 || attribute.PostOffset != 0 ? attribute.Factor : default(double?)));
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

                return new UnitDefinition(
                    attribute.FullName,
                    v => unitToDefinition.ConvertToSI(((v + attribute.PreOffset) * attribute.Factor) + attribute.PostOffset),
                    si => ((unitToDefinition.ConvertFromSI(si) - attribute.PostOffset) / attribute.Factor) - attribute.PreOffset,
                    attribute.AllowPrefixes ? UnitMetadataFlags.None : UnitMetadataFlags.NoPrefixAllowed,
                    attribute.PreOffset != 0 || attribute.PostOffset != 0 ? attribute.Factor : default(double?));
            });
        }

        private static IEnumerable<IEnumerable<T>> Subsets<T>(IEnumerable<T> source)
        {
            var list = source.ToList();
            var length = list.Count;
            var max = (int) Math.Pow(2, list.Count);

            for (var count = 0; count < max; count++)
            {
                var subset = new List<T>();
                uint rs = 0;
                while (rs < length)
                {
                    if ((count & (1u << (int) rs)) > 0)
                    {
                        subset.Add(list[(int) rs]);
                    }

                    rs++;
                }

                if (subset.Any())
                {
                    yield return subset;
                }
            }
        }

        public static IEnumerable<SIDimensions> GetDimensionSubsets(SIDimensions dimensions)
        {
            return Subsets(dimensions.GetDimensionParts()).Select(s => s.Aggregate((a, b) => a + b));
        }

        public static IReadOnlyDictionary<string, Lazy<UnitDefinition>> GetUnitDefinitions<TQuantity, TQuantityMetadata>()
            where TQuantityMetadata : IQuantityMetadata, new()
            where TQuantity : struct, IQuantity<TQuantity, TQuantityMetadata>
        {
            var type = typeof(TQuantity);
            if (!Units.ContainsKey(type))
            {
                return new Dictionary<string, Lazy<UnitDefinition>>();
            }

            return Units[type].ToDictionary(
                k => k.Key,
                v => CreateUnitDefinition<TQuantity, TQuantityMetadata>(v.Value));
        }

        public static bool TryGetQuantityMetadataFromDimensions(SIDimensions dimensions, out IQuantityMetadata metadata)
        {
            return DimensionMetadata.Value.TryGetValue(dimensions, out metadata);
        }

        public static TQuantityMetadata GetMetadata<TQuantity, TQuantityMetadata>()
            where TQuantityMetadata : IQuantityMetadata, new()
            where TQuantity : struct, IQuantity<TQuantity, TQuantityMetadata>
        {
            return (TQuantityMetadata) QuantityMetadataCache.GetOrAdd(typeof(TQuantity), t => new TQuantityMetadata());
        }
    }
}