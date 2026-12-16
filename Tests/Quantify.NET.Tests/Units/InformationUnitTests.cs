using NUnit.Framework;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Tests.Units;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Quantify.NET.Tests.Quantities.Units
{
    public class InformationUnitTests : UnitTestsBase
    {
        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

        [Test]
        public void TestStaticProperties()
        {
            Assert.That(InformationUnit.Bit.Abbreviation, Is.EqualTo("b"));
            Assert.That(InformationUnit.Bit.Name, Is.EqualTo("bit"));
            Assert.That(InformationUnit.Byte.Abbreviation, Is.EqualTo("B"));
            Assert.That(InformationUnit.Byte.Name, Is.EqualTo("byte"));
            Assert.That(InformationUnit.Nibble.Abbreviation, Is.EqualTo("nibble"));
            Assert.That(InformationUnit.Octet.Abbreviation, Is.EqualTo("o"));
            Assert.That(InformationUnit.Octet.Name, Is.EqualTo("octet"));
            Assert.That(InformationUnit.Shannon.Abbreviation, Is.EqualTo("Sh"));
            Assert.That(InformationUnit.Shannon.Name, Is.EqualTo("shannon"));
            Assert.That(InformationUnit.Nat.Abbreviation, Is.EqualTo("nat"));
            Assert.That(InformationUnit.Nat.Name, Is.EqualTo("natural unit of information"));
            Assert.That(InformationUnit.Hartley.Abbreviation, Is.EqualTo("Hart"));
            Assert.That(InformationUnit.Hartley.Name, Is.EqualTo("hartley"));
        }

        [Test]
        public void TestSIBaseUnit()
        {
            Assert.That(InformationUnit.SIBaseUnit, Is.SameAs(InformationUnit.Bit));
            Assert.That(InformationUnit.BaseUnit, Is.SameAs(InformationUnit.Bit));
        }

        [Test]
        public void TestDimensions()
        {
            Assert.That(InformationUnit.Dimensions, Is.EqualTo(new Dimensions(other: 1)));
        }

        [TestCase("kb", "kilobit")]
        [TestCase("MB", "megabyte")]
        [TestCase("Go", "gigaoctet")]
        public void TestMetricPrefixedUnit(string abbreviation, string name)
        {
            var unit = InformationUnit.Parse(abbreviation, Invariant);

            Assert.That(unit.Abbreviation, Is.EqualTo(abbreviation));
            Assert.That(unit.Name, Is.EqualTo(name));
        }

        [Test]
        public void TestPrefixedInformationUnitBuilder()
        {
            Assert.That(InformationUnit.Kilo.Bit.Abbreviation, Is.EqualTo("kb"));
            Assert.That(InformationUnit.Mega.Byte.Abbreviation, Is.EqualTo("MB"));
            Assert.That(InformationUnit.Giga.Octet.Abbreviation, Is.EqualTo("Go"));
        }

        private static IEnumerable<TestCaseData> BinaryPrefixedUnits()
        {
            yield return new TestCaseData(InformationUnit.Kibi.Bit, "Kib", "kibibit");
            yield return new TestCaseData(InformationUnit.Kibi.Byte, "KiB", "kibibyte");
            yield return new TestCaseData(InformationUnit.Kibi.Octet, "Kio", "kibioctet");
            yield return new TestCaseData(InformationUnit.Mebi.Byte, "MiB", "mebibyte");
            yield return new TestCaseData(InformationUnit.Gibi.Byte, "GiB", "gibibyte");
            yield return new TestCaseData(InformationUnit.Tebi.Byte, "TiB", "tebibyte");
            yield return new TestCaseData(InformationUnit.Pebi.Byte, "PiB", "pebibyte");
            yield return new TestCaseData(InformationUnit.Exbi.Byte, "EiB", "exbibyte");
            yield return new TestCaseData(InformationUnit.Zebi.Byte, "ZiB", "zebibyte");
            yield return new TestCaseData(InformationUnit.Yobi.Byte, "YiB", "yobibyte");
            yield return new TestCaseData(InformationUnit.Ribi.Byte, "RiB", "ribibyte");
            yield return new TestCaseData(InformationUnit.Qubi.Bit, "Qib", "qubibit");
        }

        [TestCaseSource(nameof(BinaryPrefixedUnits))]
        public void TestBinaryPrefixedUnit(InformationUnit unit, string abbreviation, string name)
        {
            Assert.That(unit.Abbreviation, Is.EqualTo(abbreviation));
            Assert.That(unit.Name, Is.EqualTo(name));
        }

        [TestCaseSource(nameof(BinaryPrefixedUnits))]
        public void TestBinaryPrefixedUnit_IsParsableAndCached(InformationUnit unit, string abbreviation, string name)
        {
            Assert.That(InformationUnit.Parse(abbreviation, Invariant), Is.SameAs(unit));
        }

        [Test]
        public void TestBinaryPrefixedUnit_ReturnsSameInstance()
        {
            Assert.That(InformationUnit.Kibi.Byte, Is.SameAs(InformationUnit.Kibi.Byte));
            Assert.That(InformationUnit.Mebi.Bit, Is.SameAs(InformationUnit.Mebi.Bit));
        }

        [TestCase(10)]
        [TestCase(20)]
        [TestCase(30)]
        [TestCase(40)]
        [TestCase(50)]
        [TestCase(60)]
        [TestCase(70)]
        [TestCase(80)]
        [TestCase(90)]
        [TestCase(100)]
        public void TestBinaryPrefixFactors(int power)
        {
            var prefix = power switch
            {
                10 => InformationUnit.Kibi,
                20 => InformationUnit.Mebi,
                30 => InformationUnit.Gibi,
                40 => InformationUnit.Tebi,
                50 => InformationUnit.Pebi,
                60 => InformationUnit.Exbi,
                70 => InformationUnit.Zebi,
                80 => InformationUnit.Yobi,
                90 => InformationUnit.Ribi,
                _ => InformationUnit.Qubi,
            };

            var expected = double.Pow(2, power);
            Assert.That(prefix.Bit.Convert(1d, InformationUnit.Bit), Is.EqualTo(expected));
            Assert.That(prefix.Byte.Convert(1d, InformationUnit.Byte), Is.EqualTo(expected));
            Assert.That(prefix.Octet.Convert(1d, InformationUnit.Octet), Is.EqualTo(expected));
        }

        [Test]
        public void TestUnits_ContainsAllDeclaredUnits()
        {
            var abbreviations = InformationUnit.RegisteredUnits.Select(u => u.Abbreviation).ToArray();

            Assert.That(abbreviations, Is.SupersetOf(new[] { "b", "B", "o", "nibble", "Sh", "nat", "Hart", "kb", "MB", "KiB", "MiB", "GiB", "Kio", "Qib" }));
            Assert.That(abbreviations, Is.Unique);
        }

        [Test]
        public void TestEnumerateUnits_ContainsMetricAndBinaryPrefixedUnits()
        {
            var abbreviations = InformationUnit.EnumerateUnits().Select(u => u.Abbreviation).ToArray();

            Assert.That(abbreviations, Is.SupersetOf(new[] { "b", "B", "o", "kb", "Mb", "kB", "MB", "GB", "ko", "KiB", "MiB", "Kio" }));
            Assert.That(abbreviations, Is.EquivalentTo(InformationUnit.RegisteredUnits.Select(u => u.Abbreviation)));
        }

        [TestCaseSource(nameof(AllInformationUnits))]
        public void TestUnit_ParseRoundTrips(InformationUnit unit)
        {
            Assert.That(InformationUnit.Parse(unit.Abbreviation, Invariant), Is.EqualTo(unit));
        }

        private static IEnumerable<TestCaseData> AllInformationUnits() => GetUnitTestCases<InformationUnit>();
    }
}
