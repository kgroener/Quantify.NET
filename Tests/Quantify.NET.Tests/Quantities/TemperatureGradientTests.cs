using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    public class TemperatureGradientTests
    {
        [Test]
        public void TemperatureGradient_Default_UsesSIBaseUnit()
        {
            var value = new TemperatureGradient();

            Assert.That(value.Value, Is.Zero);
            Assert.That(value.Unit, Is.EqualTo(TemperatureGradientUnit.SIBaseUnit));
            Assert.That(TemperatureGradientUnit.SIBaseUnit.Abbreviation, Is.EqualTo("K·m⁻¹"));
        }

        [Test]
        public void TemperatureGradient_UnitParse_RoundTrips()
        {
            var unit = TemperatureGradientUnit.CreateFrom(TemperatureDifferenceUnit.DegreesFahrenheit, LengthUnit.Foot);

            Assert.That(TemperatureGradientUnit.Parse(unit.Abbreviation), Is.SameAs(unit));
        }

        // Sources: NIST SP 811 (1 ft = 0.3048 m, °F interval = 5/9 K), 1 K/km = 0.001 K/m
        [TestCase(1, "K", "m", 1, "K", "m")]
        [TestCase(1, "K", "km", 0.001, "K", "m")]
        [TestCase(1, "K", "cm", 100, "K", "m")]
        [TestCase(1, "°C", "m", 1, "K", "m")]
        [TestCase(1, "°F", "ft", 1.8226888305628464, "K", "m")]
        [TestCase(1, "°F", "ft", 1.8226888305628464, "°C", "m")]
        public void TemperatureGradient_Conversion_CorrectResult(double valueFrom, string tempFrom, string lengthFrom, double expectedValue, string tempTo, string lengthTo)
        {
            var from = new TemperatureGradient(valueFrom, TemperatureGradientUnit.CreateFrom(TemperatureDifferenceUnit.Parse(tempFrom), LengthUnit.Parse(lengthFrom)));
            var converted = from.ConvertTo(TemperatureGradientUnit.CreateFrom(TemperatureDifferenceUnit.Parse(tempTo), LengthUnit.Parse(lengthTo)));

            Assert.That(converted.Value, Is.EqualTo(expectedValue).Within(1E-7).Percent);
            Assert.That(from == converted, Is.True);
            Assert.That(converted.ConvertTo(from.Unit).Value, Is.EqualTo(valueFrom).Within(1E-7).Percent);
        }

        [Test]
        public void TemperatureGradient_Arithmetic_CorrectResult()
        {
            var a = TemperatureGradient.Of(10, TemperatureGradientUnit.SIBaseUnit);

            Assert.That((a * 3).Value, Is.EqualTo(30));
            Assert.That((a / 5).Value, Is.EqualTo(2));
            Assert.That((a + TemperatureGradient.Of(5, TemperatureGradientUnit.SIBaseUnit)).Value, Is.EqualTo(15));
        }

        [Test]
        public void TemperatureGradient_Comparison_RespectsUnits()
        {
            var a = TemperatureGradient.Of(1, TemperatureGradientUnit.CreateFrom(TemperatureDifferenceUnit.Kelvin, LengthUnit.Parse("cm")));
            var b = TemperatureGradient.Of(1, TemperatureGradientUnit.SIBaseUnit);

            Assert.That(a > b, Is.True);
        }
    }
}
