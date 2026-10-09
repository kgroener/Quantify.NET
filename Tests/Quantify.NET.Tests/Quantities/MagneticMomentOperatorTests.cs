using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // m = I*A (A*m^2), tau = m*B (N*m); IUPAC Green Book 3rd ed.; BIPM SI Brochure 9th ed., Table 4; NIST SP 811.
    public class MagneticMomentOperatorTests
    {
        [Test]
        public void Current_MultipliedByArea_IsMagneticMoment()
        {
            var left = new ElectricCurrent(2, ElectricCurrentUnit.BaseUnit);
            var right = new Area(0.01, AreaUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 0.02, MagneticMomentUnit.BaseUnit.ToString());
        }

        [Test]
        public void Area_MultipliedByCurrent_IsMagneticMoment()
        {
            var left = new Area(0.01, AreaUnit.BaseUnit);
            var right = new ElectricCurrent(2, ElectricCurrentUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 0.02, MagneticMomentUnit.BaseUnit.ToString());
        }

        [Test]
        public void MagneticMoment_DividedByArea_IsCurrent()
        {
            var left = new MagneticMoment(0.02, MagneticMomentUnit.BaseUnit);
            var right = new Area(0.01, AreaUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 2, ElectricCurrentUnit.BaseUnit.ToString());
        }

        [Test]
        public void MagneticMoment_DividedByCurrent_IsArea()
        {
            var left = new MagneticMoment(0.02, MagneticMomentUnit.BaseUnit);
            var right = new ElectricCurrent(2, ElectricCurrentUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 0.01, AreaUnit.BaseUnit.ToString());
        }

        [Test]
        public void MagneticMoment_MultipliedByFluxDensity_IsTorque()
        {
            var left = new MagneticMoment(0.02, MagneticMomentUnit.BaseUnit);
            var right = new MagneticFluxDensity(0.5, MagneticFluxDensityUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 0.01, TorqueUnit.BaseUnit.ToString());
        }

        [Test]
        public void FluxDensity_MultipliedByMagneticMoment_IsTorque()
        {
            var left = new MagneticFluxDensity(0.5, MagneticFluxDensityUnit.BaseUnit);
            var right = new MagneticMoment(0.02, MagneticMomentUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 0.01, TorqueUnit.BaseUnit.ToString());
        }
    }
}
