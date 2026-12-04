using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // D = Ḋ·t, Gy/s (BIPM SI Brochure 9th ed., Table 4 and Table 5).
    public class AbsorbedDoseRateTests
    {
        [TestCase(2, "Gy/s", 5, "s", 10, "Gy")]
        [TestCase(0.5, "Gy/h", 2, "h", 1, "Gy")]
        [TestCase(1, "Gy/s", 1, "min", 60, "Gy")]
        public void AbsorbedDoseRate_MultipliedByTime_IsAbsorbedDose(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var rate = new AbsorbedDoseRate(a, (AbsorbedDoseRateUnit)unitA);
            var time = new Time(b, (TimeUnit)unitB);

            OperatorAssert.IsExpected(rate * time, expected, expectedUnit);
            OperatorAssert.IsExpected(time * rate, expected, expectedUnit);
        }
    }
}
