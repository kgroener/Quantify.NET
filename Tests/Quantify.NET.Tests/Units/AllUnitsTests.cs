using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Quantify.NET.Extensions;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Tests.Units
{
    public class AllUnitsTests
    {
        private const BindingFlags Static = BindingFlags.Static | BindingFlags.Public; //| BindingFlags.NonPublic;
        private const BindingFlags PublicInstance = BindingFlags.Instance | BindingFlags.Public;


        [TestCaseSource(nameof(GetAllUnits))]
        [Parallelizable]
        public void TestUnit(IUnit unit, IUnit baseUnit, MethodInfo parseMethod, MethodInfo convertMethod)
        {
            Assert.That(unit, Is.Not.Null);
            Assert.That(unit.Abbreviation, Does.Not.StartWith("u"), "Abbreviations starting with 'u' conflict with the ASCII micro prefix");
            Assert.That(unit, Is.EqualTo((IUnit)parseMethod.Invoke(null, [unit.Abbreviation, null])));

            var a = (double)convertMethod.Invoke(unit, [1d, baseUnit]);
            var b = (double)convertMethod.Invoke(baseUnit, [1d, unit]);

            Assert.That(a, Is.Not.NaN);
            Assert.That(b, Is.Not.NaN);
        }

        [TestCaseSource(nameof(GetAllUnitTypes), [nameof(ValidateUnitHasNoPublicConstructors)])]
        [Parallelizable]
        public void ValidateUnitHasNoPublicConstructors(Type type)
        {
            Assert.Multiple(() =>
            {
                foreach (var constructor in type.GetConstructors())
                {
                    Assert.That(constructor.IsPublic, Is.False, $"{constructor} is public");
                }
            });
        }

        [TestCaseSource(nameof(GetAllUnitTypes), [nameof(ValidateCreateMethodDoesNotCreateDuplicates)])]
        [Parallelizable]
        public void ValidateCreateMethodDoesNotCreateDuplicates(Type type)
        {
            Assert.Multiple(
                () =>
                {
                    foreach (var method in type.GetRuntimeMethods())
                    {
                        if (method.Name == nameof(ICompositeUnit<None, None>.CreateFrom) && method.IsPublic && method.GetParameters().All(p => p.ParameterType.IsAssignableTo(typeof(IUnit))))
                        {
                            Assert.That(method.IsStatic, Is.True, method.ToString);

                            object[] arguments = method
                                .GetParameters()
                                .Select(p => p.ParameterType.GetRuntimeProperty(nameof(MassUnit.SIBaseUnit)))
                                .Select(p => p?.GetValue(null))
                                .ToArray();

                            Assert.That(arguments, Has.All.Not.Null, method.ToString);

                            var unit1 = (IUnit)method.Invoke(null, arguments);
                            var unit2 = (IUnit)method.Invoke(null, arguments);

                            Assert.That(unit1, Is.Not.Null, method.ToString);
                            Assert.That(unit1, Is.SameAs(unit2), method.ToString);

                            Assert.That(unit1.FactorToBase, Is.EqualTo(Rational128.One), $"Factor to base of {unit1} (created by {method}) is not equal to 1");
                        }
                    }
                });
        }

        public static IEnumerable<TestCaseData> GetAllUnitTypes(string prefix)
        {
            foreach (var unitType in typeof(Unit<>).Assembly.GetTypes())
            {
                if (!unitType.IsClass || unitType.Namespace != "Quantify.NET.Quantities.Units" || !unitType.Name.EndsWith("Unit"))
                {
                    continue;
                }

                yield return new TestCaseData(unitType).SetName($"{prefix} {unitType.Name}");
            }
        }

        public static IEnumerable<TestCaseData> GetAllUnits()
        {
            foreach (var unitType in typeof(Unit<>).Assembly.GetTypes())
            {
                if (!unitType.IsClass || unitType.Namespace != "Quantify.NET.Quantities.Units" || !unitType.Name.EndsWith("Unit"))
                {
                    continue;
                }

                var parseMethod = unitType.GetMethodFromBase("Parse", Static, typeof(string), typeof(IFormatProvider));
                var convertMethod = unitType.GetMethodFromBase("Convert", PublicInstance, typeof(double), unitType);
                object baseUnit = unitType.GetProperty(nameof(IUnitMetadata<MassUnit>.SIBaseUnit), Static)?.GetValue(null) ?? throw new InvalidOperationException($"Failed to retrieve SIBaseUnit of {unitType}"); 

                var units = (IEnumerable)unitType.GetPropertyFromBase(nameof(IUnitMetadata<MassUnit>.Units), Static).GetValue(null);
                foreach (var unit in units.Cast<IUnit>())
                {
                    yield return new TestCaseData(unit, baseUnit, parseMethod, convertMethod).SetName(unit.Name);
                }

                IEnumerable<Type> compositions1 = unitType.GetInterfaces().Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICompositeUnit<,>));
                foreach (var composition in compositions1)
                {
                    var unitType1 = composition.GetGenericArguments()[0];
                    var unitType2 = composition.GetGenericArguments()[1];

                    if (unitType1 == unitType || unitType2 == unitType)
                    {
                        continue;
                    }

                    if ((unitType1.IsGenericType && Constants.IntermediateTypes.Contains(unitType1.GetGenericTypeDefinition())) ||
                        (unitType2.IsGenericType && Constants.IntermediateTypes.Contains(unitType2.GetGenericTypeDefinition())))
                    {
                        continue;
                    }

                    if (unitType1 == typeof(None))
                    {
                        var createMethod = unitType.GetMethodFromBase(nameof(ICompositeUnit<None, None>.CreateFrom), Static, unitType2);
                        if (createMethod == null)
                        {
                            throw new Exception($"[{unitType}] Could not find the create method for {unitType2}");
                        }

                        int cases = GetMaxNumberOfCompositeCases(1);
                        var units1 = (IEnumerable)unitType2.GetPropertyFromBase(nameof(IUnitMetadata<MassUnit>.Units), Static).GetValue(null);

                        foreach (var unit1 in units1.Cast<IUnit>().Take(cases))
                        {
                            var unit = (IUnit)createMethod.Invoke(null, [unit1]);
                            yield return new TestCaseData(unit, baseUnit, parseMethod, convertMethod).SetName(unit.Name);
                        }
                    }
                    else
                    {
                        var createMethod = unitType.GetMethodFromBase(nameof(ICompositeUnit<None, None>.CreateFrom), Static, unitType1, unitType2);
                        if (createMethod == null)
                        {
                            throw new Exception($"[{unitType}] Could not find the create method for {unitType1} and {unitType2}");
                        }

                        int cases = GetMaxNumberOfCompositeCases(2);
                        var units1 = (IEnumerable)unitType1.GetPropertyFromBase(nameof(IUnitMetadata<MassUnit>.Units), Static).GetValue(null);
                        var units2 = (IEnumerable)unitType2.GetPropertyFromBase(nameof(IUnitMetadata<MassUnit>.Units), Static).GetValue(null);

                        foreach (var unit1 in units1.Cast<IUnit>().Take(cases))
                        {
                            foreach (var unit2 in units2.Cast<IUnit>().Take(cases))
                            {
                                var unit = (IUnit)createMethod.Invoke(null, [unit1, unit2]);
                                yield return new TestCaseData(unit, baseUnit, parseMethod, convertMethod).SetName(unit.Name);
                            }
                        }
                    }
                }

                IEnumerable<Type> compositions2 = unitType.GetInterfaces().Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICompositeUnit<,,>));
                foreach (var composition in compositions2)
                {
                    var unitType1 = composition.GetGenericArguments()[0];
                    var unitType2 = composition.GetGenericArguments()[1];
                    var unitType3 = composition.GetGenericArguments()[2];

                    if (unitType1 == unitType || unitType2 == unitType || unitType3 == unitType)
                    {
                        continue;
                    }

                    if ((unitType1.IsGenericType && Constants.IntermediateTypes.Contains(unitType1.GetGenericTypeDefinition())) ||
                        (unitType2.IsGenericType && Constants.IntermediateTypes.Contains(unitType2.GetGenericTypeDefinition())) ||
                        (unitType3.IsGenericType && Constants.IntermediateTypes.Contains(unitType3.GetGenericTypeDefinition()))
                       )
                    {
                        continue;
                    }

                    var createMethod = unitType.GetMethodFromBase(nameof(ICompositeUnit<None, None, None>.CreateFrom), Static, unitType1, unitType2, unitType3);

                    if (createMethod == null)
                    {
                        throw new Exception($"[{unitType}] Could not find the create method for {unitType1} and {unitType2} and {unitType3}");
                    }

                    var units1 = (IEnumerable)unitType1.GetPropertyFromBase(nameof(IUnitMetadata<MassUnit>.Units), Static).GetValue(null);
                    var units2 = (IEnumerable)unitType2.GetPropertyFromBase(nameof(IUnitMetadata<MassUnit>.Units), Static).GetValue(null);
                    var units3 = (IEnumerable)unitType3.GetPropertyFromBase(nameof(IUnitMetadata<MassUnit>.Units), Static).GetValue(null);

                    int cases = GetMaxNumberOfCompositeCases(3);

                    foreach (var unit1 in units1.Cast<IUnit>().Take(cases))
                    {
                        foreach (var unit2 in units2.Cast<IUnit>().Take(cases))
                        {
                            foreach (var unit3 in units3.Cast<IUnit>().Take(cases))
                            {
                                var unit = (IUnit)createMethod.Invoke(null, [unit1, unit2, unit3]);
                                yield return new TestCaseData(unit, baseUnit, parseMethod, convertMethod).SetName(unit.Name);
                            }
                        }
                    }
                }

                IEnumerable<Type> compositions3 = unitType.GetInterfaces().Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICompositeUnit<,,,>));
                foreach (var composition in compositions3)
                {
                    var unitType1 = composition.GetGenericArguments()[0];
                    var unitType2 = composition.GetGenericArguments()[1];
                    var unitType3 = composition.GetGenericArguments()[2];
                    var unitType4 = composition.GetGenericArguments()[3];

                    if (unitType1 == unitType || unitType2 == unitType || unitType3 == unitType || unitType4 == unitType)
                    {
                        continue;
                    }

                    if ((unitType1.IsGenericType && Constants.IntermediateTypes.Contains(unitType1.GetGenericTypeDefinition())) ||
                        (unitType2.IsGenericType && Constants.IntermediateTypes.Contains(unitType2.GetGenericTypeDefinition())) ||
                        (unitType3.IsGenericType && Constants.IntermediateTypes.Contains(unitType3.GetGenericTypeDefinition())) ||
                        (unitType4.IsGenericType && Constants.IntermediateTypes.Contains(unitType4.GetGenericTypeDefinition()))
                       )
                    {
                        continue;
                    }

                    var createMethod = unitType.GetMethodFromBase(nameof(ICompositeUnit<None, None, None, None>.CreateFrom), Static, unitType1, unitType2, unitType3, unitType4);

                    if (createMethod == null)
                    {
                        throw new Exception($"[{unitType}] Could not find the create method for {unitType1} and {unitType2} and {unitType3}");
                    }

                    var units1 = (IEnumerable)unitType1.GetPropertyFromBase(nameof(IUnitMetadata<MassUnit>.Units), Static).GetValue(null);
                    var units2 = (IEnumerable)unitType2.GetPropertyFromBase(nameof(IUnitMetadata<MassUnit>.Units), Static).GetValue(null);
                    var units3 = (IEnumerable)unitType3.GetPropertyFromBase(nameof(IUnitMetadata<MassUnit>.Units), Static).GetValue(null);
                    var units4 = (IEnumerable)unitType4.GetPropertyFromBase(nameof(IUnitMetadata<MassUnit>.Units), Static).GetValue(null);

                    int cases = GetMaxNumberOfCompositeCases(4);

                    foreach (var unit1 in units1.Cast<IUnit>().Take(cases))
                    {
                        foreach (var unit2 in units2.Cast<IUnit>().Take(cases))
                        {
                            foreach (var unit3 in units3.Cast<IUnit>().Take(cases))
                            {
                                foreach (var unit4 in units4.Cast<IUnit>().Take(cases))
                                {
                                    var unit = (IUnit)createMethod.Invoke(null, [unit1, unit2, unit3, unit4]);
                                    yield return new TestCaseData(unit, baseUnit, parseMethod, convertMethod).SetName(unit.Name);
                                }
                            }
                        }
                    }
                }
            }
        }

        private static int GetMaxNumberOfCompositeCases(int numberOfCompositeUnits)
        {
#if DEBUG // Skip in debug mode due to long time for test explorer to discover all test cases
            return 1;
#else
            // Get max 10000 cases for composite units
            return (int)Math.Ceiling(Math.Pow(10, 3d / numberOfCompositeUnits));
#endif
        }
    }
}
