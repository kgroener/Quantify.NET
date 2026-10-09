using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // P = E*A; standard test condition irradiance 1000 W/m^2 (IEC 60904-3).
    public class IrradianceOperatorTests
    {
        [Test]
        public void Irradiance_MultipliedByArea_IsPower()
        {
            var left = new Irradiance(1000, IrradianceUnit.BaseUnit);
            var right = new Area(1.6, AreaUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 1600, PowerUnit.BaseUnit.ToString());
        }

        [Test]
        public void Area_MultipliedByIrradiance_IsPower()
        {
            var left = new Area(1.6, AreaUnit.BaseUnit);
            var right = new Irradiance(1000, IrradianceUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 1600, PowerUnit.BaseUnit.ToString());
        }

        [Test]
        public void Power_DividedByIrradiance_IsArea()
        {
            var left = new Power(1600, PowerUnit.BaseUnit);
            var right = new Irradiance(1000, IrradianceUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 1.6, AreaUnit.BaseUnit.ToString());
        }
    }
}
