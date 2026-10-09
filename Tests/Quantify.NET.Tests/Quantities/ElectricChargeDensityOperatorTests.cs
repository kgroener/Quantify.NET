using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Q = rho*V (C/m^3 * m^3 = C); BIPM SI Brochure 9th ed., Table 4.
    public class ElectricChargeDensityOperatorTests
    {
        [Test]
        public void Volume_MultipliedByChargeDensity_IsCharge()
        {
            var left = new Volume(2, VolumeUnit.BaseUnit);
            var right = new ElectricChargeDensity(3, ElectricChargeDensityUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 6, ElectricChargeUnit.BaseUnit.ToString());
        }

        [Test]
        public void Charge_DividedByChargeDensity_IsVolume()
        {
            var left = new ElectricCharge(6, ElectricChargeUnit.BaseUnit);
            var right = new ElectricChargeDensity(3, ElectricChargeDensityUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 2, VolumeUnit.BaseUnit.ToString());
        }
    }
}
