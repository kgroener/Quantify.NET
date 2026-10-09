using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Snap is the 4th time derivative of position (m/s^4); NIST SP 811 units.
    public class SnapOperatorTests
    {
        [Test]
        public void Snap_MultipliedByTime_IsJerk()
        {
            var left = new Snap(3, SnapUnit.BaseUnit);
            var right = new Time(2, TimeUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 6, JerkUnit.BaseUnit.ToString());
        }

        [Test]
        public void Time_MultipliedBySnap_IsJerk()
        {
            var left = new Time(2, TimeUnit.BaseUnit);
            var right = new Snap(3, SnapUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 6, JerkUnit.BaseUnit.ToString());
        }

        [Test]
        public void Snap_DividedByTime_IsCrackle()
        {
            var left = new Snap(6, SnapUnit.BaseUnit);
            var right = new Time(2, TimeUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 3, CrackleUnit.BaseUnit.ToString());
        }
    }
}
