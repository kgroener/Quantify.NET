using NUnit.Framework;
using Quantify.NET.Quantities.Units;
using Length = Quantify.NET.Quantities.Length;
using QuantityRatio = Quantify.NET.Quantities.Ratio<double>;

#pragma warning disable CS0618 // Verifies backwards compatibility of the obsolete Values.Ratio types
using LegacyRatio = Quantify.NET.Values.Ratio<double>;
using LegacyLengthRatio = Quantify.NET.Values.Ratio<Quantify.NET.Quantities.Length, double>;

namespace Quantify.NET.Tests.Values
{
    public class ObsoleteRatioTests
    {
        [TestCase(1d, "cm", 2d, "cm", 0.5d)]
        [TestCase(1d, "cm", 2d, "m", 0.005d)]
        [TestCase(1d, "m", 20d, "dam", 0.005d)]
        public void Division_AssignedToLegacyQuantityRatio_KeepsUnitlessValue(double a, string unitA, double b, string unitB, double expected)
        {
            var lengthA = new Length(a, LengthUnit.Parse(unitA));
            var lengthB = new Length(b, LengthUnit.Parse(unitB));

            LegacyLengthRatio ratio = lengthA / lengthB;

            Assert.That(ratio.Value, Is.EqualTo(expected).Within(1).Ulps);
        }

        [Test]
        public void Division_AssignedToLegacyRatio_KeepsUnitlessValue()
        {
            var lengthA = new Length(1, LengthUnit.Centi.Meter);
            var lengthB = new Length(2, LengthUnit.Meter);

            LegacyRatio ratio = lengthA / lengthB;

            Assert.That(ratio.Value, Is.EqualTo(0.005d).Within(1).Ulps);
        }

        [Test]
        public void QuantityRatio_WithRatioUnit_ConvertsToLegacyRatioInBaseUnit()
        {
            var percentage = new QuantityRatio(25, RatioUnit.Percent);

            LegacyRatio ratio = percentage;

            Assert.That(ratio.Value, Is.EqualTo(0.25d).Within(1).Ulps);
        }

        [Test]
        public void LegacyRatio_ImplicitConversions_StillWork()
        {
            var lengthRatio = new LegacyLengthRatio(0.5d);

            LegacyRatio ratio = lengthRatio;
            double value = ratio;

            Assert.That(value, Is.EqualTo(0.5d));
        }
    }
}
