using Apocalibs.Units.Attributes;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Metadata.Contracts;
using Apocalibs.Units.Types.Metadata.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Apocalibs.Units.Helpers
{
    internal static class UnitMetadataHelper
    {
        private static readonly IReadOnlyDictionary<SIDimensions, IUnitMetadata> DimensionMetadata;
        private static readonly ConcurrentDictionary<Type, IUnitMetadata> UnitMetadataCache = new ConcurrentDictionary<Type, IUnitMetadata>();

        public static readonly IReadOnlyDictionary<Type, Dictionary<string, UnitDefinitionAttribute>> Units;

        static UnitMetadataHelper()
        {
            Units = Assembly.GetExecutingAssembly()
                .GetCustomAttributes<UnitDefinitionAttribute>()
                .GroupBy(a => a.UnitType)
                .ToDictionary(
                    a => a.Key,
                    a => a.ToDictionary(k => k.Unit, v => v));

            DimensionMetadata = Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => typeof(IUnitMetadata).IsAssignableFrom(t)
                            && t.IsClass
                            && !t.IsAbstract
                            && !t.IsGenericType)
                .Select(t => (IUnitMetadata)Activator.CreateInstance(t))
                .ToDictionary(k => k.Dimensions, v => v);
        }

        private static Lazy<UnitDefinition> CreateUnitDefinition<TUnit, TUnitMetadata>(UnitDefinitionAttribute attribute)
            where TUnitMetadata : IUnitMetadata, new()
            where TUnit : struct, IValueWithUnit<TUnit, TUnitMetadata>
        {
            if (attribute.IsConversionToSI)
            {
                return new Lazy<UnitDefinition>(
                    () => new UnitDefinition(
                    attribute.FullName,
                    (v) => ((v + attribute.PreOffset) * attribute.Factor) + attribute.PostOffset,
                    (si) => ((si - attribute.PostOffset) / attribute.Factor) - attribute.PreOffset,
                    attribute.AllowPrefixes ? UnitMetadataFlags.None : UnitMetadataFlags.NoPrefixAllowed,
                    attribute.PreOffset != 0 || attribute.PostOffset != 0 ? attribute.Factor : default(double?)));
            }
            else
            {
                return new Lazy<UnitDefinition>(() =>
                {
                    var metadata = UnitMetadataCache.GetOrAdd(typeof(TUnit), (k) => new TUnitMetadata());
                    if (!metadata.Units.ContainsKey(attribute.UnitTo))
                    {
                        throw new ArgumentException($"The {typeof(TUnit).Name} unit '{attribute.UnitTo}' refered to in an {nameof(UnitDefinitionAttribute)} does not exist.");
                    }

                    var unitToDefinition = metadata.Units[attribute.UnitTo].Value;
                    if (attribute.IsAlias)
                    {
                        return unitToDefinition;
                    }

                    return new UnitDefinition(
                        attribute.FullName,
                        (v) => unitToDefinition.ConvertToSI(((v + attribute.PreOffset) * attribute.Factor) + attribute.PostOffset),
                        (si) => ((unitToDefinition.ConvertFromSI(si) - attribute.PostOffset) / attribute.Factor) - attribute.PreOffset,
                        attribute.AllowPrefixes ? UnitMetadataFlags.None : UnitMetadataFlags.NoPrefixAllowed,
                        attribute.PreOffset != 0 || attribute.PostOffset != 0 ? attribute.Factor : default(double?));
                });
            }
        }

        private static IEnumerable<IEnumerable<T>> Subsets<T>(IEnumerable<T> source)
        {
            var list = source.ToList();
            var length = list.Count;
            var max = (int)Math.Pow(2, list.Count);

            for (var count = 0; count < max; count++)
            {
                var subset = new List<T>();
                uint rs = 0;
                while (rs < length)
                {
                    if ((count & (1u << (int)rs)) > 0)
                    {
                        subset.Add(list[(int)rs]);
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

        public static IReadOnlyDictionary<string, Lazy<UnitDefinition>> GetUnitDefinitions<TUnit, TUnitMetadata>()
            where TUnitMetadata : IUnitMetadata, new()
            where TUnit : struct, IValueWithUnit<TUnit, TUnitMetadata>
        {
            var type = typeof(TUnit);
            if (!Units.ContainsKey(type))
            {
                return new Dictionary<string, Lazy<UnitDefinition>>();
            }

            return Units[type].ToDictionary(
                k => k.Key,
                v => CreateUnitDefinition<TUnit, TUnitMetadata>(v.Value));
        }

        public static bool TryGetUnitMetadataFromDimensions(SIDimensions dimensions, out IUnitMetadata metadata)
        {
            return DimensionMetadata.TryGetValue(dimensions, out metadata);
        }
    }
}