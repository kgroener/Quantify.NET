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

        // Gy = J/kg (BIPM SI Brochure 9th ed., Table 4).
        [TestCase(2, "Gy", 70, "kg", 140, "J")]
        [TestCase(1, "J/kg", 1, "g", 0.001, "J")]
        [TestCase(1, "rad", 1, "kg", 0.01, "J")]
        public void AbsorbedDose_MultipliedByMass_IsEnergy(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new AbsorbedDose(a, (AbsorbedDoseUnit)unitA) * new Mass(b, (MassUnit)unitB);
            OperatorAssert.IsExpected(result, expected, expectedUnit);
        }

        [TestCase(10, "Gy", 2, "Gy/s", 5, "s")]
        [TestCase(1, "Gy", 0.5, "Gy/h", 2, "h")]
        [TestCase(100, "rad", 0.5, "Gy/s", 2, "s")]
        public void AbsorbedDose_DividedByAbsorbedDoseRate_IsTime(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new AbsorbedDose(a, (AbsorbedDoseUnit)unitA) / new AbsorbedDoseRate(b, (AbsorbedDoseRateUnit)unitB);
            OperatorAssert.IsExpected(result, expected, expectedUnit);
        }

        [TestCase(10, "Gy", 2, "s", 5, "Gy/s")]
        public void AbsorbedDose_DividedByTime_IsAbsorbedDoseRate(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new AbsorbedDose(a, (AbsorbedDoseUnit)unitA) / new Time(b, (TimeUnit)unitB);
            OperatorAssert.IsExpected(result, expected, ((AbsorbedDoseRateUnit)expectedUnit).ToString());
        }
    }
}
