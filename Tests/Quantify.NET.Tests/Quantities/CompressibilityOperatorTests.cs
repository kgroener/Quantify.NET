using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Isothermal compressibility beta = -(1/V) dV/dp, unit Pa^-1 (IUPAC Green Book 2.2; NIST SP 811).
    public class CompressibilityOperatorTests
    {
        [Test]
        public void Compressibility_MultipliedByPressure_IsDimensionlessRatio()
        {
            // Water: beta ~ 4.6e-10 Pa^-1; 10 MPa compresses it by ~0.46 %.
            var beta = new Compressibility(4.6e-10, CompressibilityUnit.BaseUnit);
            var dp = new Pressure(10, (PressureUnit)"MPa");

            Assert.That(beta * dp, Is.EqualTo(0.0046).Within(1e-12));
            Assert.That(dp * beta, Is.EqualTo(0.0046).Within(1e-12));
        }

        [Test]
        public void Compressibility_InSIBaseUnit_MultipliedByPascal_IsDimensionlessRatio()
        {
            var beta = new Compressibility(2e-9, CompressibilityUnit.SIBaseUnit);
            var dp = new Pressure(5e6, PressureUnit.BaseUnit);

            Assert.That(beta * dp, Is.EqualTo(0.01).Within(1e-12));
        }
    }
}
