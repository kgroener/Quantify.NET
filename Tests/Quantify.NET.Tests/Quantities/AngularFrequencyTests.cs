using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // θ = ω·t, rad/s · s = rad (BIPM SI Brochure 9th ed., Table 4/5).
    public class AngularFrequencyTests
    {
        [TestCase(2, "rad", "s", 5, "s", 10, "rad")]
        [TestCase(360, "°", "min", 30, "s", 180, "°")]
        public void AngularFrequency_MultipliedByTime_IsAngle(double a, string angleUnitA, string timeUnitA, double b, string unitB, double expected, string expectedUnit)
        {
            var frequency = new AngularFrequency(a, AngularFrequencyUnit.CreateFrom((AngleUnit)angleUnitA, (TimeUnit)timeUnitA));
            var time = new Time(b, (TimeUnit)unitB);

            OperatorAssert.IsExpected(frequency * time, expected, expectedUnit);
            OperatorAssert.IsExpected(time * frequency, expected, expectedUnit);
        }
    }
}
