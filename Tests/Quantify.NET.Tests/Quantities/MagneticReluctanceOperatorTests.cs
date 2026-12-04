using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Hopkinson law F = R*Phi (H^-1 * Wb = A); BIPM SI Brochure 9th ed., Table 4; NIST SP 811.
    public class MagneticReluctanceOperatorTests
    {
        [Test]
        public void Reluctance_MultipliedByFlux_IsCurrent()
        {
            var left = new MagneticReluctance(1e6, MagneticReluctanceUnit.BaseUnit);
            var right = new MagneticFlux(1e-4, MagneticFluxUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 100, ElectricCurrentUnit.BaseUnit.ToString());
        }

        [Test]
        public void Flux_MultipliedByReluctance_IsCurrent()
        {
            var left = new MagneticFlux(1e-4, MagneticFluxUnit.BaseUnit);
            var right = new MagneticReluctance(1e6, MagneticReluctanceUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 100, ElectricCurrentUnit.BaseUnit.ToString());
        }

        [Test]
        public void Current_DividedByReluctance_IsFlux()
        {
            var left = new ElectricCurrent(100, ElectricCurrentUnit.BaseUnit);
            var right = new MagneticReluctance(1e6, MagneticReluctanceUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 1e-4, MagneticFluxUnit.BaseUnit.ToString());
        }

        [Test]
        public void Current_DividedByFlux_IsReluctance()
        {
            var left = new ElectricCurrent(100, ElectricCurrentUnit.BaseUnit);
            var right = new MagneticFlux(1e-4, MagneticFluxUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 1e6, MagneticReluctanceUnit.BaseUnit.ToString());
        }
    }
}
