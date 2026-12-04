using NUnit.Framework;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities.Units
{
    [TestFixture]
    public class CentrifugalForceUnitTests
    {
        [Test]
        public void CreateFrom_ForceAndAngleUnits_ReturnsCorrectCentrifugalForceUnit()
        {
            // Arrange
            var force = ForceUnit.Newton;
            var angle = AngleUnit.Radian;

            // Act
            var result = CentrifugalForceUnit.CreateFrom(force, angle);

            // Assert
            Assert.That(result.Abbreviation, Is.EqualTo("N·rad"));
            Assert.That(result.Name, Is.EqualTo("newton radian"));
            Assert.That(result.FactorToBase, Is.EqualTo(force.FactorToBase * angle.FactorToBase));
        }

        [Test]
        public void CreateFrom_MassLengthAngleAndTimeUnits_ReturnsCorrectCentrifugalForceUnit()
        {
            // Arrange
            var mass = MassUnit.Kilo.Gram;
            var length = LengthUnit.Meter;
            var angle = AngleUnit.Radian;
            var time = TimeUnit.Second;

            // Act
            var result = CentrifugalForceUnit.CreateFrom(mass, length, angle, time);

            // Assert
            Assert.That(result.Abbreviation, Is.EqualTo("kg·m·rad·s⁻²"));
            Assert.That(result.Name, Is.EqualTo("kilogram meter radian per second squared"));
            Assert.That(result.FactorToBase, Is.EqualTo(mass.FactorToBase * length.FactorToBase * angle.FactorToBase / (time.FactorToBase * time.FactorToBase)));
        }

        [Test]
        public void CreateUnitFromBuilder_ReturnsCorrectCentrifugalForceUnit()
        {
            // Arrange
            var result = CentrifugalForceUnit.Kilo.Gram.Centi.Meter.Kilo.Radian.Per.Milli.Second.Squared;

            // Assert
            Assert.That(result.Abbreviation, Is.EqualTo("kg·cm·krad·ms⁻²"));
            Assert.That(result.Name, Is.EqualTo("kilogram centimeter kiloradian per millisecond squared"));
        }

        [Test]
        public void TryGetComponents_ForceAndAngleUnits_ReturnsTrueAndCorrectComponents()
        {
            // Arrange
            var unit = CentrifugalForceUnit.CreateFrom(ForceUnit.Newton, AngleUnit.Radian);

            // Act
            var result = unit.TryGetComponents(out ForceUnit force, out AngleUnit angle);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(force, Is.EqualTo(ForceUnit.Newton));
            Assert.That(angle, Is.EqualTo(AngleUnit.Radian));
        }

        [Test]
        public void TryGetComponents_MassLengthAngleAndTimeUnits_ReturnsTrueAndCorrectComponents()
        {
            // Arrange
            var unit = CentrifugalForceUnit.CreateFrom(MassUnit.Kilo.Gram, LengthUnit.Meter, AngleUnit.Radian, TimeUnit.Second);

            // Act
            var result = unit.TryGetComponents(out MassUnit mass, out LengthUnit length, out AngleUnit angle, out TimeUnit time);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(mass, Is.EqualTo(MassUnit.Kilo.Gram));
            Assert.That(length, Is.EqualTo(LengthUnit.Meter));
            Assert.That(angle, Is.EqualTo(AngleUnit.Radian));
            Assert.That(time, Is.EqualTo(TimeUnit.Second));
        }
    }
}
