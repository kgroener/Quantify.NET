using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Quantify.NET.SourceGenerators.Extensions
{
    public static class EnumerableExtensions
    {
        public static IEnumerable<TElement> DistinctBy<TElement, TValue>(this IEnumerable<TElement> enumerable, Func<TElement, TValue> selector)
        {
            return enumerable.GroupBy(selector).Select(g => g.First());
        }
    }
}