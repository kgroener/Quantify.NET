using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    public class ThermalConductivityTests
    {
        [Test]
        public void ThermalConductivity_Default_UsesSIBaseUnit()
        {
            var value = new ThermalConductivity();

            Assert.That(value.Value, Is.Zero);
            Assert.That(value.Unit, Is.EqualTo(ThermalConductivityUnit.SIBaseUnit));
            Assert.That(ThermalConductivityUnit.SIBaseUnit.Abbreviation, Is.EqualTo("W.m⁻¹.K⁻¹"));
        }

        [Test]
        public void ThermalConductivity_UnitParse_RoundTrips()
        {
            var unit = ThermalConductivityUnit.CreateFrom(PowerUnit.Watt, LengthUnit.Parse("cm"), TemperatureDifferenceUnit.Kelvin);

            Assert.That(ThermalConductivityUnit.Parse(unit.Abbreviation), Is.SameAs(unit));
        }

        // Sources: NIST SP 811 (1 ft = 0.3048 m, °F interval = 5/9 K), 1 W/(cm·K) = 100 W/(m·K)
        [TestCase(1, "W", "m", "K", 1, "W", "m", "K")]
        [TestCase(1, "W", "cm", "K", 100, "W", "m", "K")]
        [TestCase(1, "kW", "m", "K", 1000, "W", "m", "K")]
        [TestCase(1, "mW", "mm", "K", 1, "W", "m", "K")]
        [TestCase(1, "W", "m", "°C", 1, "W", "m", "K")]
        [TestCase(1, "W", "ft", "°F", 5.905511811023622, "W", "m", "K")]
        public void ThermalConductivity_Conversion_CorrectResult(double valueFrom, string powerFrom, string lengthFrom, string tempFrom, double expectedValue, string powerTo, string lengthTo, string tempTo)
        {
            var from = new ThermalConductivity(valueFrom, ThermalConductivityUnit.CreateFrom(PowerUnit.Parse(powerFrom), LengthUnit.Parse(lengthFrom), TemperatureDifferenceUnit.Parse(tempFrom)));
            var converted = from.ConvertTo(ThermalConductivityUnit.CreateFrom(PowerUnit.Parse(powerTo), LengthUnit.Parse(lengthTo), TemperatureDifferenceUnit.Parse(tempTo)));

            Assert.That(converted.Value, Is.EqualTo(expectedValue).Within(1E-7).Percent);
            Assert.That(from == converted, Is.True);
            Assert.That(converted.ConvertTo(from.Unit).Value, Is.EqualTo(valueFrom).Within(1E-7).Percent);
        }

        [Test]
        public void ThermalConductivity_Arithmetic_CorrectResult()
        {
            var a = ThermalConductivity.Of(10, ThermalConductivityUnit.SIBaseUnit);

            Assert.That((a * 3).Value, Is.EqualTo(30));
            Assert.That((a / 5).Value, Is.EqualTo(2));
            Assert.That((a + ThermalConductivity.Of(5, ThermalConductivityUnit.SIBaseUnit)).Value, Is.EqualTo(15));
        }

        [Test]
        public void ThermalConductivity_Comparison_RespectsUnits()
        {
            var a = ThermalConductivity.Of(1, ThermalConductivityUnit.CreateFrom(PowerUnit.Watt, LengthUnit.Parse("cm"), TemperatureDifferenceUnit.Kelvin));
            var b = ThermalConductivity.Of(1, ThermalConductivityUnit.SIBaseUnit);

            Assert.That(a > b, Is.True);
        }
    }
}
