using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // ω = α·t, rad/s² · s = rad/s (BIPM SI Brochure 9th ed., Table 5).
    public class AngularAccelerationTests
    {
        [TestCase(2, "rad", "s", 5, "s", 10, "rad·s⁻¹")]
        [TestCase(60, "°", "min", 30, "s", 30, "°·min⁻¹")]
        public void AngularAcceleration_MultipliedByTime_IsAngularVelocity(double a, string angleUnitA, string timeUnitA, double b, string unitB, double expected, string expectedUnit)
        {
            var acceleration = new AngularAcceleration(a, AngularAccelerationUnit.CreateFrom((AngleUnit)angleUnitA, (TimeUnit)timeUnitA));
            var time = new Time(b, (TimeUnit)unitB);

            OperatorAssert.IsExpected(acceleration * time, expected, expectedUnit);
            OperatorAssert.IsExpected(time * acceleration, expected, expectedUnit);
        }
    }
}
