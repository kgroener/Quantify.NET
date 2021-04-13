using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Quantify.NET.Contracts;
using Quantify.NET.Quantities;

namespace Quantify.NET.Tests.Units
{
    public abstract class UnitTestsBase
    {
        protected static IEnumerable<T> GetUnits<T>()
        {
            var type = typeof(T);
            var properties = type.GetProperties(BindingFlags.Static | BindingFlags.Public);
            foreach (var property in properties)
            {
                if (property.PropertyType != type)
                {
                    continue;
                }

                // ReSharper disable once PossibleNullReferenceException
                yield return (T)property.GetValue(null);
            }
        }
    }
}
