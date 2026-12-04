using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // tau = I*alpha (kg*m^2 * rad/s^2 = N*m); BIPM SI Brochure 9th ed., Table 4; NIST SP 811.
    public class MomentOfInertiaOperatorTests
    {
        [Test]
        public void MomentOfInertia_MultipliedByAngularAcceleration_IsTorque()
        {
            var left = new MomentOfInertia(2, MomentOfInertiaUnit.BaseUnit);
            var right = new AngularAcceleration(3, AngularAccelerationUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 6, TorqueUnit.BaseUnit.ToString());
        }

        [Test]
        public void AngularAcceleration_MultipliedByMomentOfInertia_IsTorque()
        {
            var left = new AngularAcceleration(3, AngularAccelerationUnit.BaseUnit);
            var right = new MomentOfInertia(2, MomentOfInertiaUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 6, TorqueUnit.BaseUnit.ToString());
        }
    }
}
