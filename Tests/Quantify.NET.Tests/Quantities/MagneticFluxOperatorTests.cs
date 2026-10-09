using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // 1 T = 1 Wb/m^2, Faraday law 1 V = 1 Wb/s, B = Phi/A; BIPM SI Brochure 9th ed., Table 4; NIST SP 811.
    public class MagneticFluxOperatorTests
    {
        [Test]
        public void Flux_DividedByArea_IsFluxDensity()
        {
            var left = new MagneticFlux(0.02, MagneticFluxUnit.BaseUnit);
            var right = new Area(0.04, AreaUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 0.5, MagneticFluxDensityUnit.BaseUnit.ToString());
        }

        [Test]
        public void Flux_DividedByFluxDensity_IsArea()
        {
            var left = new MagneticFlux(0.02, MagneticFluxUnit.BaseUnit);
            var right = new MagneticFluxDensity(0.5, MagneticFluxDensityUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 0.04, AreaUnit.BaseUnit.ToString());
        }

        [Test]
        public void Flux_DividedByTime_IsPotentialDifference()
        {
            var left = new MagneticFlux(0.02, MagneticFluxUnit.BaseUnit);
            var right = new Time(0.01, TimeUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 2, ElectricPotentialDifferenceUnit.BaseUnit.ToString());
        }

        [Test]
        public void FluxDensity_MultipliedByArea_IsFlux()
        {
            var left = new MagneticFluxDensity(0.5, MagneticFluxDensityUnit.BaseUnit);
            var right = new Area(0.04, AreaUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 0.02, MagneticFluxUnit.BaseUnit.ToString());
        }

        [Test]
        public void Area_MultipliedByFluxDensity_IsFlux()
        {
            var left = new Area(0.04, AreaUnit.BaseUnit);
            var right = new MagneticFluxDensity(0.5, MagneticFluxDensityUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 0.02, MagneticFluxUnit.BaseUnit.ToString());
        }
    }
}
