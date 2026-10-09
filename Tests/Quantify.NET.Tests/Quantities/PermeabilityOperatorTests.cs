using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // B = mu*H; mu0 = 1.25663706212e-6 H/m (CODATA 2018).
    public class PermeabilityOperatorTests
    {
        [Test]
        public void Permeability_MultipliedByFieldStrength_IsFluxDensity()
        {
            var left = new Permeability(1.25663706212e-6, PermeabilityUnit.BaseUnit);
            var right = new MagneticFieldStrength(1000, MagneticFieldStrengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 1.25663706212e-3, MagneticFluxDensityUnit.BaseUnit.ToString());
        }

        [Test]
        public void FieldStrength_MultipliedByPermeability_IsFluxDensity()
        {
            var left = new MagneticFieldStrength(1000, MagneticFieldStrengthUnit.BaseUnit);
            var right = new Permeability(1.25663706212e-6, PermeabilityUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 1.25663706212e-3, MagneticFluxDensityUnit.BaseUnit.ToString());
        }

        [Test]
        public void FluxDensity_DividedByPermeability_IsFieldStrength()
        {
            var left = new MagneticFluxDensity(1.25663706212e-3, MagneticFluxDensityUnit.BaseUnit);
            var right = new Permeability(1.25663706212e-6, PermeabilityUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 1000, MagneticFieldStrengthUnit.BaseUnit.ToString());
        }
    }
}
