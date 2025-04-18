using NUnit.Framework;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Units
{
    public class VolumeUnitTests : UnitTestsBase
    {
        [Test]
        public void Test_BaseUnit_Correct()
        {
            var baseUnit = VolumeUnit.SIBaseUnit;

            Assert.That(baseUnit, Is.EqualTo(VolumeUnit.Meter.Cubed));
        }
    }
}