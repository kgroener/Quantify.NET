using Apocalibs.Units.Helpers;
using Apocalibs.Units.Metadata.Mechanics.Kinematics;
using Apocalibs.Units.Quantities.Mechanics.Kinematics;
using Apocalibs.Units.Quantities.SI;
using NUnit.Framework;
using System;

namespace Apocalibs.Units.Tests.Types
{
    public class VelocityTests
    {
        [TestCase(1, "m", 1, "s", 1, "m.s^-1")]
        [TestCase(1, "m", 0.5, "mo", 2, "m.mo^-1")]
        [TestCase(5, "ft", 2, "h", 2.5, "ft.h^-1")]
        public void CreateVelocityByLengthAndTime(double length, string lengthUnit, double time, string timeUnit, double velocity, string velocityUnit)
        {
            var l = new Length(length, lengthUnit);
            var t = new Time(time, timeUnit);

            var v = l / t;

            Assert.AreEqual(velocity, v.Value);
            Assert.AreEqual(velocityUnit, v.Unit);
        }

        [TestCase("m.s^-1", "m.s^-1", 1)]
        [TestCase("m/s", "m.s^-1", 1)]
        [TestCase("km/h", "m.h^-1", 1000)]
        [TestCase("m/ms", "m.s^-1", 1000)]
        [TestCase("m/ks", "m.s^-1", 0.001)]
        [TestCase("km/ms", "m.s^-1", 1000000)]
        [TestCase("km/ks", "m.s^-1", 1)]
        public void TryGetBaseUnit_ExpectedBaseUnitAndFactor(string unit, string expectedBaseUnit, double expectedFactor)
        {
            Assert.IsTrue(UnitHelper.TryGetBaseUnit(unit, new VelocityMetadata(), out var factor, out var baseUnit, out _));

            Assert.That(baseUnit, Is.EqualTo(expectedBaseUnit));
            Assert.That(factor, Is.EqualTo(expectedFactor).Within(1).Ulps);
        }

        [TestCase(1, "m/s", 1, "m/s")]
        [TestCase(1, "m/s", 1, "m.s^-1")]
        [TestCase(20, "m/s", 72, "km/h")]
        [TestCase(20, "m.s^-1", 72, "km.h^-1")]
        [TestCase(1, "ft/s", 0.68181817936319999, "mph")]
        [TestCase(1, "mph", 1, "mi/h")]
        public void Velocity_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new Velocity(valueFrom, unitFrom);
            var convertedTo = from.AsUnit(unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);

            var convertedBack = convertedTo.AsUnit(unitFrom);

            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);

            var to = new Velocity(expectedValue, unitTo);
            var convertedFrom = to.AsUnit(unitFrom);

            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(3).Ulps);
        }

        [TestCase(10, "m/s", "+", 15, "km/h", 14.166666666666668, "m/s")]
        [TestCase(15, "km/h", "+", 10, "m/s", 51, "km/h")]
        [TestCase(1, "km/d", "-", 41.66666666666666666, "m/h", 0, "km/d")]
        [TestCase(1, "c", "-", 1, "ly/yr", 0, "c", 1E-3)]
        public void Velocity_Math_CorrectResult(double valueA, string unitA, string @operator, double valueB, string unitB, double expectedResult, string expectedResultUnit,
            double? tolerance = 3E-16)
        {
            var a = new Velocity(valueA, unitA);
            var b = new Velocity(valueB, unitB);

            Velocity result;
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
            Assert.That(result.Unit, Is.EqualTo(expectedResultUnit));
        }

        [TestCase(1, "m/s", null, "1 m/s")]
        [TestCase(1, "m.s^-1", null, "1 m.s^-1")]
        [TestCase(1, "m/s", "L", "1 meter per second")]
        [TestCase(1, "km/s", "S", "1 km/s")]
        [TestCase(1, "km/s", "L", "1 kilometer per second")]
        [TestCase(1, "m/min", "0.00:S", "1.00 m/min")]
        [TestCase(1, "ft/s", "0.00:L", "1.00 foot per second")]
        [TestCase(1, "m/ms", "0.00:L", "1.00 meter per millisecond")]
        public void Velocity_ToString_CorrectFormatting(double value, string unit, string format, string expectedResult)
        {
            var quantity = new Velocity(value, unit);
            Assert.AreEqual(expectedResult, quantity.ToString(format));
        }
    }
}