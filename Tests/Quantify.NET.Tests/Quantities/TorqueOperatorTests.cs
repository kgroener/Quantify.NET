using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // W = tau*theta (N*m * rad = J), F = tau/r; BIPM SI Brochure 9th ed., Table 4.
    public class TorqueOperatorTests
    {
        [Test]
        public void Torque_MultipliedByAngle_IsEnergy()
        {
            var left = new Torque(10, TorqueUnit.BaseUnit);
            var right = new Angle(2 * System.Math.PI, AngleUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 20 * System.Math.PI, EnergyUnit.BaseUnit.ToString());
        }

        [Test]
        public void Angle_MultipliedByTorque_IsEnergy()
        {
            var left = new Angle(2 * System.Math.PI, AngleUnit.BaseUnit);
            var right = new Torque(10, TorqueUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 20 * System.Math.PI, EnergyUnit.BaseUnit.ToString());
        }

        [Test]
        public void Torque_DividedByLength_IsForce()
        {
            var left = new Torque(50, TorqueUnit.BaseUnit);
            var right = new Length(0.25, LengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 200, ForceUnit.BaseUnit.ToString());
        }

        [Test]
        public void Torque_DividedByForce_IsLength()
        {
            var left = new Torque(50, TorqueUnit.BaseUnit);
            var right = new Force(200, ForceUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 0.25, LengthUnit.BaseUnit.ToString());
        }
    }
}
