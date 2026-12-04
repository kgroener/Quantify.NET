using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    public class PressureGradientTests
    {
        [Test]
        public void PressureGradient_Default_UsesSIBaseUnit()
        {
            var value = new PressureGradient();

            Assert.That(value.Value, Is.Zero);
            Assert.That(value.Unit, Is.EqualTo(PressureGradientUnit.SIBaseUnit));
        }

        [Test]
        public void PressureGradient_SIBaseUnit_IsPascalPerMeter()
        {
            Assert.That(PressureGradientUnit.SIBaseUnit.Abbreviation, Is.EqualTo("Pa·m⁻¹"));
        }

        [Test]
        public void PressureGradient_UnitParse_RoundTrips()
        {
            var unit = PressureGradientUnit.CreateFrom(PressureUnit.PSI, LengthUnit.Foot);

            Assert.That(PressureGradientUnit.Parse(unit.Abbreviation), Is.SameAs(unit));
        }

        // Sources: NIST SP 811 (1 psi = 6894.757293168 Pa, 1 ft = 0.3048 m), 1 bar = 100 kPa, Engineering Toolbox hydrostatic gradient of water (~0.433 psi/ft = 9.79 kPa/m)
        [TestCase(1, "Pa", "m", 1, "Pa", "m")]
        [TestCase(1, "kPa", "m", 1000, "Pa", "m")]
        [TestCase(1, "Pa", "cm", 100, "Pa", "m")]
        [TestCase(1, "bar", "m", 100000, "Pa", "m")]
        [TestCase(1, "psi", "ft", 22620.594, "Pa", "m")]
        [TestCase(0.433, "psi", "ft", 9794.7, "Pa", "m")]
        [TestCase(1, "atm", "m", 101.325, "kPa", "m")]
        public void PressureGradient_Conversion_CorrectResult(double valueFrom, string pressureFrom, string lengthFrom, double expectedValue, string pressureTo, string lengthTo)
        {
            var from = new PressureGradient(valueFrom, PressureGradientUnit.CreateFrom(PressureUnit.Parse(pressureFrom), LengthUnit.Parse(lengthFrom)));
            var toUnit = PressureGradientUnit.CreateFrom(PressureUnit.Parse(pressureTo), LengthUnit.Parse(lengthTo));
            var converted = from.ConvertTo(toUnit);

            Assert.That(converted.Value, Is.EqualTo(expectedValue).Within(0.01).Percent);
            Assert.That(from == converted, Is.True);

            var back = converted.ConvertTo(from.Unit);
            Assert.That(back.Value, Is.EqualTo(valueFrom).Within(1E-9).Percent);
        }

        [Test]
        public void PressureGradient_Arithmetic_CorrectResult()
        {
            var a = PressureGradient.Of(10, PressureGradientUnit.SIBaseUnit);

            Assert.That((a * 3).Value, Is.EqualTo(30));
            Assert.That((a / 5).Value, Is.EqualTo(2));
            Assert.That((a + PressureGradient.Of(5, PressureGradientUnit.SIBaseUnit)).Value, Is.EqualTo(15));
        }

        [Test]
        public void PressureGradient_Comparison_RespectsUnits()
        {
            var a = PressureGradient.Of(1, PressureGradientUnit.CreateFrom(PressureUnit.Bar, LengthUnit.Meter));
            var b = PressureGradient.Of(1, PressureGradientUnit.SIBaseUnit);

            Assert.That(a > b, Is.True);
            Assert.That(b < a, Is.True);
        }
    }
}
