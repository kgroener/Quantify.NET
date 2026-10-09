using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // mu = rho*nu; water at 20 C nu ~ 1.004e-6 m^2/s, rho ~ 998.2 kg/m^3 (NIST/IAPWS).
    public class KinematicViscosityOperatorTests
    {
        [Test]
        public void Density_MultipliedByKinematicViscosity_IsDynamicViscosity()
        {
            var left = new Density(998.2, DensityUnit.BaseUnit);
            var right = new KinematicViscosity(1.004e-6, KinematicViscosityUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 1.0021928e-3, DynamicViscosityUnit.BaseUnit.ToString());
        }
    }
}
