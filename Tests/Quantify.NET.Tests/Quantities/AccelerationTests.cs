using System;
using NUnit.Framework;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    public class AccelerationTests
    {
        [Test]
        public void Acceleration_IsNotSI()
        {
            Assert.That(AccelerationUnit.Dimensions.IsSI(), Is.False);
        }

        [TestCase(1, "m/s^2", 1, "m/s^2")]
        [TestCase(1, "m/s^2", 1, "m.s^-2")]
        [TestCase(20, "m/s^2", 259200, "km/h^2")]
        [TestCase(20, "m.s^-2", 259200, "km.h^-2")]
        [TestCase(2, "km/s^2", 25920000, "km/h^2")]
        [TestCase(2, "km/h^2", 55.555555555555557, "cm/min^2")]
        [TestCase(2, "km/h^2", 55.555555555555557, "cm.min⁻²")]
        public void Acceleration_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new Acceleration(valueFrom, (AccelerationUnit)unitFrom);
            var convertedTo = from.ConvertTo((AccelerationUnit)unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);
            Assert.That(from == convertedTo, Is.True);
            Assert.That(convertedTo == from, Is.True);

            var convertedBack = convertedTo.ConvertTo((AccelerationUnit)unitFrom);

            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);

            var to = new Acceleration(expectedValue, (AccelerationUnit)unitTo);
            var convertedFrom = to.ConvertTo((AccelerationUnit)unitFrom);

            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(3).Ulps);
        }

        [TestCase(10, "m/s^2", "+", 15, "km/h^2", 10.001157407407407, "m.s⁻²")]
        [TestCase(15, "km/h^2", "+", 10, "m/s^2", 129615.0, "km.h⁻²")]
        [TestCase(1, "km/d^2", "-", 1.736, "m/h^2", 0, "km.d⁻²", 1E-4)]
        public void Acceleration_Math_CorrectResult(
            double valueA,
            string unitA,
            string @operator,
            double valueB,
            string unitB,
            double expectedResult,
            string expectedResultUnit,
            double tolerance = 3E-26)
        {
            var a = new Acceleration(valueA, (AccelerationUnit)unitA);
            var b = new Acceleration(valueB, (AccelerationUnit)unitB);

            Acceleration result;
            switch (@operator)
            {
                case "+":
                    result = a + b;
                    break;

                case "-":
                    result = a - b;
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(@operator));
            }

            Assert.That(result.Value, Is.EqualTo(expectedResult).Within(tolerance));
            Assert.That(result.Unit.ToString(), Is.EqualTo(expectedResultUnit));
        }

        //[TestCase(1, "m/s^2", null, "1 m/s^2")]
        //[TestCase(1, "m.s^-2", null, "1 m.s^-2")]
        //[TestCase(1, "m/s^2", "L", "1 meter per second squared")]
        //[TestCase(1, "km/s^2", "s", "1 km/s²")]
        //[TestCase(1, "km/s^2", "S", "1 km/s^2")]
        //[TestCase(1, "km/s^2", "Rs", "1 km·s⁻²")]
        //[TestCase(1, "km/s^2", "RS", "1 km.s^-2")]
        //[TestCase(1, "km/s^2", "L", "1 kilometer per second squared")]
        //[TestCase(1, "m/min^2", "0.00:S", "1.00 m/min^2")]
        //[TestCase(1, "ft/s^2", "0.00:L", "1.00 foot per second squared")]
        //[TestCase(1, "m/ms^2", "0.00:L", "1.00 meter per millisecond squared")]
        //public void Acceleration_ToString_CorrectFormatting(double value, string unit, string format, string expectedResult)
        //{
        //    var quantity = new Acceleration(value, (AccelerationUnit)unit);
        //    Assert.That( quantity.ToString(format), Is.EqualTo(expectedResult));
        //}

        // v = a·t (NIST SP 811, Table 2: m/s² · s = m/s).
        [TestCase(9.80665, "m/s^2", 2, "s", 19.6133, "m.s⁻¹")]
        [TestCase(10, "km/h^2", 30, "min", 5, "km.h⁻¹")]
        [TestCase(1, "m/s^2", 1, "min", 60, "m.s⁻¹")]
        public void Acceleration_MultipliedByTime_IsVelocity(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var acceleration = new Acceleration(a, (AccelerationUnit)unitA);
            var time = new Time(b, (TimeUnit)unitB);

            Quantities.OperatorAssert.IsExpected(acceleration * time, expected, expectedUnit);
            Quantities.OperatorAssert.IsExpected(time * acceleration, expected, expectedUnit);
        }

        // F = m·a, 1 N = 1 kg·m/s² (BIPM SI Brochure 9th ed., Table 4).
        [TestCase(9.80665, "m/s^2", 1, "kg", 9.80665, "kg.m.s⁻²")]
        [TestCase(2, "m/s^2", 500, "g", 1, "g.m.s⁻²")]
        public void Acceleration_MultipliedByMass_IsForce(double a, string unitA, double b, string unitB, double expectedNewton, string expectedUnit)
        {
            var acceleration = new Acceleration(a, (AccelerationUnit)unitA);
            var mass = new Mass(b, (MassUnit)unitB);

            foreach (var force in new[] { acceleration * mass, mass * acceleration })
            {
                Assert.That(force.ConvertTo(ForceUnit.Newton).Value, Is.EqualTo(expectedNewton).Within(1e-9).Percent);
                Assert.That(force.Unit.ToString(), Is.EqualTo(expectedUnit));
            }
        }
    }
}