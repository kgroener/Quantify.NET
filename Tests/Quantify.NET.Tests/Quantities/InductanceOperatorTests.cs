using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Phi = L*I (1 H = 1 Wb/A); BIPM SI Brochure 9th ed., Table 4.
    public class InductanceOperatorTests
    {
        [Test]
        public void Inductance_MultipliedByCurrent_IsMagneticFlux()
        {
            var left = new Inductance(0.5, InductanceUnit.BaseUnit);
            var right = new ElectricCurrent(4, ElectricCurrentUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 2, MagneticFluxUnit.BaseUnit.ToString());
        }

        [Test]
        public void Current_MultipliedByInductance_IsMagneticFlux()
        {
            var left = new ElectricCurrent(4, ElectricCurrentUnit.BaseUnit);
            var right = new Inductance(0.5, InductanceUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 2, MagneticFluxUnit.BaseUnit.ToString());
        }

        [Test]
        public void MagneticFlux_DividedByInductance_IsCurrent()
        {
            var left = new MagneticFlux(2, MagneticFluxUnit.BaseUnit);
            var right = new Inductance(0.5, InductanceUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 4, ElectricCurrentUnit.BaseUnit.ToString());
        }

        [Test]
        public void MagneticFlux_DividedByCurrent_IsInductance()
        {
            var left = new MagneticFlux(2, MagneticFluxUnit.BaseUnit);
            var right = new ElectricCurrent(4, ElectricCurrentUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 0.5, InductanceUnit.BaseUnit.ToString());
        }
    }
}
