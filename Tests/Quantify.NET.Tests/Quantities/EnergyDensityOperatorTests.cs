using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // E = u*V (J/m^3 * m^3 = J); BIPM SI Brochure 9th ed., Table 4.
    public class EnergyDensityOperatorTests
    {
        [Test]
        public void EnergyDensity_MultipliedByVolume_IsEnergy()
        {
            var left = new EnergyDensity(250, EnergyDensityUnit.BaseUnit);
            var right = new Volume(2, VolumeUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 500, EnergyUnit.BaseUnit.ToString());
        }

        [Test]
        public void Volume_MultipliedByEnergyDensity_IsEnergy()
        {
            var left = new Volume(2, VolumeUnit.BaseUnit);
            var right = new EnergyDensity(250, EnergyDensityUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 500, EnergyUnit.BaseUnit.ToString());
        }
    }
}
