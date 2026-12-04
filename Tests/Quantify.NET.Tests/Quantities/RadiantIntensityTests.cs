using System;
using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    public class RadiantIntensityTests
    {
        [Test]
        public void RadiantIntensity_Default_UsesSIBaseUnit()
        {
            var value = new RadiantIntensity();

            Assert.That(value.Value, Is.Zero);
            Assert.That(value.Unit, Is.EqualTo(RadiantIntensityUnit.SIBaseUnit));
        }

        [Test]
        public void RadiantIntensity_SIBaseUnit_IsWattPerSteradian()
        {
            Assert.That(RadiantIntensityUnit.SIBaseUnit.Abbreviation, Is.EqualTo("W·sr⁻¹"));
        }

        [Test]
        public void RadiantIntensity_UnitParse_RoundTrips()
        {
            var unit = RadiantIntensityUnit.CreateFrom(PowerUnit.Horsepower, SolidAngleUnit.Steradian);

            Assert.That(RadiantIntensityUnit.Parse(unit.Abbreviation), Is.SameAs(unit));
        }

        // Sources: SI brochure (W/sr), NIST SP 811 (1 hp = 745.69987158 W), a spat is 4π sr (Wikipedia: Steradian / Spat (unit))
        [TestCase(1, "W", "sr", 1, "W", "sr")]
        [TestCase(1, "kW", "sr", 1000, "W", "sr")]
        [TestCase(1, "mW", "sr", 0.001, "W", "sr")]
        [TestCase(1, "hp", "sr", 745.699872, "W", "sr")]
        [TestCase(1, "W", "sr", 4 * Math.PI, "W", "sp")]
        [TestCase(1, "W", "sp", 1 / (4 * Math.PI), "W", "sr")]
        public void RadiantIntensity_Conversion_CorrectResult(double valueFrom, string powerFrom, string angleFrom, double expectedValue, string powerTo, string angleTo)
        {
            var from = new RadiantIntensity(valueFrom, RadiantIntensityUnit.CreateFrom(PowerUnit.Parse(powerFrom), SolidAngleUnit.Parse(angleFrom)));
            var toUnit = RadiantIntensityUnit.CreateFrom(PowerUnit.Parse(powerTo), SolidAngleUnit.Parse(angleTo));
            var converted = from.ConvertTo(toUnit);

            Assert.That(converted.Value, Is.EqualTo(expectedValue).Within(1E-7).Percent);
            Assert.That(from == converted, Is.True);

            var back = converted.ConvertTo(from.Unit);
            Assert.That(back.Value, Is.EqualTo(valueFrom).Within(1E-7).Percent);
        }

        [Test]
        public void RadiantIntensity_Arithmetic_CorrectResult()
        {
            var a = RadiantIntensity.Of(10, RadiantIntensityUnit.SIBaseUnit);

            Assert.That((a * 3).Value, Is.EqualTo(30));
            Assert.That((a / 5).Value, Is.EqualTo(2));
            Assert.That((a - RadiantIntensity.Of(4, RadiantIntensityUnit.SIBaseUnit)).Value, Is.EqualTo(6));
        }

        [Test]
        public void RadiantIntensity_Comparison_RespectsUnits()
        {
            var a = RadiantIntensity.Of(1, RadiantIntensityUnit.CreateFrom(PowerUnit.Parse("kW"), SolidAngleUnit.Steradian));
            var b = RadiantIntensity.Of(1, RadiantIntensityUnit.SIBaseUnit);

            Assert.That(a > b, Is.True);
            Assert.That(b < a, Is.True);
        }
    }
}
