using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // J = F*t = m*dv (1 N*s = 1 kg*m/s); BIPM SI Brochure 9th ed.; NIST SP 811.
    public class ImpulseOperatorTests
    {
        [Test]
        public void Impulse_DividedByTime_IsForce()
        {
            var left = new Impulse(10, ImpulseUnit.BaseUnit);
            var right = new Time(0.2, TimeUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 50, ForceUnit.BaseUnit.ToString());
        }

        [Test]
        public void Impulse_DividedByForce_IsTime()
        {
            var left = new Impulse(10, ImpulseUnit.BaseUnit);
            var right = new Force(50, ForceUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 0.2, TimeUnit.BaseUnit.ToString());
        }

        [Test]
        public void Impulse_DividedByMass_IsVelocity()
        {
            var left = new Impulse(10, ImpulseUnit.BaseUnit);
            var right = new Mass(4, MassUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 2.5, VelocityUnit.BaseUnit.ToString());
        }

        [Test]
        public void Impulse_DividedByVelocity_IsMass()
        {
            var left = new Impulse(10, ImpulseUnit.BaseUnit);
            var right = new Velocity(2.5, VelocityUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 4, MassUnit.BaseUnit.ToString());
        }
    }
}
