using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    public class ThermalResistivityTests
    {
        [Test]
        public void ThermalResistivity_Default_UsesSIBaseUnit()
        {
            var value = new ThermalResistivity();

            Assert.That(value.Value, Is.Zero);
            Assert.That(value.Unit, Is.EqualTo(ThermalResistivityUnit.SIBaseUnit));
        }

        [Test]
        public void ThermalResistivity_UnitParse_RoundTrips()
        {
            var unit = ThermalResistivityUnit.CreateFrom(TemperatureDifferenceUnit.Kelvin, LengthUnit.Parse("cm"), PowerUnit.Watt);

            Assert.That(ThermalResistivityUnit.Parse(unit.Abbreviation), Is.SameAs(unit));
        }

        // Sources: NIST SP 811 (1 ft = 0.3048 m, °F interval = 5/9 K), resistivity is reciprocal of conductivity: 1 K·m/W = 1 / (1 W/(m·K))
        [TestCase(1, "K", "m", "W", 1, "K", "m", "W")]
        [TestCase(1, "K", "cm", "W", 0.01, "K", "m", "W")]
        [TestCase(1, "K", "m", "kW", 0.001, "K", "m", "W")]
        [TestCase(1, "°C", "m", "W", 1, "K", "m", "W")]
        [TestCase(1, "°F", "ft", "W", 0.16933333333333334, "K", "m", "W")]
        public void ThermalResistivity_Conversion_CorrectResult(double valueFrom, string tempFrom, string lengthFrom, string powerFrom, double expectedValue, string tempTo, string lengthTo, string powerTo)
        {
            var from = new ThermalResistivity(valueFrom, ThermalResistivityUnit.CreateFrom(TemperatureDifferenceUnit.Parse(tempFrom), LengthUnit.Parse(lengthFrom), PowerUnit.Parse(powerFrom)));
            var converted = from.ConvertTo(ThermalResistivityUnit.CreateFrom(TemperatureDifferenceUnit.Parse(tempTo), LengthUnit.Parse(lengthTo), PowerUnit.Parse(powerTo)));

            Assert.That(converted.Value, Is.EqualTo(expectedValue).Within(1E-7).Percent);
            Assert.That(from == converted, Is.True);
            Assert.That(converted.ConvertTo(from.Unit).Value, Is.EqualTo(valueFrom).Within(1E-7).Percent);
        }

        [Test]
        public void ThermalResistivity_Arithmetic_CorrectResult()
        {
            var a = ThermalResistivity.Of(10, ThermalResistivityUnit.SIBaseUnit);

            Assert.That((a * 3).Value, Is.EqualTo(30));
            Assert.That((a / 5).Value, Is.EqualTo(2));
            Assert.That((a + ThermalResistivity.Of(5, ThermalResistivityUnit.SIBaseUnit)).Value, Is.EqualTo(15));
        }

        [Test]
        public void ThermalResistivity_Comparison_RespectsUnits()
        {
            var a = ThermalResistivity.Of(1, ThermalResistivityUnit.CreateFrom(TemperatureDifferenceUnit.Kelvin, LengthUnit.Meter, PowerUnit.Parse("mW")));
            var b = ThermalResistivity.Of(1, ThermalResistivityUnit.SIBaseUnit);

            Assert.That(a > b, Is.True);
        }
    }
}
