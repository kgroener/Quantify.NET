using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using Quantify.NET.Contracts;
using Quantify.NET.Quantities;

namespace Quantify.NET.Tests.Units
{
    public abstract class UnitTestsBase
    {
        protected static IEnumerable GetUnitTestCases<T>() where T : IQuantityUnit
        {
            var type = typeof(T);
            var properties = type.GetProperties(BindingFlags.Static | BindingFlags.Public);
            foreach (var property in properties)
            {
                if (property.PropertyType != type)
                {
                    foreach (var unit in GetUnitsRecursive<T>(property.GetValue(null)))
                    {
                        yield return new TestCaseData(unit).SetName(unit.ToString());
                    }

                    continue;
                }

                // ReSharper disable once PossibleNullReferenceException
                var value = (T)property.GetValue(null);
                yield return new TestCaseData(value).SetName(value.Name);
            }
        }

        private static IEnumerable<T> GetUnitsRecursive<T>(object obj)
        {
            var properties = obj.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
            foreach (var property in properties)
            {
                if (property.PropertyType != typeof(T))
                {
                    foreach (var unit in GetUnitsRecursive<T>(property.GetValue(obj)))
                    {
                        yield return unit;
                    }

                    continue;
                }

                // ReSharper disable once PossibleNullReferenceException
                yield return (T)property.GetValue(obj);
            }
        }
    }
}