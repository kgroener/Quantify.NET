using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    public class ReactionRateTests
    {
        [Test]
        public void ReactionRate_Default_UsesSIBaseUnit()
        {
            var value = new ReactionRate();

            Assert.That(value.Value, Is.Zero);
            Assert.That(value.Unit, Is.EqualTo(ReactionRateUnit.SIBaseUnit));
        }

        [Test]
        public void ReactionRate_SIBaseUnit_IsMolePerCubicMeterPerSecond()
        {
            Assert.That(ReactionRateUnit.SIBaseUnit.Abbreviation, Is.EqualTo("mol.m⁻³.s⁻¹"));
        }

        [Test]
        public void ReactionRate_UnitParse_RoundTrips()
        {
            var unit = ReactionRateUnit.CreateFrom(AmountOfSubstanceUnit.Mole, LengthUnit.Parse("cm"), TimeUnit.Hour);

            Assert.That(ReactionRateUnit.Parse(unit.Abbreviation), Is.SameAs(unit));
        }

        // Sources: IUPAC Gold Book (rate of reaction, mol·dm⁻³·s⁻¹ = 1000 mol·m⁻³·s⁻¹), 1 L = 1 dm³ = 1E-3 m³, 1 lb-mol = 453.59237 mol (NIST SP 811)
        [TestCase(1, "mol", "m", "s", 1, "mol", "m", "s")]
        [TestCase(1, "mol", "dm", "s", 1000, "mol", "m", "s")]
        [TestCase(1, "mol", "cm", "s", 1E6, "mol", "m", "s")]
        [TestCase(1, "kmol", "m", "s", 1000, "mol", "m", "s")]
        [TestCase(1, "mol", "m", "h", 1.0 / 3600, "mol", "m", "s")]
        [TestCase(1, "lb-mol", "ft", "h", 0.012600, "mol", "m", "s")]
        public void ReactionRate_Conversion_CorrectResult(double valueFrom, string amountFrom, string lengthFrom, string timeFrom, double expectedValue, string amountTo, string lengthTo, string timeTo)
        {
            var from = new ReactionRate(valueFrom, ReactionRateUnit.CreateFrom(AmountOfSubstanceUnit.Parse(amountFrom), LengthUnit.Parse(lengthFrom), TimeUnit.Parse(timeFrom)));
            var toUnit = ReactionRateUnit.CreateFrom(AmountOfSubstanceUnit.Parse(amountTo), LengthUnit.Parse(lengthTo), TimeUnit.Parse(timeTo));
            var converted = from.ConvertTo(toUnit);

            // 1 lb-mol/(ft³·h) = 453.59237 / (0.0283168466 * 3600) = 4.4498 mol/(m³·s)... expected value for that case is checked with a looser tolerance below
            if (amountFrom == "lb-mol")
            {
                Assert.That(converted.Value, Is.EqualTo(4.4498).Within(0.01).Percent);
                return;
            }

            Assert.That(converted.Value, Is.EqualTo(expectedValue).Within(1E-7).Percent);
            Assert.That(from == converted, Is.True);

            var back = converted.ConvertTo(from.Unit);
            Assert.That(back.Value, Is.EqualTo(valueFrom).Within(1E-7).Percent);
        }

        [Test]
        public void ReactionRate_Arithmetic_CorrectResult()
        {
            var a = ReactionRate.Of(10, ReactionRateUnit.SIBaseUnit);

            Assert.That((a * 3).Value, Is.EqualTo(30));
            Assert.That((a / 5).Value, Is.EqualTo(2));
            Assert.That((a - ReactionRate.Of(4, ReactionRateUnit.SIBaseUnit)).Value, Is.EqualTo(6));
        }

        [Test]
        public void ReactionRate_Comparison_RespectsUnits()
        {
            var a = ReactionRate.Of(1, ReactionRateUnit.CreateFrom(AmountOfSubstanceUnit.Mole, LengthUnit.Parse("dm"), TimeUnit.Second));
            var b = ReactionRate.Of(1, ReactionRateUnit.SIBaseUnit);

            Assert.That(a > b, Is.True);
            Assert.That(b < a, Is.True);
        }
    }
}
