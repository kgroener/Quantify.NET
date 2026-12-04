using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    public class RadioactivityTests
    {
        [Test]
        public void Radioactivity_Default_UsesSIBaseUnit()
        {
            var value = new Radioactivity();

            Assert.That(value.Value, Is.Zero);
            Assert.That(value.Unit, Is.EqualTo(RadioactivityUnit.Becquerel));
        }

        [Test]
        public void Radioactivity_BaseUnit_IsBecquerel()
        {
            Assert.That(RadioactivityUnit.SIBaseUnit.Abbreviation, Is.EqualTo("Bq"));
            Assert.That(RadioactivityUnit.Dimensions.Time, Is.EqualTo((sbyte)-1));
        }

        // Sources: NIST SP 811 (1 Ci = 3.7E10 Bq exactly), SI brochure (kBq, MBq prefixes)
        [TestCase(1, "Bq", 1, "Bq")]
        [TestCase(1, "kBq", 1000, "Bq")]
        [TestCase(1, "MBq", 1000000, "Bq")]
        [TestCase(1, "GBq", 1E9, "Bq")]
        [TestCase(1, "Ci", 3.7E10, "Bq")]
        [TestCase(1, "mCi", 3.7E7, "Bq")]
        [TestCase(1, "µCi", 37000, "Bq")]
        [TestCase(1, "Rd", 1E6, "Bq")]
        [TestCase(1, "Ci", 37, "GBq")]
        public void Radioactivity_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new Radioactivity(valueFrom, RadioactivityUnit.Parse(unitFrom));
            var converted = from.ConvertTo(RadioactivityUnit.Parse(unitTo));

            Assert.That(converted.Value, Is.EqualTo(expectedValue).Within(1E-9).Percent);
            Assert.That(from == converted, Is.True);

            var back = converted.ConvertTo(RadioactivityUnit.Parse(unitFrom));
            Assert.That(back.Value, Is.EqualTo(valueFrom).Within(1E-9).Percent);
        }

        [Test]
        public void Radioactivity_Arithmetic_CorrectResult()
        {
            var a = Radioactivity.Of(10, RadioactivityUnit.Becquerel);

            Assert.That((a * 2).Value, Is.EqualTo(20));
            Assert.That((a / 2).Value, Is.EqualTo(5));
            Assert.That((a / Radioactivity.Of(5, RadioactivityUnit.Becquerel)).Value, Is.EqualTo(2));
        }

        [Test]
        public void Radioactivity_Comparison_RespectsUnits()
        {
            var small = Radioactivity.Of(1, RadioactivityUnit.Becquerel);
            var large = Radioactivity.Of(1, RadioactivityUnit.Curie);

            Assert.That(large > small, Is.True);
            Assert.That(small < large, Is.True);
            Assert.That(Radioactivity.Of(1000, RadioactivityUnit.Becquerel) == Radioactivity.Of(1, RadioactivityUnit.Parse("kBq")), Is.True);
        }

        [Test]
        public void Radioactivity_Parse_CorrectResult()
        {
            var value = Radioactivity.Parse("5 Bq");

            Assert.That(value.Value, Is.EqualTo(5));
            Assert.That(value.Unit, Is.EqualTo(RadioactivityUnit.Becquerel));
        }
    }
}
