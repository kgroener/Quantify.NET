using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using System;
using System.Globalization;

namespace Quantify.NET.Tests.Formatting
{
    public class UnitFormattingTests
    {
        [TestCase(null, "9.81 m·s⁻²")]
        [TestCase("{V} {U}", "9.81 m·s⁻²")]
        [TestCase("{V:F1} {U}", "9.8 m·s⁻²")]
        [TestCase("{V} {U:n}", "9.81 meter per second squared")]
        [TestCase("{V} {U:a}", "9.81 m.s^-2")]
        [TestCase("{V} {U:f}", "9.81 m/s²")]
        [TestCase("{V} {U:af}", "9.81 m/s^2")]
        [TestCase("{V:F1} {U:af}", "9.8 m/s^2")]
        [TestCase("F1", "9.8 m·s⁻²")]
        [TestCase("F1|af", "9.8 m/s^2")]
        [TestCase("|f", "9.81 m/s²")]
        public void Acceleration_ToString_Formatted(string format, string expected)
        {
            var quantity = Acceleration.Of(9.81, AccelerationUnit.Meter.Per.Second.Squared);

            Assert.That(quantity.ToString(format, CultureInfo.InvariantCulture), Is.EqualTo(expected));
        }

        [TestCase("u", "kg·m⁻¹·s⁻²")]
        [TestCase("f", "kg/(m·s²)")]
        [TestCase("a", "kg.m^-1.s^-2")]
        [TestCase("*", "kg*m⁻¹*s⁻²")]
        [TestCase("af*", "kg/(m*s^2)")]
        public void Pressure_UnitToString_Formatted(string format, string expected)
        {
            var unit = PressureUnit.Parse("kg·m⁻¹·s⁻²", CultureInfo.InvariantCulture);

            Assert.That(unit.ToString(format, CultureInfo.InvariantCulture), Is.EqualTo(expected));
        }

        [TestCase("kg.m⁻¹.s⁻²")]
        [TestCase("kg*m⁻¹*s⁻²")]
        [TestCase("kg×m⁻¹×s⁻²")]
        [TestCase("kg.m^-1.s^-2")]
        public void Pressure_UnitParse_AcceptsAlternativeSeparators(string input)
        {
            var unit = PressureUnit.Parse(input, CultureInfo.InvariantCulture);

            Assert.That(unit.Abbreviation, Is.EqualTo("kg·m⁻¹·s⁻²"));
        }

        [Test]
        public void FootPound_ParsesWithDotSeparator()
        {
            Assert.Multiple(() =>
            {
                Assert.That(EnergyUnit.FootPound.Abbreviation, Is.EqualTo("ft·lbf"));
                Assert.That(EnergyUnit.Parse("ft.lbf", CultureInfo.InvariantCulture), Is.EqualTo(EnergyUnit.FootPound));
                Assert.That(EnergyUnit.Parse("ft·lbf", CultureInfo.InvariantCulture), Is.EqualTo(EnergyUnit.FootPound));
            });
        }

        [TestCase("f", "1/s")]
        [TestCase("af", "1/s")]
        [TestCase("a", "s^-1")]
        public void Frequency_UnitToString_Formatted(string format, string expected)
        {
            Assert.That(FrequencyUnit.Per.Second.ToString(format, CultureInfo.InvariantCulture), Is.EqualTo(expected));
        }

        [Test]
        public void Ascii_ReplacesMicroSign()
        {
            Assert.That(LengthUnit.Micro.Meter.ToString("a", CultureInfo.InvariantCulture), Is.EqualTo("um"));
        }

        [Test]
        public void SpanFormattable_FormatsIntoSpan()
        {
            Span<char> buffer = stackalloc char[64];
            var quantity = Acceleration.Of(9.81, AccelerationUnit.Meter.Per.Second.Squared);

            Assert.That(quantity.TryFormat(buffer, out var written, "F1|af", CultureInfo.InvariantCulture), Is.True);
            Assert.That(buffer[..written].ToString(), Is.EqualTo("9.8 m/s^2"));

            Assert.That(LengthUnit.Micro.Meter.TryFormat(buffer, out written, "a", CultureInfo.InvariantCulture), Is.True);
            Assert.That(buffer[..written].ToString(), Is.EqualTo("um"));

            Assert.That(quantity.TryFormat(buffer[..2], out written, default, CultureInfo.InvariantCulture), Is.False);
            Assert.That(written, Is.EqualTo(0));

            Assert.That(string.Create(CultureInfo.InvariantCulture, $"{quantity:F1}"), Is.EqualTo("9.8 m·s⁻²"));
        }

        [Test]
        public void Ascii_MicroPrefix_RoundTrips()
        {
            Assert.Multiple(() =>
            {
                Assert.That(LengthUnit.Parse(LengthUnit.Micro.Meter.ToString("a", CultureInfo.InvariantCulture), null), Is.EqualTo(LengthUnit.Micro.Meter));
                Assert.That(TimeUnit.Parse("us", null), Is.EqualTo(TimeUnit.Micro.Second));
                var expected = AccelerationUnit.Meter.Per.Micro.Second.Squared;
                Assert.That(AccelerationUnit.TryParse("m/us^2", null, out var parsed), Is.True);
                Assert.That(parsed, Is.EqualTo(expected));
            });
        }

        [Test]
        public void Ascii_InvalidMicroPrefix_NotParsed()
        {
            Assert.That(LengthUnit.TryParse("u", null, out _), Is.False);
            Assert.That(LengthUnit.TryParse("ux", null, out _), Is.False);
        }
    }
}
