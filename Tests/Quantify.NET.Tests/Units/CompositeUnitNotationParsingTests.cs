using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Tests.Units
{
    /// <summary>
    /// Composite units must parse in the fraction notations produced by the <c>f</c> format (e.g. <c>W/(m·K)</c>) and in the
    /// common engineering notation where all terms after the solidus are in the denominator (e.g. <c>W/m·K</c>).
    /// </summary>
    public class CompositeUnitNotationParsingTests
    {
        private const BindingFlags Static = BindingFlags.Static | BindingFlags.Public;

        public static IEnumerable<TestCaseData> GetCompositeSIBaseUnits()
        {
            foreach (var unitType in typeof(Unit<>).Assembly.GetTypes().OrderBy(t => t.Name))
            {
                if (!unitType.IsClass || unitType.Namespace != "Quantify.NET.Quantities.Units" || !unitType.Name.EndsWith("Unit"))
                {
                    continue;
                }

                if (unitType.GetProperty(nameof(IUnitMetadata<>.SIBaseUnit), Static)?.GetValue(null) is not IUnit unit || !unit.Abbreviation.Contains('·'))
                {
                    continue;
                }

                var parseMethod = unitType.GetMethodFromBase("Parse", Static, typeof(string), typeof(IFormatProvider));
                yield return new TestCaseData(unit, parseMethod).SetName($"{{m}} {unitType.Name} {unit.Abbreviation}");
            }
        }

        [TestCaseSource(nameof(GetCompositeSIBaseUnits))]
        [Parallelizable]
        public void FractionFormats_ParseBack(IUnit unit, MethodInfo parseMethod)
        {
            Assert.Multiple(() =>
            {
                foreach (var format in new[] { "f", "af", "af*", "a", "*" })
                {
                    var formatted = ((IFormattable)unit).ToString(format, CultureInfo.InvariantCulture);
                    Assert.That(Parse(parseMethod, formatted), Is.EqualTo(unit), $"format '{format}': {formatted}");
                }
            });
        }

        [TestCaseSource(nameof(GetCompositeSIBaseUnits))]
        [Parallelizable]
        public void DenominatorNotations_Parse(IUnit unit, MethodInfo parseMethod)
        {
            var fraction = ((IFormattable)unit).ToString("f", CultureInfo.InvariantCulture);
            var solidus = fraction.IndexOf('/');
            if (solidus < 0)
            {
                Assert.Pass($"{fraction} has no denominator");
            }

            var numerator = fraction[..solidus];
            var denominator = fraction[(solidus + 1)..].Trim('(', ')');

            Assert.Multiple(() =>
            {
                foreach (var notation in new[]
                {
                    $"{numerator}/{denominator}",
                    $"{numerator}/{denominator.Replace('·', '.')}",
                    $"{numerator}/{denominator.Replace("·", "/")}",
                    $"{numerator}/({denominator.Replace('·', '.')})",
                })
                {
                    Assert.That(Parse(parseMethod, notation), Is.EqualTo(unit), notation);
                }
            });
        }

        [Test]
        public void GroupedDenominator_DoesNotOverrideStrictReading()
        {
            Assert.Multiple(() =>
            {
                // K·m/W is a valid thermal resistivity, so it must not be read as K/(m·W)
                Assert.That(ThermalResistivityUnit.Parse("K.m/W", CultureInfo.InvariantCulture), Is.EqualTo(ThermalResistivityUnit.SIBaseUnit));

                // W·K/m is not a thermal conductivity
                Assert.That(ThermalConductivityUnit.TryParse("W.K/m", CultureInfo.InvariantCulture, out _), Is.False);

                // m/s·s is m (strictly) or m/s² (grouped), neither is a velocity
                Assert.That(VelocityUnit.TryParse("m/s.s", CultureInfo.InvariantCulture, out _), Is.False);
            });
        }

        [Test]
        public void ParenthesizedNumerator_Parses()
        {
            Assert.Multiple(() =>
            {
                Assert.That(PressureUnit.Parse("(kg)/(m.s^2)", CultureInfo.InvariantCulture), Is.EqualTo(PressureUnit.Parse("kg·m⁻¹·s⁻²", CultureInfo.InvariantCulture)));
                Assert.That(FrequencyUnit.Parse("1/(s)", CultureInfo.InvariantCulture), Is.EqualTo(FrequencyUnit.Per.Second));
            });
        }

        [TestCase("ThermalConductivityUnit", "watt per meter Kelvin")]
        [TestCase("SpecificHeatCapacityUnit", "joule per Kelvin kilogram")]
        [TestCase("RadianceUnit", "watt per steradian meter squared")]
        [TestCase("ReactionRateUnit", "mole per meter cubed second")]
        [TestCase("PermeabilityUnit", "kilogram meter per second squared ampere squared")]
        [TestCase("MagneticFluxUnit", "kilogram meter squared per second squared ampere")]
        public void CompoundDenominator_NamedWithSinglePer(string unitType, string expectedName)
        {
            var type = typeof(Unit<>).Assembly.GetType($"Quantify.NET.Quantities.Units.{unitType}", throwOnError: true)!;
            var unit = (IUnit)type.GetProperty(nameof(IUnitMetadata<>.SIBaseUnit), Static)!.GetValue(null)!;

            Assert.That(unit.Name, Is.EqualTo(expectedName));
        }

        private static IUnit Parse(MethodInfo parseMethod, string input)
        {
            try
            {
                return (IUnit)parseMethod.Invoke(null, [input, CultureInfo.InvariantCulture]);
            }
            catch (TargetInvocationException e) when (e.InnerException is ArgumentException)
            {
                return null;
            }
        }
    }
}
