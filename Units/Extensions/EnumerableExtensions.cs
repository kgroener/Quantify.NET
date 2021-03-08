using System;
using System.Collections.Generic;
using System.Linq;

namespace Apocalibs.Units.Extensions
{
    internal static class EnumerableExtensions
    {
        public static IEnumerable<IEnumerable<T>> Subsets<T>(this IEnumerable<T> source)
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
    }
}