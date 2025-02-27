using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    internal class AbsorbedDoseTests
    {
        [TestCase(1, "J/kg", 1, "Gy")]
        [TestCase(1, "rad", 0.01, "Gy")]
        [TestCase(1, "cal/g", 4184, "J/kg")]
        public void AbsorbedDose_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new AbsorbedDose(valueFrom, (AbsorbedDoseUnit)unitFrom);
            var convertedTo = from.ConvertTo((AbsorbedDoseUnit)unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);
            Assert.That(from == convertedTo, Is.True);
            Assert.That(convertedTo == from, Is.True);

            var convertedBack = convertedTo.ConvertTo((AbsorbedDoseUnit)unitFrom);

            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);

            var to = new AbsorbedDose(expectedValue, (AbsorbedDoseUnit)unitTo);
            var convertedFrom = to.ConvertTo((AbsorbedDoseUnit)unitFrom);

            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(3).Ulps);
        }
    }
}
