using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // W = P*t, P = tau*omega, I = P/Omega; BIPM SI Brochure 9th ed., Table 4; NIST SP 811.
    public class PowerOperatorTests
    {
        [Test]
        public void Time_MultipliedByPower_IsEnergy()
        {
            var left = new Time(3600, TimeUnit.BaseUnit);
            var right = new Power(1000, PowerUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 3600000, EnergyUnit.BaseUnit.ToString());
        }

        [Test]
        public void Power_DividedByAngularVelocity_IsTorque()
        {
            var left = new Power(1000, PowerUnit.BaseUnit);
            var right = new AngularVelocity(100, AngularVelocityUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 10, TorqueUnit.BaseUnit.ToString());
        }

        [Test]
        public void Power_DividedByTorque_IsAngularVelocity()
        {
            var left = new Power(1000, PowerUnit.BaseUnit);
            var right = new Torque(10, TorqueUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 100, AngularVelocityUnit.BaseUnit.ToString());
        }

        [Test]
        public void Power_DividedBySolidAngle_IsRadiantIntensity()
        {
            var left = new Power(4 * System.Math.PI, PowerUnit.BaseUnit);
            var right = new SolidAngle(4 * System.Math.PI, SolidAngleUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 1, RadiantIntensityUnit.BaseUnit.ToString());
        }
    }
}
