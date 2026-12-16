using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Tests.Units
{
    public abstract class UnitTestsBase
    {
        protected static IEnumerable<TestCaseData> GetUnitTestCases<T>() where T : IUnitMetadata<T>
        {
            foreach (var unit in T.RegisteredUnits)
            {
                yield return new TestCaseData(unit).SetName(unit.Name);
            }
        }

        protected static IEnumerable<TestCaseData> GetCompositeUnitTestCases<T, T1, T2>() 
            where T : IUnitMetadata<T>, ICompositeUnit<T1, T2>
            where T1 : IUnitMetadata<T1>
            where T2 : IUnitMetadata<T2>
        {
            foreach (var unit1 in T1.RegisteredUnits)
            {
                foreach(var unit2 in T2.RegisteredUnits)
                {
                    var unit = (T)T.CreateFrom(unit1, unit2);
                    yield return new TestCaseData(unit).SetName(unit.Name);
                }
            }
        }

        protected static IEnumerable<TestCaseData> GetCompositeUnitTestCases<T, T1, T2, T3>()
            where T : IUnitMetadata<T>, ICompositeUnit<T1, T2, T3>
            where T1 : IUnitMetadata<T1>
            where T2 : IUnitMetadata<T2>
            where T3 : IUnitMetadata<T3>
        {
            foreach (var unit1 in T1.RegisteredUnits)
            {
                foreach (var unit2 in T2.RegisteredUnits)
                {
                    foreach (var unit3 in T3.RegisteredUnits)
                    {
                        var unit = (T)T.CreateFrom(unit1, unit2, unit3);
                        yield return new TestCaseData(unit).SetName(unit.Name);
                    }
                }
            }
        }
    }
}