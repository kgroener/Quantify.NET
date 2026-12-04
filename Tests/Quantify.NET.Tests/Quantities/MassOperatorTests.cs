using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // p = m*v, q = m/t, C = m*c; water c ~ 4184 J/(kg*K) (NIST Chemistry WebBook); BIPM SI Brochure 9th ed., Table 4; NIST SP 811.
    public class MassOperatorTests
    {
        [Test]
        public void Mass_MultipliedByVelocity_IsMomentum()
        {
            var left = new Mass(1500, MassUnit.BaseUnit);
            var right = new Velocity(20, VelocityUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 30000, MomentumUnit.BaseUnit.ToString());
        }

        [Test]
        public void Velocity_MultipliedByMass_IsMomentum()
        {
            var left = new Velocity(20, VelocityUnit.BaseUnit);
            var right = new Mass(1500, MassUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 30000, MomentumUnit.BaseUnit.ToString());
        }

        [Test]
        public void Mass_DividedByTime_IsMassFlow()
        {
            var left = new Mass(60, MassUnit.BaseUnit);
            var right = new Time(30, TimeUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 2, MassFlowUnit.BaseUnit.ToString());
        }

        [Test]
        public void Mass_DividedByMassFlow_IsTime()
        {
            var left = new Mass(60, MassUnit.BaseUnit);
            var right = new MassFlow(2, MassFlowUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 30, TimeUnit.BaseUnit.ToString());
        }

        [Test]
        public void Mass_MultipliedBySpecificHeatCapacity_IsHeatCapacity()
        {
            var left = new Mass(2, MassUnit.BaseUnit);
            var right = new SpecificHeatCapacity(4184, SpecificHeatCapacityUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 8368, HeatCapacityUnit.BaseUnit.ToString());
        }

        [Test]
        public void SpecificHeatCapacity_MultipliedByMass_IsHeatCapacity()
        {
            var left = new SpecificHeatCapacity(4184, SpecificHeatCapacityUnit.BaseUnit);
            var right = new Mass(2, MassUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 8368, HeatCapacityUnit.BaseUnit.ToString());
        }
    }
}
