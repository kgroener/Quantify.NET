using System;
using Quantify.NET.Quantities.Units;
using NUnit.Framework;
using Quantify.NET.Numerics;

namespace Quantify.NET.Tests.Units
{
    public class EnergyUnitTests
    {
        [Test]
        public void CreateEnergyUnitFromMassLengthTime()
        {
            // Arrange
            var mass = MassUnit.Kilo.Gram;
            var length = LengthUnit.Meter;
            var time = TimeUnit.Second;

            // Act
            var energyUnit = EnergyUnit.CreateFrom(mass, length, time);

            // Assert
            Assert.That(energyUnit.Abbreviation, Is.EqualTo("kg·m²·s⁻²"));
            Assert.That(energyUnit.Name, Is.EqualTo("kilogram meter squared per second squared"));
            Assert.That(energyUnit.FactorToBase, Is.EqualTo(Rational128.One));
        }

        [Test]
        public void CreateEnergyUnitFromForceLength()
        {
            // Arrange
            var force = ForceUnit.Newton;
            var length = LengthUnit.Meter;

            // Act
            var energyUnit = EnergyUnit.CreateFrom(force, length);

            // Assert
            Assert.That(energyUnit.Abbreviation, Is.EqualTo("N·m"));
            Assert.That(energyUnit.Name, Is.EqualTo("newton meter"));
            Assert.That(energyUnit.FactorToBase, Is.EqualTo(Rational128.One));
        }
       
        [Test]
        public void SIBaseUnitProperties()
        {
            // Arrange & Act
            var siBaseUnit = EnergyUnit.SIBaseUnit;

            // Assert
            Assert.That(siBaseUnit.Abbreviation, Is.EqualTo("kg·m²·s⁻²"));
            Assert.That(siBaseUnit.Name, Is.EqualTo("kilogram meter squared per second squared"));
            Assert.That(siBaseUnit.FactorToBase, Is.EqualTo(Rational128.One));
        }

        [Test]
        public void CompositionBuilder_BuildBaseUnit_Correct()
        {
            // Arrange & Act
            var unit = EnergyUnit.Kilo.Joule;

            // Assert
            Assert.That(unit.Abbreviation, Is.EqualTo("kJ"));
            Assert.That(unit.Name, Is.EqualTo("kilojoule"));
            Assert.That(unit.FactorToBase, Is.EqualTo(new Rational128(1000)));
        }

        [Test]
        public void CompositionBuilder_BuildFromSIUnits_Correct()
        {
            // Arrange & Act
            var unit = EnergyUnit.Kilo.Gram.Milli.Meter.Squared.Per.Centi.Second.Squared;

            // Assert
            Assert.That(unit.Abbreviation, Is.EqualTo("kg·mm²·cs⁻²"));
            Assert.That(unit.Name, Is.EqualTo("kilogram millimeter squared per centisecond squared"));
        }

        [Test]
        public void CompositionBuilder_BuildFromPrefixedForceUnits_Correct()
        {
            // Arrange & Act
            var unit = EnergyUnit.Pico.Sthène.Meter;

            // Assert
            Assert.That(unit.Abbreviation, Is.EqualTo("psn·m"));
            Assert.That(unit.Name, Is.EqualTo("picosthène meter"));
        }

        [Test]
        public void CompositionBuilder_BuildFromForceUnits_Correct()
        {
            // Arrange & Act
            var unit = EnergyUnit.TonForce.AstronomicalUnit;

            // Assert
            Assert.That(unit.Abbreviation, Is.EqualTo("tf·AU"));
            Assert.That(unit.Name, Is.EqualTo("ton-force astronomical unit"));
        }
    }
}
