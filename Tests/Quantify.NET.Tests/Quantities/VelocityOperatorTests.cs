using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // s = v*t, a = v/t; BIPM SI Brochure 9th ed., Table 4; NIST SP 811.
    public class VelocityOperatorTests
    {
        [Test]
        public void Velocity_MultipliedByTime_IsLength()
        {
            var left = new Velocity(10, VelocityUnit.BaseUnit);
            var right = new Time(5, TimeUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 50, LengthUnit.BaseUnit.ToString());
        }

        [Test]
        public void Time_MultipliedByVelocity_IsLength()
        {
            var left = new Time(5, TimeUnit.BaseUnit);
            var right = new Velocity(10, VelocityUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 50, LengthUnit.BaseUnit.ToString());
        }

        [Test]
        public void Velocity_DividedByTime_IsAcceleration()
        {
            var left = new Velocity(9.80665, VelocityUnit.BaseUnit);
            var right = new Time(1, TimeUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 9.80665, AccelerationUnit.BaseUnit.ToString());
        }

        [Test]
        public void Velocity_DividedByAcceleration_IsTime()
        {
            var left = new Velocity(98.0665, VelocityUnit.BaseUnit);
            var right = new Acceleration(9.80665, AccelerationUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 10, TimeUnit.BaseUnit.ToString());
        }
    }
}
