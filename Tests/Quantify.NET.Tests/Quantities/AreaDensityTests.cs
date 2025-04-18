using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using System;

namespace Quantify.NET.Tests.Quantities
{
    [TestFixture]
    public class AreaDensityTests
    {
        [Test]
        public void Multiply_AreaDensityAndArea_ReturnsCorrectMass()
        {
            // Arrange
            var areaDensity = new AreaDensity(10, AreaDensityUnit.Kilo.Gram.Per.Meter.Squared);
            var area = new Area(5, AreaUnit.Meter.Squared);

            // Act
            var result = areaDensity * area;

            // Assert
            Assert.That(result.Value, Is.EqualTo(50));
            Assert.That(result.Unit, Is.EqualTo(MassUnit.Kilo.Gram));
        }

        [Test]
        public void Multiply_AreaDensityAndArea_WithDifferentUnits_ReturnsCorrectMass()
        {
            // Arrange
            var areaDensity = new AreaDensity(10, AreaDensityUnit.Kilo.Gram.Per.Meter.Squared);
            var area = new Area(5000, AreaUnit.Centi.Meter.Squared); // 5000 cm^2 = 0.5 m^2

            // Act
            var result = areaDensity * area;

            // Assert
            Assert.That(result.Value, Is.EqualTo(5));
            Assert.That(result.Unit, Is.EqualTo(MassUnit.Kilo.Gram));
        }

        [Test]
        public void Multiply_AreaDensityAndArea_WithBaseUnits_ReturnsCorrectMass()
        {
            // Arrange
            var areaDensity = new AreaDensity(10, AreaDensityUnit.SIBaseUnit);
            var area = new Area(5, AreaUnit.SIBaseUnit);

            // Act
            var result = areaDensity * area;

            // Assert
            Assert.That(result.Value, Is.EqualTo(50));
            Assert.That(result.Unit, Is.EqualTo(MassUnit.SIBaseUnit));
        }

        [Test]
        public void Multiply_AreaDensityAndArea_WithNonComposedUnit_ReturnsResultInSIUnit()
        {
            // Arrange
            var areaDensity = new AreaDensity(10, AreaDensityUnit.Gram.Per.Meter.Squared);
            var area = new Area(5, AreaUnit.Acre);

            // Act & Assert
            var mass = areaDensity * area;

            Assert.That(mass.Unit, Is.EqualTo(MassUnit.SIBaseUnit));
            Assert.That(mass.Value, Is.EqualTo(202.34282112).Within(5).Ulps);
        }
    }
}
