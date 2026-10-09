using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // A = V/L, Q = V/t; BIPM SI Brochure 9th ed., Table 4; NIST SP 811.
    public class VolumeOperatorTests
    {
        [Test]
        public void Volume_DividedByLength_IsArea()
        {
            var left = new Volume(6, VolumeUnit.BaseUnit);
            var right = new Length(2, LengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 3, AreaUnit.BaseUnit.ToString());
        }

        [Test]
        public void Volume_DividedByArea_IsLength()
        {
            var left = new Volume(6, VolumeUnit.BaseUnit);
            var right = new Area(3, AreaUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 2, LengthUnit.BaseUnit.ToString());
        }

        [Test]
        public void Volume_DividedByTime_IsVolumeFlow()
        {
            var left = new Volume(1, VolumeUnit.BaseUnit);
            var right = new Time(1, TimeUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 1, VolumeFlowUnit.SIBaseUnit.ToString());
        }

        [Test]
        public void Volume_DividedByVolumeFlow_IsTime()
        {
            var left = new Volume(1, VolumeUnit.BaseUnit);
            var right = new VolumeFlow(1, VolumeFlowUnit.SIBaseUnit);

            OperatorAssert.IsExpected(left / right, 1, TimeUnit.BaseUnit.ToString());
        }
    }
}
