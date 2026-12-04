using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // j = da/dt, s = dj/dt (m/s^3, m/s^4); ISO 2041 / NIST SP 811 units.
    public class JerkOperatorTests
    {
        [Test]
        public void Jerk_MultipliedByTime_IsAcceleration()
        {
            var left = new Jerk(2, JerkUnit.BaseUnit);
            var right = new Time(3, TimeUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 6, AccelerationUnit.BaseUnit.ToString());
        }

        [Test]
        public void Time_MultipliedByJerk_IsAcceleration()
        {
            var left = new Time(3, TimeUnit.BaseUnit);
            var right = new Jerk(2, JerkUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 6, AccelerationUnit.BaseUnit.ToString());
        }

        [Test]
        public void Jerk_DividedByTime_IsSnap()
        {
            var left = new Jerk(6, JerkUnit.BaseUnit);
            var right = new Time(2, TimeUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 3, SnapUnit.BaseUnit.ToString());
        }

        [Test]
        public void Acceleration_DividedByJerk_IsTime()
        {
            var left = new Acceleration(6, AccelerationUnit.BaseUnit);
            var right = new Jerk(2, JerkUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 3, TimeUnit.BaseUnit.ToString());
        }

        [Test]
        public void Acceleration_DividedByTime_IsJerk()
        {
            var left = new Acceleration(6, AccelerationUnit.BaseUnit);
            var right = new Time(3, TimeUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 2, JerkUnit.BaseUnit.ToString());
        }
    }
}
