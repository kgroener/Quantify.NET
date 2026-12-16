using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Benchmarks.Benchmarks
{
    /// <summary>
    /// Category of units used to select benchmark inputs.
    /// </summary>
    public enum UnitKind
    {
        /// <summary>Declared units without a metric prefix (e.g. m, lb).</summary>
        Simple,

        /// <summary>Declared units with a metric prefix (e.g. km, mg).</summary>
        Prefixed,

        /// <summary>Units composed of other units (e.g. kg.m⁻³).</summary>
        Composite,

        /// <summary>A random mix of all of the above.</summary>
        Mixed,
    }

    /// <summary>
    /// Provides random unit selections for benchmarks, including composite units where possible.
    /// </summary>
    internal static class BenchmarkUnits
    {
        private const int MAX_COMPOSITE_ATTEMPTS = 1024;

        private static readonly string[] MetricPrefixNames =
        [
            "quetta", "ronna", "yotta", "zetta", "exa", "peta", "tera", "giga", "mega", "kilo", "hecto", "deca", "deka",
            "deci", "centi", "milli", "micro", "nano", "pico", "femto", "atto", "zepto", "yocto", "ronto", "quecto",
        ];

        public static UnitKind[] AllKinds { get; } = Enum.GetValues<UnitKind>();

        public static TUnit[] GetRandomUnits<TUnit>(Random random, int count, UnitKind kind = UnitKind.Mixed)
            where TUnit : class, IUnit<TUnit>, IUnitMetadata<TUnit>
        {
            var candidates = GetCandidates<TUnit>(random, count, kind).Distinct().ToArray();
            if (candidates.Length == 0)
            {
                candidates = [TUnit.BaseUnit];
            }

            return random.GetItems(candidates, count);
        }

        private static IEnumerable<TUnit> GetCandidates<TUnit>(Random random, int count, UnitKind kind)
            where TUnit : class, IUnit<TUnit>, IUnitMetadata<TUnit>
        {
            return kind switch
            {
                UnitKind.Simple => TUnit.RegisteredUnits.Where(u => !IsComposite(u) && !IsPrefixed(u)),
                UnitKind.Prefixed => TUnit.RegisteredUnits.Where(u => !IsComposite(u) && IsPrefixed(u)),
                UnitKind.Composite => TUnit.RegisteredUnits.Where(IsComposite).Concat(CreateRandomCompositeUnits<TUnit>(random, count)),
                _ => TUnit.RegisteredUnits.Concat(CreateRandomCompositeUnits<TUnit>(random, count)),
            };
        }


        private static readonly SearchValues<char> CompositeChars = SearchValues.Create(".⁻⁰¹²³⁴⁵⁶⁷⁸⁹/");
        private static bool IsComposite(IUnit unit)
        {
            return unit.Abbreviation.AsSpan().IndexOfAny(CompositeChars) >= 0;
        }

        private static bool IsPrefixed(IUnit unit)
        {
            return MetricPrefixNames.Any(p => unit.Name.StartsWith(p, StringComparison.OrdinalIgnoreCase) && unit.Name.Length > p.Length);
        }

        private static IEnumerable<TUnit> CreateRandomCompositeUnits<TUnit>(Random random, int count)
            where TUnit : class
        {
            var factories = typeof(TUnit)
                .GetMethods(BindingFlags.Public | BindingFlags.Static)
                .Where(m => m.Name == "CreateFrom" && m.ReturnType == typeof(TUnit))
                .Select(m => (Method: m, Components: m.GetParameters().Select(p => GetUnits(p.ParameterType)).ToArray()))
                .Where(f => f.Components.Length > 0 && f.Components.All(c => c.Length > 0))
                .ToArray();

            if (factories.Length == 0)
            {
                yield break;
            }

            var created = 0;
            for (var attempt = 0; attempt < MAX_COMPOSITE_ATTEMPTS && created < count; attempt++)
            {
                var (method, components) = factories[random.Next(factories.Length)];
                var args = components.Select(c => c[random.Next(c.Length)]).ToArray();

                TUnit? unit;
                try
                {
                    unit = method.Invoke(null, args) as TUnit;
                }
                catch (TargetInvocationException)
                {
                    continue;
                }

                if (unit is not null)
                {
                    created++;
                    yield return unit;
                }
            }
        }

        private static object[] GetUnits(Type unitType)
        {
            var property = unitType.GetProperty("Units", BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);
            return property?.GetValue(null) is Array units
                ? [.. units.Cast<object>()]
                : [];
        }
    }
}
