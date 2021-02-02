using Apocalibs.Units.Helpers;
using Apocalibs.Units.Types;
using Apocalibs.Units.Types.Metadata;
using NUnit.Framework;

namespace Units.Tests.Types
{
    public class VelocityTests
    {
        [TestCase(1, "m/s", 1, "m/s")]
        [TestCase(1, "m/s", 1, "m.s^-1")]
        [TestCase(20, "m/s", 72, "km/h")]
        [TestCase(20, "m.s^-1", 72, "km.h^-1")]
        [TestCase(1, "ft/s", 0.68181817936319999, "mph")]
        [TestCase(1, "mph", 1, "mi/h")]
        public void Length_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new Velocity(valueFrom, unitFrom);
            var convertedTo = from.AsUnit(unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);

            var convertedBack = convertedTo.AsUnit(unitFrom);

            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);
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
            Assert.IsTrue(UnitHelper.TryGetBaseUnit(unit, new VelocityMetadata(), out var factor, out var baseUnit));

            Assert.That(baseUnit, Is.EqualTo(expectedBaseUnit));
            Assert.That(factor, Is.EqualTo(expectedFactor).Within(1).Ulps);
        }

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
    }
}
