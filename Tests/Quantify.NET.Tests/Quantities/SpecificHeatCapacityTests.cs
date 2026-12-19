using System.Globalization;
using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    public class SpecificHeatCapacityTests
    {
        [TestCase("kcal/(lb.°F)", "kcal", "°F", "lb")]
        [TestCase("kcal/lb/°F", "kcal", "°F", "lb")]
        [TestCase("kcal/lb.°F", "kcal", "°F", "lb")]
        [TestCase("kcal.lb^-1.°F^-1", "kcal", "°F", "lb")]
        [TestCase("Btu/(lb·°F)", "Btu", "°F", "lb")]
        [TestCase("J/(kg.K)", "J", "K", "kg")]
        public void SpecificHeatCapacity_UnitParse_Valid(string input, string heat, string temperature, string mass)
        {
            var expected = SpecificHeatCapacityUnit.CreateFrom(HeatUnit.Parse(heat), TemperatureDifferenceUnit.Parse(temperature), MassUnit.Parse(mass));

            Assert.That(SpecificHeatCapacityUnit.Parse(input, CultureInfo.InvariantCulture), Is.SameAs(expected));
        }

        // Mass and temperature in the numerator cancel against the denominator, so these are energies, not heat capacities
        [TestCase("kcal.lb.°F/(kg.K)")]
        [TestCase("J.kg/K")]
        public void SpecificHeatCapacity_UnitTryParse_WrongDimensions_ReturnsFalse(string input)
        {
            Assert.That(SpecificHeatCapacityUnit.TryParse(input, CultureInfo.InvariantCulture, out var unit), Is.False);
            Assert.That(unit, Is.Null);
        }

        [Test]
        public void SpecificHeatCapacity_Default_UsesSIBaseUnit()
        {
            var value = new SpecificHeatCapacity();

            Assert.That(value.Value, Is.Zero);
            Assert.That(value.Unit, Is.EqualTo(SpecificHeatCapacityUnit.SIBaseUnit));
        }

        [Test]
        public void SpecificHeatCapacity_UnitParse_RoundTrips()
        {
            var unit = SpecificHeatCapacityUnit.CreateFrom(HeatUnit.Calorie, TemperatureDifferenceUnit.Kelvin, MassUnit.Gram);

            Assert.That(SpecificHeatCapacityUnit.Parse(unit.Abbreviation), Is.SameAs(unit));
        }

        // Sources: Engineering Toolbox / NIST: 1 cal/(g·K) = 4184 J/(kg·K) (thermochemical calorie);
        // 1 Btu/(lb·°F) = 4186.8 J/(kg·K) (international table); water is ~4.18 kJ/(kg·K)
        [TestCase(1, "J", "K", "kg", 1, "J", "K", "kg")]
        [TestCase(1, "kJ", "K", "kg", 1000, "J", "K", "kg")]
        [TestCase(1, "J", "K", "g", 1000, "J", "K", "kg")]
        [TestCase(1, "cal", "K", "g", 4184, "J", "K", "kg")]
        [TestCase(1, "J", "°C", "kg", 1, "J", "K", "kg")]
        [TestCase(4184, "J", "K", "kg", 1, "cal", "K", "g")]
        public void SpecificHeatCapacity_Conversion_CorrectResult(double valueFrom, string heatFrom, string tempFrom, string massFrom, double expectedValue, string heatTo, string tempTo, string massTo)
        {
            var from = new SpecificHeatCapacity(valueFrom, SpecificHeatCapacityUnit.CreateFrom(HeatUnit.Parse(heatFrom), TemperatureDifferenceUnit.Parse(tempFrom), MassUnit.Parse(massFrom)));
            var converted = from.ConvertTo(SpecificHeatCapacityUnit.CreateFrom(HeatUnit.Parse(heatTo), TemperatureDifferenceUnit.Parse(tempTo), MassUnit.Parse(massTo)));

            Assert.That(converted.Value, Is.EqualTo(expectedValue).Within(1E-6).Percent);
            Assert.That(from == converted, Is.True);
            Assert.That(converted.ConvertTo(from.Unit).Value, Is.EqualTo(valueFrom).Within(1E-7).Percent);
        }

        [Test]
        public void SpecificHeatCapacity_BtuPerPoundFahrenheit_MatchesReference()
        {
            var value = SpecificHeatCapacity.Of(1, SpecificHeatCapacityUnit.CreateFrom(HeatUnit.Btu, TemperatureDifferenceUnit.DegreesFahrenheit, MassUnit.Pound));

            Assert.That(value.ConvertTo(SpecificHeatCapacityUnit.SIBaseUnit).Value, Is.EqualTo(4186.8).Within(0.01).Percent);
        }

        [Test]
        public void SpecificHeatCapacity_Arithmetic_CorrectResult()
        {
            var a = SpecificHeatCapacity.Of(10, SpecificHeatCapacityUnit.SIBaseUnit);

            Assert.That((a * 3).Value, Is.EqualTo(30));
            Assert.That((a / 5).Value, Is.EqualTo(2));
            Assert.That((a - SpecificHeatCapacity.Of(4, SpecificHeatCapacityUnit.SIBaseUnit)).Value, Is.EqualTo(6));
        }

        [Test]
        public void SpecificHeatCapacity_Comparison_RespectsUnits()
        {
            var a = SpecificHeatCapacity.Of(1, SpecificHeatCapacityUnit.CreateFrom(HeatUnit.Calorie, TemperatureDifferenceUnit.Kelvin, MassUnit.Gram));
            var b = SpecificHeatCapacity.Of(1, SpecificHeatCapacityUnit.SIBaseUnit);

            Assert.That(a > b, Is.True);
        }
    }
}
