using NUnit.Framework;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    public class AmountOfSubstanceTests
    {
        [Test]
        public void AmountOfSubstance_IsSI()
        {
            Assert.That(AmountOfSubstanceUnit.Dimensions.IsSI(), Is.True);
        }

        [TestCase(1, "mol", 1, "mol")]
        [TestCase(1, "mmol", 0.001, "mol")]
        [TestCase(1, "lb-mol", 453.59237, "mol")]
        public void AmountOfSubstance_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new AmountOfSubstance(valueFrom, (AmountOfSubstanceUnit)unitFrom);
            var convertedTo = from.ConvertTo((AmountOfSubstanceUnit)unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);
            Assert.That(from == convertedTo, Is.True);
            Assert.That(convertedTo == from, Is.True);

            var convertedBack = convertedTo.ConvertTo((AmountOfSubstanceUnit)unitFrom);

            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);

            var to = new AmountOfSubstance(expectedValue, (AmountOfSubstanceUnit)unitTo);
            var convertedFrom = to.ConvertTo((AmountOfSubstanceUnit)unitFrom);

            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(3).Ulps);
        }
    }
}