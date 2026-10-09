using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // m = M*V (A/m * m^3 = A*m^2); BIPM SI Brochure 9th ed., Table 4; NIST SP 811.
    public class MagnetizationOperatorTests
    {
        [Test]
        public void Magnetization_MultipliedByVolume_IsMagneticMoment()
        {
            var left = new Magnetization(1000, MagnetizationUnit.BaseUnit);
            var right = new Volume(0.002, VolumeUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 2, MagneticMomentUnit.BaseUnit.ToString());
        }

        [Test]
        public void Volume_MultipliedByMagnetization_IsMagneticMoment()
        {
            var left = new Volume(0.002, VolumeUnit.BaseUnit);
            var right = new Magnetization(1000, MagnetizationUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 2, MagneticMomentUnit.BaseUnit.ToString());
        }

        [Test]
        public void MagneticMoment_DividedByVolume_IsMagnetization()
        {
            var left = new MagneticMoment(2, MagneticMomentUnit.BaseUnit);
            var right = new Volume(0.002, VolumeUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 1000, MagnetizationUnit.BaseUnit.ToString());
        }
    }
}
