using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    public class ThermalResistanceTests
    {
        [Test]
        public void ThermalResistance_Default_UsesSIBaseUnit()
        {
            var value = new ThermalResistance();

            Assert.That(value.Value, Is.Zero);
            Assert.That(value.Unit, Is.EqualTo(ThermalResistanceUnit.SIBaseUnit));
            Assert.That(ThermalResistanceUnit.SIBaseUnit.Abbreviation, Is.EqualTo("K·W⁻¹"));
        }

        [Test]
        public void ThermalResistance_UnitParse_RoundTrips()
        {
            var unit = ThermalResistanceUnit.CreateFrom(TemperatureDifferenceUnit.DegreesFahrenheit, PowerUnit.Watt);

            Assert.That(ThermalResistanceUnit.Parse(unit.Abbreviation), Is.SameAs(unit));
        }

        // Sources: NIST SP 811 (°F interval = 5/9 K), SI prefixes (BIPM SI brochure), 1 hp = 745.69987158 W
        [TestCase(1, "K", "W", 1, "K", "W")]
        [TestCase(1, "K", "kW", 0.001, "K", "W")]
        [TestCase(1, "K", "mW", 1000, "K", "W")]
        [TestCase(1, "°C", "W", 1, "K", "W")]
        [TestCase(1, "°F", "W", 0.5555555555555556, "K", "W")]
        [TestCase(1, "K", "hp", 0.0013410220888, "K", "W")]
        public void ThermalResistance_Conversion_CorrectResult(double valueFrom, string tempFrom, string powerFrom, double expectedValue, string tempTo, string powerTo)
        {
            var from = new ThermalResistance(valueFrom, ThermalResistanceUnit.CreateFrom(TemperatureDifferenceUnit.Parse(tempFrom), PowerUnit.Parse(powerFrom)));
            var converted = from.ConvertTo(ThermalResistanceUnit.CreateFrom(TemperatureDifferenceUnit.Parse(tempTo), PowerUnit.Parse(powerTo)));

            Assert.That(converted.Value, Is.EqualTo(expectedValue).Within(1E-5).Percent);
            Assert.That(from == converted, Is.True);
            Assert.That(converted.ConvertTo(from.Unit).Value, Is.EqualTo(valueFrom).Within(1E-7).Percent);
        }

        [Test]
        public void ThermalResistance_Arithmetic_CorrectResult()
        {
            var a = ThermalResistance.Of(10, ThermalResistanceUnit.SIBaseUnit);

            Assert.That((a * 3).Value, Is.EqualTo(30));
            Assert.That((a / 5).Value, Is.EqualTo(2));
            Assert.That((a + ThermalResistance.Of(5, ThermalResistanceUnit.SIBaseUnit)).Value, Is.EqualTo(15));
        }

        [Test]
        public void ThermalResistance_Comparison_RespectsUnits()
        {
            var a = ThermalResistance.Of(1, ThermalResistanceUnit.CreateFrom(TemperatureDifferenceUnit.Kelvin, PowerUnit.Parse("mW")));
            var b = ThermalResistance.Of(1, ThermalResistanceUnit.SIBaseUnit);

            Assert.That(a > b, Is.True);
        }
    }
}
