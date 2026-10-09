using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // p = F/A, a = F/m, J = F*t, P = F*v, W = F*s; BIPM SI Brochure 9th ed., Table 4; standard gravity 9.80665 m/s^2 (NIST SP 330).
    public class ForceOperatorTests
    {
        [Test]
        public void Force_DividedByArea_IsPressure()
        {
            var left = new Force(1000, ForceUnit.BaseUnit);
            var right = new Area(0.5, AreaUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 2000, PressureUnit.BaseUnit.ToString());
        }

        [Test]
        public void Force_DividedByPressure_IsArea()
        {
            var left = new Force(1000, ForceUnit.BaseUnit);
            var right = new Pressure(2000, PressureUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 0.5, AreaUnit.BaseUnit.ToString());
        }

        [Test]
        public void Force_DividedByMass_IsAcceleration()
        {
            var left = new Force(9.80665, ForceUnit.BaseUnit);
            var right = new Mass(1, MassUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 9.80665, AccelerationUnit.BaseUnit.ToString());
        }

        [Test]
        public void Force_DividedByAcceleration_IsMass()
        {
            var left = new Force(98.0665, ForceUnit.BaseUnit);
            var right = new Acceleration(9.80665, AccelerationUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 10, MassUnit.BaseUnit.ToString());
        }

        [Test]
        public void Force_MultipliedByTime_IsImpulse()
        {
            var left = new Force(50, ForceUnit.BaseUnit);
            var right = new Time(0.2, TimeUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 10, ImpulseUnit.BaseUnit.ToString());
        }

        [Test]
        public void Time_MultipliedByForce_IsImpulse()
        {
            var left = new Time(0.2, TimeUnit.BaseUnit);
            var right = new Force(50, ForceUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 10, ImpulseUnit.BaseUnit.ToString());
        }

        [Test]
        public void Force_MultipliedByVelocity_IsPower()
        {
            var left = new Force(200, ForceUnit.BaseUnit);
            var right = new Velocity(3, VelocityUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 600, PowerUnit.BaseUnit.ToString());
        }

        [Test]
        public void Velocity_MultipliedByForce_IsPower()
        {
            var left = new Velocity(3, VelocityUnit.BaseUnit);
            var right = new Force(200, ForceUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 600, PowerUnit.BaseUnit.ToString());
        }

        [Test]
        public void Force_MultipliedByLength_IsEnergy()
        {
            var left = new Force(10, ForceUnit.BaseUnit);
            var right = new Length(5, LengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 50, EnergyUnit.BaseUnit.ToString());
        }

        [Test]
        public void Length_MultipliedByForce_IsEnergy()
        {
            var left = new Length(5, LengthUnit.BaseUnit);
            var right = new Force(10, ForceUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 50, EnergyUnit.BaseUnit.ToString());
        }
    }
}
