using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // P = W/t, F = W/s; BIPM SI Brochure 9th ed., Table 4.
    public class WorkOperatorTests
    {
        [Test]
        public void Work_DividedByTime_IsPower()
        {
            var left = new Work(3600, WorkUnit.BaseUnit);
            var right = new Time(60, TimeUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 60, PowerUnit.BaseUnit.ToString());
        }

        [Test]
        public void Work_DividedByLength_IsForce()
        {
            var left = new Work(100, WorkUnit.BaseUnit);
            var right = new Length(4, LengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 25, ForceUnit.BaseUnit.ToString());
        }
    }
}
