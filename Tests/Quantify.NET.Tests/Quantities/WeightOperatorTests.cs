using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // W = m*g; standard gravity 9.80665 m/s^2 (NIST SP 330).
    public class WeightOperatorTests
    {
        [Test]
        public void Weight_DividedByMass_IsAcceleration()
        {
            var left = new Weight(98.0665, WeightUnit.BaseUnit);
            var right = new Mass(10, MassUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 9.80665, AccelerationUnit.BaseUnit.ToString());
        }

        [Test]
        public void Weight_DividedByAcceleration_IsMass()
        {
            var left = new Weight(98.0665, WeightUnit.BaseUnit);
            var right = new Acceleration(9.80665, AccelerationUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 10, MassUnit.BaseUnit.ToString());
        }
    }
}
