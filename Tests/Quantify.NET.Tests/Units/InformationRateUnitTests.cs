using NUnit.Framework;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Tests.Units;
using System.Globalization;
using System.Linq;

namespace Quantify.NET.Tests.Quantities.Units
{
    public class InformationRateUnitTests : UnitTestsBase
    {
        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

        [Test]
        public void TestSIBaseUnit()
        {
            var unit = InformationRateUnit.SIBaseUnit;

            Assert.That(unit.Abbreviation, Is.EqualTo("b·s⁻¹"));
            Assert.That(unit.Name, Is.EqualTo("bit per second"));
            Assert.That(InformationRateUnit.BaseUnit, Is.SameAs(unit));
        }

        [Test]
        public void TestDimensions()
        {
            Assert.That(InformationRateUnit.Dimensions, Is.EqualTo(new Dimensions(other: 1, time: -1)));
        }

        [Test]
        public void TestCreateFromInformationTime()
        {
            var unit = (InformationRateUnit)InformationRateUnit.CreateFrom(InformationUnit.Byte, TimeUnit.Second);

            Assert.That(unit.Abbreviation, Is.EqualTo("B·s⁻¹"));
            Assert.That(unit.Name, Is.EqualTo("byte per second"));
            Assert.That(unit, Is.SameAs(InformationRateUnit.Byte.Per.Second));
        }

        [Test]
        public void TestCreateFromBinaryPrefixedInformationUnit()
        {
            var unit = (InformationRateUnit)InformationRateUnit.CreateFrom(InformationUnit.Kibi.Byte, TimeUnit.Second);

            Assert.That(unit.Abbreviation, Is.EqualTo("KiB·s⁻¹"));
            Assert.That(unit.Name, Is.EqualTo("kibibyte per second"));
        }

        [Test]
        public void TestTryGetComponents()
        {
            var unit = InformationRateUnit.Mega.Byte.Per.Minute;

            Assert.That(unit.TryGetComponents(out InformationUnit information, out TimeUnit time), Is.True);
            Assert.That(information, Is.EqualTo(InformationUnit.Mega.Byte));
            Assert.That(time, Is.EqualTo(TimeUnit.Minute));
        }

        [Test]
        public void TestCompositeUnitBuilder_BaseInformationUnits()
        {
            Assert.That(InformationRateUnit.Bit.Per.Second.Abbreviation, Is.EqualTo("b·s⁻¹"));
            Assert.That(InformationRateUnit.Byte.Per.Second.Abbreviation, Is.EqualTo("B·s⁻¹"));
            Assert.That(InformationRateUnit.Octet.Per.Second.Abbreviation, Is.EqualTo("o·s⁻¹"));
            Assert.That(InformationRateUnit.Nibble.Per.Second.Abbreviation, Is.EqualTo("nibble·s⁻¹"));
            Assert.That(InformationRateUnit.Shannon.Per.Second.Abbreviation, Is.EqualTo("Sh·s⁻¹"));
            Assert.That(InformationRateUnit.Nat.Per.Second.Abbreviation, Is.EqualTo("nat·s⁻¹"));
            Assert.That(InformationRateUnit.Hartley.Per.Second.Abbreviation, Is.EqualTo("Hart·s⁻¹"));
        }

        [Test]
        public void TestPrefixedCompositeUnitBuilder()
        {
            Assert.That(InformationRateUnit.Kilo.Bit.Per.Second.Abbreviation, Is.EqualTo("kb·s⁻¹"));
            Assert.That(InformationRateUnit.Mega.Byte.Per.Second.Abbreviation, Is.EqualTo("MB·s⁻¹"));
            Assert.That(InformationRateUnit.Giga.Octet.Per.Second.Abbreviation, Is.EqualTo("Go·s⁻¹"));
            Assert.That(InformationRateUnit.Kilo.Bit.Per.Second.Name, Is.EqualTo("kilobit per second"));
        }

        [Test]
        public void TestBinaryPrefixedCompositeUnitBuilder()
        {
            Assert.That(InformationRateUnit.Kibi.Bit.Per.Second.Abbreviation, Is.EqualTo("Kib·s⁻¹"));
            Assert.That(InformationRateUnit.Mebi.Byte.Per.Second.Abbreviation, Is.EqualTo("MiB·s⁻¹"));
            Assert.That(InformationRateUnit.Gibi.Octet.Per.Second.Abbreviation, Is.EqualTo("Gio·s⁻¹"));
            Assert.That(InformationRateUnit.Tebi.Byte.Per.Hour.Abbreviation, Is.EqualTo("TiB·h⁻¹"));
            Assert.That(InformationRateUnit.Mebi.Byte.Per.Second.Name, Is.EqualTo("mebibyte per second"));
        }

        [Test]
        public void TestBinaryPrefixedCompositeUnitBuilder_AllPrefixes()
        {
            Assert.That(InformationRateUnit.Kibi.Byte.Per.Second.Convert(1d, InformationRateUnit.Byte.Per.Second), Is.EqualTo(double.Pow(2, 10)));
            Assert.That(InformationRateUnit.Mebi.Byte.Per.Second.Convert(1d, InformationRateUnit.Byte.Per.Second), Is.EqualTo(double.Pow(2, 20)));
            Assert.That(InformationRateUnit.Gibi.Byte.Per.Second.Convert(1d, InformationRateUnit.Byte.Per.Second), Is.EqualTo(double.Pow(2, 30)));
            Assert.That(InformationRateUnit.Tebi.Byte.Per.Second.Convert(1d, InformationRateUnit.Byte.Per.Second), Is.EqualTo(double.Pow(2, 40)));
            Assert.That(InformationRateUnit.Pebi.Byte.Per.Second.Convert(1d, InformationRateUnit.Byte.Per.Second), Is.EqualTo(double.Pow(2, 50)));
            Assert.That(InformationRateUnit.Exbi.Byte.Per.Second.Convert(1d, InformationRateUnit.Byte.Per.Second), Is.EqualTo(double.Pow(2, 60)));
            Assert.That(InformationRateUnit.Zebi.Byte.Per.Second.Convert(1d, InformationRateUnit.Byte.Per.Second), Is.EqualTo(double.Pow(2, 70)));
            Assert.That(InformationRateUnit.Yobi.Byte.Per.Second.Convert(1d, InformationRateUnit.Byte.Per.Second), Is.EqualTo(double.Pow(2, 80)));
            Assert.That(InformationRateUnit.Ribi.Byte.Per.Second.Convert(1d, InformationRateUnit.Byte.Per.Second), Is.EqualTo(double.Pow(2, 90)));
            Assert.That(InformationRateUnit.Qubi.Byte.Per.Second.Convert(1d, InformationRateUnit.Byte.Per.Second), Is.EqualTo(double.Pow(2, 100)));
        }

        [Test]
        public void TestBinaryPrefixedCompositeUnitBuilder_ReturnsSameInstance()
        {
            Assert.That(InformationRateUnit.Mebi.Byte.Per.Second, Is.SameAs(InformationRateUnit.Mebi.Byte.Per.Second));
        }

        [TestCase("kb/s", "kb·s⁻¹")]
        [TestCase("MB/s", "MB·s⁻¹")]
        [TestCase("MiB/s", "MiB·s⁻¹")]
        [TestCase("Gib·s⁻¹", "Gib·s⁻¹")]
        [TestCase("B/h", "B·h⁻¹")]
        public void TestParse(string text, string expectedAbbreviation)
        {
            var unit = InformationRateUnit.Parse(text, Invariant);

            Assert.That(unit.Abbreviation, Is.EqualTo(expectedAbbreviation));
        }

        [Test]
        public void TestParse_ReturnsSameInstanceAsBuilder()
        {
            Assert.That(InformationRateUnit.Parse("MiB·s⁻¹", Invariant), Is.SameAs(InformationRateUnit.Mebi.Byte.Per.Second));
        }

        [Test]
        public void TestEnumerateUnits_ReturnsPrefixedPerSecondUnitsEarly()
        {
            var abbreviations = InformationRateUnit.EnumerateUnits().Take(200).Select(u => u.Abbreviation).ToArray();

            Assert.That(abbreviations[0], Is.EqualTo(InformationRateUnit.SIBaseUnit.Abbreviation));
            Assert.That(abbreviations, Is.SupersetOf(new[] { "kb·s⁻¹", "Mb·s⁻¹", "Gb·s⁻¹", "kB·s⁻¹", "MB·s⁻¹", "GB·s⁻¹", "KiB·s⁻¹", "MiB·s⁻¹", "ko·s⁻¹" }));
        }

        [Test]
        public void TestEnumerateUnits_ContainsPrefixedUnitsPerOtherTimeUnits()
        {
            var abbreviations = InformationRateUnit.EnumerateUnits().Take(1000).Select(u => u.Abbreviation).ToArray();

            Assert.That(abbreviations, Is.SupersetOf(new[] { "kb·m⁻¹", "MB·h⁻¹", "GiB·d⁻¹" }));
        }
    }
}
