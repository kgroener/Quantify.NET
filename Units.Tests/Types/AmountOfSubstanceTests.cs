using Apocalibs.Units.Quantities.SI;
using NUnit.Framework;

namespace Apocalibs.Units.Tests.Types
{
    public class AmountOfSubstanceTests
    {
        [TestCase(1, "mol", 1, "mol")]
        [TestCase(1, "mmol", 6.02214076e+20, "particles")]
        [TestCase(1, "lb-mol", 453.59237, "mol")]
        public void AmountOfSubstance_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new AmountOfSubstance(valueFrom, unitFrom);
            var convertedTo = from.AsUnit(unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);

            var convertedBack = convertedTo.AsUnit(unitFrom);

            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);

            var to = new AmountOfSubstance(expectedValue, unitTo);
            var convertedFrom = to.AsUnit(unitFrom);

            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(3).Ulps);
        }
    }
}