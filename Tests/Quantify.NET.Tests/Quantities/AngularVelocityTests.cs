using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Rotational kinematics/dynamics (BIPM SI Brochure 9th ed., Table 5; NIST SP 811 §7.10, rad = 1).
    public class AngularVelocityTests
    {
        private static AngularVelocity Omega(double value, string angle, string time) =>
            new(value, AngularVelocityUnit.CreateFrom((AngleUnit)angle, (TimeUnit)time));

        // α = ω / t
        [TestCase(10, "rad", "s", 2, "s", 5, "rad.s⁻²")]
        [TestCase(360, "°", "min", 30, "s", 720, "°.min⁻²")]
        public void AngularVelocity_DividedByTime_IsAngularAcceleration(double a, string angleA, string timeA, double b, string unitB, double expected, string expectedUnit)
        {
            OperatorAssert.IsExpected(Omega(a, angleA, timeA) / new Time(b, (TimeUnit)unitB), expected, expectedUnit);
        }

        // θ = ω·t
        [TestCase(2, "rad", "s", 5, "s", 10, "rad")]
        [TestCase(360, "°", "min", 30, "s", 180, "°")]
        public void AngularVelocity_MultipliedByTime_IsAngle(double a, string angleA, string timeA, double b, string unitB, double expected, string expectedUnit)
        {
            var omega = Omega(a, angleA, timeA);
            var time = new Time(b, (TimeUnit)unitB);

            OperatorAssert.IsExpected(omega * time, expected, expectedUnit);
            OperatorAssert.IsExpected(time * omega, expected, expectedUnit);
        }

        // L = I·ω, kg·m²·rad/s = kg·m²/s
        [TestCase(5, "rad", "s", 2, "kg", "m", 10, "s")]
        [TestCase(180, "°", "s", 2, "kg", "m", 6.283185307179586, "s")]
        public void AngularVelocity_MultipliedByMomentOfInertia_IsAngularMomentum(double a, string angleA, string timeA, double b, string massB, string lengthB, double expected, string expectedTime)
        {
            var omega = Omega(a, angleA, timeA);
            var inertia = new MomentOfInertia(b, MomentOfInertiaUnit.CreateFrom((MassUnit)massB, (LengthUnit)lengthB));
            var expectedUnit = AngularMomentumUnit.CreateFrom((MassUnit)massB, (LengthUnit)lengthB, (TimeUnit)expectedTime).ToString();

            OperatorAssert.IsExpected(omega * inertia, expected, expectedUnit);
            OperatorAssert.IsExpected(inertia * omega, expected, expectedUnit);
        }

        // P = τ·ω, 1 N·m · 1 rad/s = 1 W
        [TestCase(10, "rad", "s", 3, 30)]
        [TestCase(60, "rad", "min", 4, 4)]
        [TestCase(360, "°", "s", 1, 6.283185307179586)]
        public void AngularVelocity_MultipliedByTorque_IsPower(double a, string angleA, string timeA, double torqueNewtonMeter, double expectedWatt)
        {
            var omega = Omega(a, angleA, timeA);
            var torque = new Torque(torqueNewtonMeter, TorqueUnit.BaseUnit);

            OperatorAssert.IsExpected(omega * torque, expectedWatt, "W");
            OperatorAssert.IsExpected(torque * omega, expectedWatt, "W");
        }
    }
}
