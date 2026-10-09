using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // mu = tau * t (Pa*s), nu = mu / rho (BIPM SI Brochure 9th ed., Table 4; NIST SP 811). Water at 20 C: mu ~ 1.002 mPa*s, rho ~ 998.2 kg/m^3.
    public class DynamicViscosityOperatorTests
    {
        [Test]
        public void Pressure_MultipliedByTime_IsDynamicViscosity()
        {
            var pressure = new Pressure(3, PressureUnit.Pascal);
            var time = new Time(2, (TimeUnit)"s");
            var expectedUnit = DynamicViscosityUnit.CreateFrom(PressureUnit.Pascal, (TimeUnit)"s").ToString();

            OperatorAssert.IsExpected(pressure * time, 6, expectedUnit);
            OperatorAssert.IsExpected(time * pressure, 6, expectedUnit);
        }

        [Test]
        public void DynamicViscosity_DividedByKinematicViscosity_IsDensity()
        {
            var mu = new DynamicViscosity(1.002e-3, DynamicViscosityUnit.BaseUnit);
            var nu = new KinematicViscosity(1.002e-3 / 998.2, KinematicViscosityUnit.BaseUnit);

            var rho = mu / nu;
            Assert.That(rho.ConvertTo(DensityUnit.BaseUnit).Value, Is.EqualTo(998.2).Within(1e-9));
        }

        [Test]
        public void DynamicViscosity_InSIBaseUnit_DividedByKinematicViscosity_KeepsMassAndLengthUnits()
        {
            var mu = new DynamicViscosity(2, DynamicViscosityUnit.SIBaseUnit);
            var nu = new KinematicViscosity(0.5, KinematicViscosityUnit.BaseUnit);

            OperatorAssert.IsExpected(mu / nu, 4, DensityUnit.BaseUnit.ToString());
        }
    }
}
