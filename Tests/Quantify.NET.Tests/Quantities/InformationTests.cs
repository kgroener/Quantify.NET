using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Serialization;
using System.Globalization;
using System.Numerics;
using System.Text.Json;

namespace Quantify.NET.Tests.Quantities
{
    internal class InformationTests
    {
        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

        [Test]
        public void Information_8BitEquals1Byte()
        {
            var bit = Information<double>.Of(8, InformationUnit.Bit);

            AssertIsSame(bit, Information<double>.Of(1, InformationUnit.Byte));
        }

        [Test]
        public void Information_1KbEquals1000Bit()
        {
            var byteValue = Information<double>.Of(1, InformationUnit.Kilo.Byte);
            AssertIsSame(byteValue, Information<double>.Of(8000, InformationUnit.Bit));
        }

        [Test]
        public void Information_1KibEquals1024Bit()
        {
            var byteValue = Information<double>.Of(1, InformationUnit.Kibi.Byte);
            AssertIsSame(byteValue, Information<double>.Of(1024, InformationUnit.Byte));
        }

        [Test]
        public void Information_1MbEquals1000Kb()
        {
            var byteValue = Information<double>.Of(1, InformationUnit.Mega.Byte);
            AssertIsSame(byteValue, Information<double>.Of(1000, InformationUnit.Kilo.Byte));
        }

        [Test]
        public void Information_1MibEquals1024Kib()
        {
            var byteValue = Information<double>.Of(1, InformationUnit.Mebi.Byte);
            AssertIsSame(byteValue, Information<double>.Of(1024, InformationUnit.Kibi.Byte));
        }

        [Test]
        public void Information_1QbEquals2ToThe100Mb()
        {
            var byteValue = Information<double>.Of(1d, InformationUnit.Qubi.Byte);
            AssertIsSame(byteValue, Information<double>.Of(double.Pow(2d, 100d), InformationUnit.Byte));
        }

        // IEC 80000-13: 1 nibble = 4 bit, 1 o = 8 bit, 1 Sh = 1 bit, 1 nat = 1/ln(2) Sh, 1 Hart = log2(10) Sh.
        [TestCase("nibble", 4d)]
        [TestCase("o", 8d)]
        [TestCase("Sh", 1d)]
        [TestCase("nat", 1.4426950408889634d)]
        [TestCase("Hart", 3.3219280948873622d)]
        [TestCase("kb", 1e3)]
        [TestCase("MB", 8e6)]
        [TestCase("Gb", 1e9)]
        [TestCase("TB", 8e12)]
        [TestCase("ko", 8e3)]
        [TestCase("Kib", 1024d)]
        [TestCase("KiB", 8192d)]
        [TestCase("Kio", 8192d)]
        [TestCase("MiB", 8388608d)]
        [TestCase("GiB", 8589934592d)]
        [TestCase("Tib", 1099511627776d)]
        public void Information_OneUnit_ConvertsToExpectedBits(string abbreviation, double expectedBits)
        {
            var information = Information.Of(1, InformationUnit.Parse(abbreviation, Invariant));

            Assert.That(information.ConvertTo(InformationUnit.Bit).Value, Is.EqualTo(expectedBits).Within(1e-12).Percent);
        }

        [Test]
        public void Information_ConvertBitsToBinaryPrefixedBytes()
        {
            var information = Information.Of(8 * 1024 * 1024, InformationUnit.Bit);

            var result = information.ConvertTo(InformationUnit.Mebi.Byte);

            Assert.That(result.Value, Is.EqualTo(1d));
            Assert.That(result.Unit, Is.SameAs(InformationUnit.Mebi.Byte));
        }

        [Test]
        public void Information_ConvertMetricToBinaryPrefix()
        {
            var information = Information.Of(1, InformationUnit.Giga.Byte);

            Assert.That(information.ConvertTo(InformationUnit.Gibi.Byte).Value, Is.EqualTo(1e9 / double.Pow(2, 30)).Within(1e-12).Percent);
        }

        [Test]
        public void Information_OctetEqualsByte()
        {
            AssertIsSame(Information.Of(1, InformationUnit.Octet), Information.Of(1, InformationUnit.Byte));
            AssertIsSame(Information.Of(1, InformationUnit.Kibi.Octet), Information.Of(1, InformationUnit.Kibi.Byte));
        }

        [Test]
        public void Information_ShannonEqualsBit()
        {
            AssertIsSame(Information.Of(1, InformationUnit.Shannon), Information.Of(1, InformationUnit.Bit));
        }

        [Test]
        public void Information_NatAndHartleyRelateViaLogarithms()
        {
            // 1 Hart = ln(10) nat
            var hartley = Information.Of(1, InformationUnit.Hartley);

            Assert.That(hartley.ConvertTo(InformationUnit.Nat).Value, Is.EqualTo(double.Log(10)).Within(1e-12).Percent);
        }

        [Test]
        public void Information_NibbleEqualsHalfByte()
        {
            AssertIsSame(Information.Of(2, InformationUnit.Nibble), Information.Of(1, InformationUnit.Byte));
        }

        [TestCase("5 GiB", 5d, "GiB")]
        [TestCase("1.5 MB", 1.5d, "MB")]
        [TestCase("100 Mb", 100d, "Mb")]
        [TestCase("3 KiB", 3d, "KiB")]
        [TestCase("7 Kio", 7d, "Kio")]
        [TestCase("2 nibble", 2d, "nibble")]
        [TestCase("4 Sh", 4d, "Sh")]
        [TestCase("1 nat", 1d, "nat")]
        [TestCase("1 Hart", 1d, "Hart")]
        public void Information_Parse(string text, double expectedValue, string expectedUnit)
        {
            var information = Information.Parse(text, Invariant);

            Assert.That(information.Value, Is.EqualTo(expectedValue));
            Assert.That(information.Unit, Is.EqualTo(InformationUnit.Parse(expectedUnit, Invariant)));
        }

        [Test]
        public void Information_Parse_GiBConvertsToBytes()
        {
            var information = Information.Parse("5 GiB", Invariant);

            Assert.That(information.ConvertTo(InformationUnit.Byte).Value, Is.EqualTo(5d * 1024 * 1024 * 1024));
        }

        [Test]
        public void Information_TryParse_UnknownUnit_ReturnsFalse()
        {
            Assert.That(Information.TryParse("5 XiB", Invariant, out _), Is.False);
        }

        [Test]
        public void Information_ToString()
        {
            Assert.That(Information.Of(1.5, InformationUnit.Mega.Byte).ToString(null, Invariant), Is.EqualTo("1.5 MB"));
            Assert.That(Information.Of(2, InformationUnit.Kibi.Byte).ToString(null, Invariant), Is.EqualTo("2 KiB"));
            Assert.That(Information.Of(8, InformationUnit.Bit).ToString(null, Invariant), Is.EqualTo("8 b"));
        }

        [Test]
        public void Information_ToStringParse_RoundTrips()
        {
            var information = Information.Of(42.25, InformationUnit.Tebi.Byte);

            var parsed = Information.Parse(information.ToString(null, Invariant), Invariant);

            Assert.That(parsed, Is.EqualTo(information));
        }

        [Test]
        public void Information_Addition_UsesLeftUnit()
        {
            var result = Information.Of(1, InformationUnit.Kibi.Byte) + Information.Of(512, InformationUnit.Byte);

            Assert.That(result.Value, Is.EqualTo(1.5d));
            Assert.That(result.Unit, Is.EqualTo(InformationUnit.Kibi.Byte));
        }

        [Test]
        public void Information_Subtraction_UsesLeftUnit()
        {
            var result = Information.Of(1, InformationUnit.Byte) - Information.Of(4, InformationUnit.Bit);

            Assert.That(result.Value, Is.EqualTo(0.5d));
            Assert.That(result.Unit, Is.EqualTo(InformationUnit.Byte));
        }

        [Test]
        public void Information_ScalarMultiplicationAndDivision()
        {
            var information = Information.Of(3, InformationUnit.Mega.Byte);

            Assert.That((information * 2).Value, Is.EqualTo(6d));
            Assert.That((information / 3).Value, Is.EqualTo(1d));
            Assert.That((information * 2).Unit, Is.EqualTo(InformationUnit.Mega.Byte));
        }

        [Test]
        public void Information_Comparison_AcrossUnits()
        {
            var kibibyte = Information.Of(1, InformationUnit.Kibi.Byte);
            var kilobyte = Information.Of(1, InformationUnit.Kilo.Byte);

            Assert.That(kibibyte > kilobyte, Is.True);
            Assert.That(kilobyte < kibibyte, Is.True);
            Assert.That(kibibyte.CompareTo(kilobyte), Is.GreaterThan(0));
            Assert.That(Information.Of(1024, InformationUnit.Byte) == kibibyte, Is.True);
            Assert.That(Information.Of(1000, InformationUnit.Byte) != kibibyte, Is.True);
        }

        [Test]
        public void Information_GenericFloat_Conversion()
        {
            var information = Information<float>.Of(1, InformationUnit.Kibi.Byte);

            Assert.That(information.ConvertTo(InformationUnit.Bit).Value, Is.EqualTo(8192f));
        }

        [TestCase(QuantityJsonFormat.Object)]
        [TestCase(QuantityJsonFormat.String)]
        public void Information_Json_RoundTrips(QuantityJsonFormat format)
        {
            var options = new JsonSerializerOptions().AddQuantifyConverters(format);
            var information = Information.Of(5, InformationUnit.Gibi.Byte);

            var json = JsonSerializer.Serialize(information, options);

            Assert.That(JsonSerializer.Deserialize<Information>(json, options), Is.EqualTo(information));
        }

        private static void AssertIsSame(Information a, Information b)
        {
            Assert.That(a, Is.EqualTo(b).Using<Information>((x, y) => x.IsSameAs(y)));
        }

        private void AssertIsSame<TValue>(Information<TValue> a, Information<TValue> b)
            where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
        {
            Assert.That(a, Is.EqualTo(b).Using<Information<TValue>>((x, y) => x.IsSameAs(y)));
        }
    }
}
