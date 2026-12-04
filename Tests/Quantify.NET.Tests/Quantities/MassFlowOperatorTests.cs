using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // m = q*t, Q = q/rho, F = q*v (rocket thrust); BIPM SI Brochure 9th ed., Table 4; NIST SP 811.
    public class MassFlowOperatorTests
    {
        [Test]
        public void MassFlow_MultipliedByTime_IsMass()
        {
            var left = new MassFlow(2, MassFlowUnit.BaseUnit);
            var right = new Time(30, TimeUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 60, MassUnit.BaseUnit.ToString());
        }

        [Test]
        public void Time_MultipliedByMassFlow_IsMass()
        {
            var left = new Time(30, TimeUnit.BaseUnit);
            var right = new MassFlow(2, MassFlowUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 60, MassUnit.BaseUnit.ToString());
        }

        [Test]
        public void MassFlow_DividedByDensity_IsVolumeFlow()
        {
            var left = new MassFlow(998.2, MassFlowUnit.BaseUnit);
            var right = new Density(998.2, DensityUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 1, VolumeFlowUnit.SIBaseUnit.ToString());
        }

        [Test]
        public void MassFlow_MultipliedByVelocity_IsForce()
        {
            var left = new MassFlow(250, MassFlowUnit.BaseUnit);
            var right = new Velocity(3000, VelocityUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 750000, ForceUnit.BaseUnit.ToString());
        }

        [Test]
        public void Velocity_MultipliedByMassFlow_IsForce()
        {
            var left = new Velocity(3000, VelocityUnit.BaseUnit);
            var right = new MassFlow(250, MassFlowUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 750000, ForceUnit.BaseUnit.ToString());
        }
    }
}
