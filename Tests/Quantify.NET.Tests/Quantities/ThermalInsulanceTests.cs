using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    public class ThermalInsulanceTests
    {
        [Test]
        public void ThermalInsulance_Default_UsesSIBaseUnit()
        {
            var value = new ThermalInsulance();

            Assert.That(value.Value, Is.Zero);
            Assert.That(value.Unit, Is.EqualTo(ThermalInsulanceUnit.SIBaseUnit));
        }

        [Test]
        public void ThermalInsulance_UnitParse_RoundTrips()
        {
            var unit = ThermalInsulanceUnit.CreateFrom(LengthUnit.Foot, TemperatureDifferenceUnit.DegreesFahrenheit, PowerUnit.Watt);

            Assert.That(ThermalInsulanceUnit.Parse(unit.Abbreviation), Is.SameAs(unit));
        }

        // Sources: NIST SP 811 (1 ft² = 0.09290304 m², °F interval = 5/9 K), 1 cm² = 1E-4 m²
        [TestCase(1, "m", "K", "W", 1, "m", "K", "W")]
        [TestCase(1, "cm", "K", "W", 0.0001, "m", "K", "W")]
        [TestCase(1, "m", "K", "kW", 0.001, "m", "K", "W")]
        [TestCase(1, "m", "°C", "W", 1, "m", "K", "W")]
        [TestCase(1, "ft", "°F", "W", 0.051612800000000004, "m", "K", "W")]
        public void ThermalInsulance_Conversion_CorrectResult(double valueFrom, string lengthFrom, string tempFrom, string powerFrom, double expectedValue, string lengthTo, string tempTo, string powerTo)
        {
            var from = new ThermalInsulance(valueFrom, ThermalInsulanceUnit.CreateFrom(LengthUnit.Parse(lengthFrom), TemperatureDifferenceUnit.Parse(tempFrom), PowerUnit.Parse(powerFrom)));
            var converted = from.ConvertTo(ThermalInsulanceUnit.CreateFrom(LengthUnit.Parse(lengthTo), TemperatureDifferenceUnit.Parse(tempTo), PowerUnit.Parse(powerTo)));

            Assert.That(converted.Value, Is.EqualTo(expectedValue).Within(1E-7).Percent);
            Assert.That(from == converted, Is.True);
            Assert.That(converted.ConvertTo(from.Unit).Value, Is.EqualTo(valueFrom).Within(1E-7).Percent);
        }

        [Test]
        public void ThermalInsulance_Builder_KiloMeterSquaredKelvinPerWatt_IsSIBaseUnit()
        {
            ThermalInsulanceUnit unit = ThermalInsulanceUnit.Kilo.Meter.Squared.Kelvin.Per.Watt;

            Assert.That(unit.ToString(), Is.EqualTo("k.m².K.W⁻¹"));
        }

        [Test]
        public void ThermalInsulance_Builder_MeterSquaredKelvinPerWatt_IsSIBaseUnit()
        {
            ThermalInsulanceUnit unit = ThermalInsulanceUnit.Meter.Squared.Kelvin.Per.Watt;

            Assert.That(unit, Is.EqualTo(ThermalInsulanceUnit.SIBaseUnit));
        }

        [Test]
        public void ThermalInsulance_Arithmetic_CorrectResult()
        {
            var a = ThermalInsulance.Of(10, ThermalInsulanceUnit.SIBaseUnit);

            Assert.That((a * 3).Value, Is.EqualTo(30));
            Assert.That((a / 5).Value, Is.EqualTo(2));
            Assert.That((a - ThermalInsulance.Of(4, ThermalInsulanceUnit.SIBaseUnit)).Value, Is.EqualTo(6));
        }

        [Test]
        public void ThermalInsulance_Comparison_RespectsUnits()
        {
            var a = ThermalInsulance.Of(1, ThermalInsulanceUnit.CreateFrom(LengthUnit.Meter, TemperatureDifferenceUnit.Kelvin, PowerUnit.Parse("mW")));
            var b = ThermalInsulance.Of(1, ThermalInsulanceUnit.SIBaseUnit);

            Assert.That(a > b, Is.True);
        }
    }
}
