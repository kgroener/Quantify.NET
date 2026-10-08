using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    public class RadianceTests
    {
        [Test]
        public void Radiance_Default_UsesSIBaseUnit()
        {
            var value = new Radiance();

            Assert.That(value.Value, Is.Zero);
            Assert.That(value.Unit, Is.EqualTo(RadianceUnit.SIBaseUnit));
        }

        [Test]
        public void Radiance_SIBaseUnit_IsWattPerSteradianPerSquareMeter()
        {
            Assert.That(RadianceUnit.SIBaseUnit.Abbreviation, Is.EqualTo("W.sr⁻¹.m⁻²"));
        }

        [Test]
        public void Radiance_UnitParse_RoundTrips()
        {
            var unit = RadianceUnit.CreateFrom(PowerUnit.Watt, SolidAngleUnit.Steradian, LengthUnit.Parse("cm"));

            Assert.That(RadianceUnit.Parse(unit.Abbreviation), Is.SameAs(unit));
        }

        // Sources: SI brochure (W·sr⁻¹·m⁻²), 1 cm² = 1E-4 m², 1 ft = 0.3048 m (NIST SP 811)
        [TestCase(1, "W", "sr", "m", 1, "W", "sr", "m")]
        [TestCase(1, "W", "sr", "cm", 10000, "W", "sr", "m")]
        [TestCase(1, "mW", "sr", "mm", 1000, "W", "sr", "m")]
        [TestCase(1, "kW", "sr", "m", 1000, "W", "sr", "m")]
        [TestCase(1, "W", "sr", "ft", 10.763910416709722, "W", "sr", "m")]
        public void Radiance_Conversion_CorrectResult(double valueFrom, string powerFrom, string angleFrom, string lengthFrom, double expectedValue, string powerTo, string angleTo, string lengthTo)
        {
            var from = new Radiance(valueFrom, RadianceUnit.CreateFrom(PowerUnit.Parse(powerFrom), SolidAngleUnit.Parse(angleFrom), LengthUnit.Parse(lengthFrom)));
            var toUnit = RadianceUnit.CreateFrom(PowerUnit.Parse(powerTo), SolidAngleUnit.Parse(angleTo), LengthUnit.Parse(lengthTo));
            var converted = from.ConvertTo(toUnit);

            Assert.That(converted.Value, Is.EqualTo(expectedValue).Within(1E-7).Percent);
            Assert.That(from == converted, Is.True);

            var back = converted.ConvertTo(from.Unit);
            Assert.That(back.Value, Is.EqualTo(valueFrom).Within(1E-7).Percent);
        }

        [Test]
        public void Radiance_Arithmetic_CorrectResult()
        {
            var a = Radiance.Of(10, RadianceUnit.SIBaseUnit);

            Assert.That((a * 3).Value, Is.EqualTo(30));
            Assert.That((a / 5).Value, Is.EqualTo(2));
            Assert.That((a + Radiance.Of(5, RadianceUnit.SIBaseUnit)).Value, Is.EqualTo(15));
        }

        [Test]
        public void Radiance_Comparison_RespectsUnits()
        {
            var a = Radiance.Of(1, RadianceUnit.CreateFrom(PowerUnit.Watt, SolidAngleUnit.Steradian, LengthUnit.Parse("cm")));
            var b = Radiance.Of(1, RadianceUnit.SIBaseUnit);

            Assert.That(a > b, Is.True);
            Assert.That(b < a, Is.True);
        }
    }
}
