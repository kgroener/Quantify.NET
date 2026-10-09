using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // ω = θ / t, unit rad/s (BIPM SI Brochure 9th ed., Table 4/5; NIST SP 811 §7.10).
    public class AngleTests
    {
        [TestCase(10, "rad", 2, "s", 5, "rad.s⁻¹")]
        [TestCase(360, "°", 1, "min", 360, "°.min⁻¹")]
        public void Angle_DividedByTime_IsAngularFrequency(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new Angle(a, (AngleUnit)unitA) / new Time(b, (TimeUnit)unitB);
            OperatorAssert.IsExpected(result, expected, expectedUnit);
        }

        [TestCase(10, "rad", 2, "rad", "s", 5, "s")]
        [TestCase(720, "°", 360, "°", "min", 2, "min")]
        [TestCase(3.141592653589793, "rad", 180, "°", "s", 1, "s")]
        public void Angle_DividedByAngularFrequency_IsTime(double a, string unitA, double b, string angleUnitB, string timeUnitB, double expected, string expectedUnit)
        {
            var frequency = new AngularFrequency(b, AngularFrequencyUnit.CreateFrom((AngleUnit)angleUnitB, (TimeUnit)timeUnitB));
            OperatorAssert.IsExpected(new Angle(a, (AngleUnit)unitA) / frequency, expected, expectedUnit);
        }

        [TestCase(10, "rad", 2, "rad", "s", 5, "s")]
        [TestCase(720, "°", 360, "°", "min", 2, "min")]
        public void Angle_DividedByAngularVelocity_IsTime(double a, string unitA, double b, string angleUnitB, string timeUnitB, double expected, string expectedUnit)
        {
            var velocity = new AngularVelocity(b, AngularVelocityUnit.CreateFrom((AngleUnit)angleUnitB, (TimeUnit)timeUnitB));
            OperatorAssert.IsExpected(new Angle(a, (AngleUnit)unitA) / velocity, expected, expectedUnit);
        }
    }
}
