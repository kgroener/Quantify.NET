using Apocalibs.Units.Quantities;
using Apocalibs.Units.Quantities.FluidMechanics.Conditions;
using Apocalibs.Units.Quantities.FluidMechanics.Fluids;
using NUnit.Framework;

namespace Apocalibs.Units.Tests.Types
{
    public class VolumeTests
    {
        [TestCase(1, "m^3", 1, "m^3")]
        [TestCase(1, "m^3", 1000000000, "mm^3")]
        [TestCase(1, "km^3", 1000000000, "m^3")]
        [TestCase(1, "cm^3", 1000, "mm^3")]
        [TestCase(1, "dam^3", 1000000000000, "mm^3")]
        [TestCase(1, "yd^3", 764554.85798399989, "cm^3")]
        [TestCase(1, "m^3", 35.314666721488578, "ft^3")]
        [TestCase(1, "l", 0.001, "m^3")]
        [TestCase(1, "l", 1000, "cc")]
        [TestCase(1, "tbs", 3, "tsp")]
        [TestCase(1, "tbs", 15, "ml")]
        [TestCase(1, "pt (UK)", 1.2009499255048548, "pt (US)")]
        [TestCase(1, "kl", 1E-6, "hm^3")]
        public void Volume_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new Volume(valueFrom, unitFrom);
            var convertedTo = from.AsUnit(unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);

            var convertedBack = convertedTo.AsUnit(unitFrom);

            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);

            var to = new Volume(expectedValue, unitTo);
            var convertedFrom = to.AsUnit(unitFrom);

            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(3).Ulps);
        }

        [TestCase(1, "m^3n", 1, "m^3n")]
        [TestCase(1, "km^3n", 1000000000, "m^3n")]
        [TestCase(1, "ln", 1E-3, "m^3n")]
        public void NormalVolume_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new Volume<Air, NormalConditions>(valueFrom, unitFrom);
            var convertedTo = from.AsUnit(unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);

            var convertedBack = convertedTo.AsUnit(unitFrom);

            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);

            var to = new Volume<Air, NormalConditions>(expectedValue, unitTo);
            var convertedFrom = to.AsUnit(unitFrom);

            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(3).Ulps);
        }
    }
}