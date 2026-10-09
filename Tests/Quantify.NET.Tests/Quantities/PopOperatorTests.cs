using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Pop is the 6th time derivative of position (m/s^6); NIST SP 811 units.
    public class PopOperatorTests
    {
        [Test]
        public void Pop_MultipliedByTime_IsCrackle()
        {
            var left = new Pop(4, PopUnit.BaseUnit);
            var right = new Time(2, TimeUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 8, CrackleUnit.BaseUnit.ToString());
        }

        [Test]
        public void Time_MultipliedByPop_IsCrackle()
        {
            var left = new Time(2, TimeUnit.BaseUnit);
            var right = new Pop(4, PopUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 8, CrackleUnit.BaseUnit.ToString());
        }
    }
}
