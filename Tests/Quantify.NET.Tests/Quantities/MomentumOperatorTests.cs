using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // p = m*v, F = dp/dt; BIPM SI Brochure 9th ed., Table 4; NIST SP 811.
    public class MomentumOperatorTests
    {
        [Test]
        public void Momentum_DividedByMass_IsVelocity()
        {
            var left = new Momentum(30000, MomentumUnit.BaseUnit);
            var right = new Mass(1500, MassUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 20, VelocityUnit.BaseUnit.ToString());
        }

        [Test]
        public void Momentum_DividedByVelocity_IsMass()
        {
            var left = new Momentum(30000, MomentumUnit.BaseUnit);
            var right = new Velocity(20, VelocityUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 1500, MassUnit.BaseUnit.ToString());
        }

        [Test]
        public void Momentum_DividedByTime_IsForce()
        {
            var left = new Momentum(30000, MomentumUnit.BaseUnit);
            var right = new Time(10, TimeUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 3000, ForceUnit.BaseUnit.ToString());
        }
    }
}
