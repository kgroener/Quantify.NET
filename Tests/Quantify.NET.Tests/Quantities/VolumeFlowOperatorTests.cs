using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // V = Q*t, q = rho*Q, v = Q/A, P = p*Q (hydraulic power); BIPM SI Brochure 9th ed., Table 4; NIST SP 811.
    public class VolumeFlowOperatorTests
    {
        [Test]
        public void VolumeFlow_MultipliedByTime_IsVolume()
        {
            var left = new VolumeFlow(1, VolumeFlowUnit.SIBaseUnit);
            var right = new Time(2, TimeUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 2, VolumeUnit.BaseUnit.ToString());
        }

        [Test]
        public void Time_MultipliedByVolumeFlow_IsVolume()
        {
            var left = new Time(2, TimeUnit.BaseUnit);
            var right = new VolumeFlow(1, VolumeFlowUnit.SIBaseUnit);

            OperatorAssert.IsExpected(left * right, 2, VolumeUnit.BaseUnit.ToString());
        }

        [Test]
        public void VolumeFlow_MultipliedByDensity_IsMassFlow()
        {
            var left = new VolumeFlow(1, VolumeFlowUnit.SIBaseUnit);
            var right = new Density(998.2, DensityUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 998.2, MassFlowUnit.BaseUnit.ToString());
        }

        [Test]
        public void Density_MultipliedByVolumeFlow_IsMassFlow()
        {
            var left = new Density(998.2, DensityUnit.BaseUnit);
            var right = new VolumeFlow(1, VolumeFlowUnit.SIBaseUnit);

            OperatorAssert.IsExpected(left * right, 998.2, MassFlowUnit.BaseUnit.ToString());
        }

        [Test]
        public void VolumeFlow_DividedByArea_IsVelocity()
        {
            var left = new VolumeFlow(1, VolumeFlowUnit.SIBaseUnit);
            var right = new Area(0.5, AreaUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 2, VelocityUnit.BaseUnit.ToString());
        }

        [Test]
        public void VolumeFlow_MultipliedByPressure_IsPower()
        {
            var left = new VolumeFlow(1, VolumeFlowUnit.SIBaseUnit);
            var right = new Pressure(2e5, PressureUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 2e5, PowerUnit.BaseUnit.ToString());
        }

        [Test]
        public void Pressure_MultipliedByVolumeFlow_IsPower()
        {
            var left = new Pressure(2e5, PressureUnit.BaseUnit);
            var right = new VolumeFlow(1, VolumeFlowUnit.SIBaseUnit);

            OperatorAssert.IsExpected(left * right, 2e5, PowerUnit.BaseUnit.ToString());
        }
    }
}
