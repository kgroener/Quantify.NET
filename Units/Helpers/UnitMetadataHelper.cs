using Apocalibs.Units.Types.Metadata.Contracts;
using Apocalibs.Units.Types.Metadata.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Apocalibs.Units.Helpers
{
    internal static class UnitMetadataHelper
    {
        private static readonly IReadOnlyDictionary<SIDimensions, IUnitMetadata> Metadata;

        static UnitMetadataHelper()
        {
            Metadata = Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => typeof(IUnitMetadata).IsAssignableFrom(t)
                            && t.IsClass
                            && !t.IsAbstract
                            && !t.IsGenericType)
                .Select(t => (IUnitMetadata)Activator.CreateInstance(t))
                .ToDictionary(k => k.Dimensions, v => v);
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

        public static bool TryGetUnitMetadataFromDimensions(SIDimensions dimensions, out IUnitMetadata metadata)
        {
            return Metadata.TryGetValue(dimensions, out metadata);
        }
    }
}