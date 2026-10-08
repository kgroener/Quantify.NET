using NUnit.Framework;
using Quantify.NET.Quantities.Units;
using System.Globalization;

namespace Quantify.NET.Tests.Units
{
    public class AccelerationUnitTests
    {
        [Test]
        public void AccelerationUnit_BaseUnit_Correct()
        {
            var baseUnit = AccelerationUnit.SIBaseUnit;
            Assert.That(baseUnit.Abbreviation, Is.EqualTo("m.s⁻²"));
            Assert.That(baseUnit.Name, Is.EqualTo("meter per second squared"));
        }

        [Test]
        public void AccelerationUnit_Create_CorrectUnit()
        {
            var lengthUnit = LengthUnit.Meter;
            var timeUnit = TimeUnit.Second;
            var accelerationUnit = AccelerationUnit.CreateFrom(lengthUnit, timeUnit);

            Assert.That(accelerationUnit.Abbreviation, Is.EqualTo("m.s⁻²"));
            Assert.That(accelerationUnit.Name, Is.EqualTo("meter per second squared"));
        }

        [Test]
        public void PrefixedAccelerationUnitBuilder_Create_CorrectPrefix()
        {
            var prefixedUnit = AccelerationUnit.Kilo.Meter.Per.Micro.Second.Squared;

            Assert.That(prefixedUnit.Abbreviation, Is.EqualTo("km.µs⁻²"));
        }

        [Test]
        public void AccelerationUnit_CompositeUnits_Correct()
        {
            var meterPerSecondSquared = AccelerationUnit.Meter.Per.Second.Squared;
            Assert.That(meterPerSecondSquared.Abbreviation, Is.EqualTo("m.s⁻²"));
            Assert.That(meterPerSecondSquared.Name, Is.EqualTo("meter per second squared"));
        }

        [TestCase("m.s^-2", "meter per second squared")]
        [TestCase("km/s^2", "kilometer per second squared")]
        [TestCase("km/ms^2", "kilometer per millisecond squared")]
        [TestCase("Tm.ms⁻²", "terameter per millisecond squared")]
        [TestCase("m.m⁻²", "meter per minute squared")]
        [TestCase("m/min²", "meter per minute squared")]
        [TestCase("m/s^2", "meter per second squared")]
        [TestCase("m*s^-2", "meter per second squared")]
        [TestCase("m/s2", "meter per second squared")]
        [TestCase("m.s-2", "meter per second squared")]
        [TestCase(" m / s^2 ", "meter per second squared")]
        public void AccelerationUnit_CorrectlyParsed(string toParse, string expectedName)
        {
            AccelerationUnit accelerationUnit = AccelerationUnit.Parse(toParse, CultureInfo.InvariantCulture);

            Assert.That(accelerationUnit.Name, Is.EqualTo(expectedName));
        }
    }
}
