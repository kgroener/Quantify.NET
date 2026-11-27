using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Serialization;
using System.Globalization;
using System.Text.Json;

namespace Quantify.NET.Tests.Quantities
{
    public class InformationRateTests
    {
        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

        [Test]
        public void InformationRate_8BitPerSecondEquals1BytePerSecond()
        {
            AssertIsSame(
                InformationRate.Of(8, InformationRateUnit.Bit.Per.Second),
                InformationRate.Of(1, InformationRateUnit.Byte.Per.Second));
        }

        [Test]
        public void InformationRate_1MegabytePerSecondEquals8MegabitPerSecond()
        {
            AssertIsSame(
                InformationRate.Of(1, InformationRateUnit.Mega.Byte.Per.Second),
                InformationRate.Of(8, InformationRateUnit.Mega.Bit.Per.Second));
        }

        [Test]
        public void InformationRate_1KibibytePerSecondEquals1024BytePerSecond()
        {
            AssertIsSame(
                InformationRate.Of(1, InformationRateUnit.Kibi.Byte.Per.Second),
                InformationRate.Of(1024, InformationRateUnit.Byte.Per.Second));
        }

        [Test]
        public void InformationRate_1MebibitPerSecondEquals1024KibibitPerSecond()
        {
            AssertIsSame(
                InformationRate.Of(1, InformationRateUnit.Mebi.Bit.Per.Second),
                InformationRate.Of(1024, InformationRateUnit.Kibi.Bit.Per.Second));
        }

        [Test]
        public void InformationRate_60MegabytePerMinuteEquals1MegabytePerSecond()
        {
            AssertIsSame(
                InformationRate.Of(60, InformationRateUnit.Mega.Byte.Per.Minute),
                InformationRate.Of(1, InformationRateUnit.Mega.Byte.Per.Second));
        }

        [TestCase("b.s⁻¹", 1d)]
        [TestCase("B.s⁻¹", 8d)]
        [TestCase("kb.s⁻¹", 1e3)]
        [TestCase("Mb.s⁻¹", 1e6)]
        [TestCase("MB.s⁻¹", 8e6)]
        [TestCase("Gb.s⁻¹", 1e9)]
        [TestCase("KiB.s⁻¹", 8192d)]
        [TestCase("MiB.s⁻¹", 8388608d)]
        [TestCase("Gib.s⁻¹", 1073741824d)]
        [TestCase("ko.s⁻¹", 8e3)]
        [TestCase("nibble.s⁻¹", 4d)]
        [TestCase("B.h⁻¹", 8d / 3600d)]
        [TestCase("megabyte per second", 8e6)]
        public void InformationRate_OneUnit_ConvertsToExpectedBitsPerSecond(string abbreviation, double expectedBitsPerSecond)
        {
            var rate = InformationRate.Of(1, InformationRateUnit.Parse(abbreviation, Invariant));

            Assert.That(rate.ConvertTo(InformationRateUnit.SIBaseUnit).Value, Is.EqualTo(expectedBitsPerSecond).Within(1e-12).Percent);
        }

        [TestCase("100 Mb/s", 100d, "Mb.s⁻¹")]
        [TestCase("10 kb/s", 10d, "kb.s⁻¹")]
        [TestCase("2 MiB/s", 2d, "MiB.s⁻¹")]
        [TestCase("1.5 GB.s⁻¹", 1.5d, "GB.s⁻¹")]
        [TestCase("3 KiB.s⁻¹", 3d, "KiB.s⁻¹")]
        public void InformationRate_Parse(string text, double expectedValue, string expectedUnit)
        {
            var rate = InformationRate.Parse(text, Invariant);

            Assert.That(rate.Value, Is.EqualTo(expectedValue));
            Assert.That(rate.Unit.Abbreviation, Is.EqualTo(expectedUnit));
        }

        [Test]
        public void InformationRate_Parse_BinaryPrefixedUnitConvertsToBitsPerSecond()
        {
            var rate = InformationRate.Parse("2 MiB/s", Invariant);

            Assert.That(rate.ConvertTo(InformationRateUnit.SIBaseUnit).Value, Is.EqualTo(2d * 8 * 1024 * 1024));
        }

        [Test]
        public void InformationRate_ToString()
        {
            Assert.That(InformationRate.Of(100, InformationRateUnit.Mega.Bit.Per.Second).ToString(null, Invariant), Is.EqualTo("100 Mb.s⁻¹"));
            Assert.That(InformationRate.Of(2.5, InformationRateUnit.Gibi.Byte.Per.Second).ToString(null, Invariant), Is.EqualTo("2.5 GiB.s⁻¹"));
        }

        [Test]
        public void InformationRate_ToStringParse_RoundTrips()
        {
            var rate = InformationRate.Of(12.5, InformationRateUnit.Mebi.Byte.Per.Second);

            var parsed = InformationRate.Parse(rate.ToString(null, Invariant), Invariant);

            Assert.That(parsed, Is.EqualTo(rate));
        }

        [Test]
        public void InformationRate_Addition_UsesLeftUnit()
        {
            var result = InformationRate.Of(1, InformationRateUnit.Mega.Byte.Per.Second) + InformationRate.Of(8, InformationRateUnit.Mega.Bit.Per.Second);

            Assert.That(result.Value, Is.EqualTo(2d).Within(1e-12).Percent);
            Assert.That(result.Unit, Is.EqualTo(InformationRateUnit.Mega.Byte.Per.Second));
        }

        [Test]
        public void InformationRate_Comparison_AcrossUnits()
        {
            var megabytePerSecond = InformationRate.Of(1, InformationRateUnit.Mega.Byte.Per.Second);
            var megabitPerSecond = InformationRate.Of(1, InformationRateUnit.Mega.Bit.Per.Second);

            Assert.That(megabytePerSecond > megabitPerSecond, Is.True);
            Assert.That(megabitPerSecond < megabytePerSecond, Is.True);
            Assert.That(InformationRate.Of(8, InformationRateUnit.Mega.Bit.Per.Second) == megabytePerSecond, Is.True);
        }

        [Test]
        public void InformationRate_GenericFloat_Conversion()
        {
            var rate = InformationRate<float>.Of(1, InformationRateUnit.Kibi.Byte.Per.Second);

            Assert.That(rate.ConvertTo(InformationRateUnit.SIBaseUnit).Value, Is.EqualTo(8192f));
        }

        [TestCase(QuantityJsonFormat.Object)]
        [TestCase(QuantityJsonFormat.String)]
        public void InformationRate_Json_RoundTrips(QuantityJsonFormat format)
        {
            var options = new JsonSerializerOptions().AddQuantifyConverters(format);
            var rate = InformationRate.Of(100, InformationRateUnit.Mebi.Bit.Per.Second);

            var json = JsonSerializer.Serialize(rate, options);

            Assert.That(JsonSerializer.Deserialize<InformationRate>(json, options), Is.EqualTo(rate));
        }

        private static void AssertIsSame(InformationRate a, InformationRate b)
        {
            Assert.That(a, Is.EqualTo(b).Using<InformationRate>((x, y) => x.IsSameAs(y)));
        }
    }
}
