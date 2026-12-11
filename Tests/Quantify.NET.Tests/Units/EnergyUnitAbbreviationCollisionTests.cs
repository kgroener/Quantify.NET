using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Units
{
    /// <summary>
    /// 'hp·h' is both the horsepower hour (power × time) and the hectopond hand (force × length).
    /// Units are interned by abbreviation in static state, so the outcome depends on which interpretation is created first.
    /// Each scenario therefore runs against a freshly loaded copy of the library to control that order.
    /// </summary>
    public class EnergyUnitAbbreviationCollisionTests
    {
        private const double HorsepowerHourInJoule = 23303121d / 31250d * 3600d;
        private const double HectopondHandInJoule = 0.980665 * 0.1016;

        [TestCase(nameof(HorsepowerHourCollisionScenarios.HectopondHandFirst))]
        [TestCase(nameof(HorsepowerHourCollisionScenarios.HorsepowerHourFirst))]
        public void HorsepowerHourAndHectopondHand_KeepTheirOwnConversion(string scenario)
        {
            var result = RunIsolated(scenario);

            Assert.Multiple(() =>
            {
                Assert.That(result["PowerTimeInJoule"], Is.EqualTo(HorsepowerHourInJoule).Within(1e-9).Percent);
                Assert.That(result["PowerTimeProductInJoule"], Is.EqualTo(HorsepowerHourInJoule).Within(1e-9).Percent);
                Assert.That(result["ForceLengthInJoule"], Is.EqualTo(HectopondHandInJoule).Within(1e-9).Percent);
                Assert.That(result["ForceLengthProductInJoule"], Is.EqualTo(HectopondHandInJoule).Within(1e-9).Percent);
                Assert.That(result["PowerTimeName"], Is.EqualTo("horsepower hour"));
                Assert.That(result["ForceLengthName"], Is.EqualTo("hectopond hand"));
                Assert.That(result["UnitsAreEqual"], Is.False);
            });
        }

        [TestCase(nameof(HorsepowerHourCollisionScenarios.HectopondHandFirst))]
        [TestCase(nameof(HorsepowerHourCollisionScenarios.HorsepowerHourFirst))]
        public void HorsepowerHourAndHectopondHand_ResolveTheirOwnComponents(string scenario)
        {
            var result = RunIsolated(scenario);

            Assert.Multiple(() =>
            {
                Assert.That(result["PowerTimeComponents"], Is.EqualTo("hp (PowerUnit), h (TimeUnit)"));
                Assert.That(result["PowerTimeHasForceLengthComponents"], Is.False);
                Assert.That(result["ForceLengthComponents"], Is.EqualTo("hp (ForceUnit), h (LengthUnit)"));
                Assert.That(result["ForceLengthHasPowerTimeComponents"], Is.False);
            });
        }

        [TestCase(nameof(HorsepowerHourCollisionScenarios.HectopondHandFirst))]
        [TestCase(nameof(HorsepowerHourCollisionScenarios.HorsepowerHourFirst))]
        public void ParsingHpH_PrefersHorsepowerHour_RegardlessOfCreationOrder(string scenario)
        {
            var result = RunIsolated(scenario);

            Assert.Multiple(() =>
            {
                Assert.That(result["ParsedInJoule"], Is.EqualTo(HorsepowerHourInJoule).Within(1e-9).Percent);
                Assert.That(result["ParsedIsPowerTime"], Is.True);
                Assert.That(result["ParsedQuantityInJoule"], Is.EqualTo(2 * HorsepowerHourInJoule).Within(1e-9).Percent);
            });
        }

        private static IReadOnlyDictionary<string, object> RunIsolated(string scenario)
        {
            var context = new IsolatedLoadContext();
            try
            {
                var testAssembly = context.LoadFromAssemblyPath(typeof(HorsepowerHourCollisionScenarios).Assembly.Location);
                var scenarios = testAssembly.GetType(typeof(HorsepowerHourCollisionScenarios).FullName!, throwOnError: true)!;
                Assert.That(scenarios, Is.Not.SameAs(typeof(HorsepowerHourCollisionScenarios)), "The scenario must run against an isolated copy of the library");

                var method = scenarios.GetMethod(scenario, BindingFlags.Public | BindingFlags.Static)!;
                return (IReadOnlyDictionary<string, object>)method.Invoke(null, null)!;
            }
            finally
            {
                context.Unload();
            }
        }

        /// <summary>
        /// Loads this test assembly and the library again, so their static state is fresh. Other assemblies are shared.
        /// </summary>
        private sealed class IsolatedLoadContext() : AssemblyLoadContext(isCollectible: true)
        {
            protected override Assembly? Load(AssemblyName assemblyName)
            {
                var library = typeof(EnergyUnit).Assembly;
                return assemblyName.Name == library.GetName().Name ? LoadFromAssemblyPath(library.Location) : null;
            }
        }
    }

    /// <summary>
    /// Scenarios executed inside an isolated load context, see <see cref="EnergyUnitAbbreviationCollisionTests"/>.
    /// Results only contain primitive values, so they can be passed back to the default load context.
    /// </summary>
    internal static class HorsepowerHourCollisionScenarios
    {
        public static Dictionary<string, object> HectopondHandFirst()
        {
            var result = new Dictionary<string, object>();
            AddForceLength(result);
            AddPowerTime(result);
            AddParsed(result);
            return result;
        }

        public static Dictionary<string, object> HorsepowerHourFirst()
        {
            var result = new Dictionary<string, object>();
            AddPowerTime(result);
            AddParsed(result);
            AddForceLength(result);
            return result;
        }

        private static void AddForceLength(Dictionary<string, object> result)
        {
            var hectopond = ForceUnit.Parse("hp", CultureInfo.InvariantCulture);

            // The product simplifies the unit, which also exercises the simplification cache
            var product = new Force(1, hectopond) * new Length(1, LengthUnit.Hand);
            var unit = EnergyUnit.CreateFrom(hectopond, LengthUnit.Hand);

            result["ForceLengthProductInJoule"] = product.ConvertTo(EnergyUnit.Joule).Value;
            result["ForceLengthInJoule"] = new Energy(1, unit).ConvertTo(EnergyUnit.Joule).Value;
            result["ForceLengthName"] = unit.Name;
            result["ForceLengthComponents"] = unit.TryGetComponents(out ForceUnit? force, out LengthUnit? length)
                ? $"{force.Abbreviation} ({force.GetType().Name}), {length.Abbreviation} ({length.GetType().Name})"
                : "none";
            result["ForceLengthHasPowerTimeComponents"] = unit.TryGetComponents(out PowerUnit? _, out TimeUnit? _);
            CompareUnits(result);
        }

        private static void AddPowerTime(Dictionary<string, object> result)
        {
            var product = new Power(1, PowerUnit.Horsepower) * new Time(1, TimeUnit.Hour);
            var unit = EnergyUnit.CreateFrom(PowerUnit.Horsepower, TimeUnit.Hour);

            result["PowerTimeProductInJoule"] = product.ConvertTo(EnergyUnit.Joule).Value;
            result["PowerTimeInJoule"] = new Energy(1, unit).ConvertTo(EnergyUnit.Joule).Value;
            result["PowerTimeName"] = unit.Name;
            result["PowerTimeComponents"] = unit.TryGetComponents(out PowerUnit? power, out TimeUnit? time)
                ? $"{power.Abbreviation} ({power.GetType().Name}), {time.Abbreviation} ({time.GetType().Name})"
                : "none";
            result["PowerTimeHasForceLengthComponents"] = unit.TryGetComponents(out ForceUnit? _, out LengthUnit? _);
            CompareUnits(result);
        }

        private static void AddParsed(Dictionary<string, object> result)
        {
            var parsed = EnergyUnit.Parse("hp·h", CultureInfo.InvariantCulture);

            result["ParsedInJoule"] = new Energy(1, parsed).ConvertTo(EnergyUnit.Joule).Value;
            result["ParsedIsPowerTime"] = parsed.Equals(EnergyUnit.CreateFrom(PowerUnit.Horsepower, TimeUnit.Hour));
            result["ParsedQuantityInJoule"] = Energy.Parse("2 hp·h", CultureInfo.InvariantCulture).ConvertTo(EnergyUnit.Joule).Value;
        }

        private static void CompareUnits(Dictionary<string, object> result)
        {
            if (result.ContainsKey("PowerTimeName") && result.ContainsKey("ForceLengthName"))
            {
                var hectopond = ForceUnit.Parse("hp", CultureInfo.InvariantCulture);
                result["UnitsAreEqual"] = EnergyUnit.CreateFrom(hectopond, LengthUnit.Hand).Equals(EnergyUnit.CreateFrom(PowerUnit.Horsepower, TimeUnit.Hour));
            }
        }
    }
}
