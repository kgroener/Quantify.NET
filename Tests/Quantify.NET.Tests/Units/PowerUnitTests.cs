using NUnit.Framework;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Tests.Units;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Quantify.NET.Tests.Quantities.Units
{
    public class PowerUnitTests : UnitTestsBase
    {

        [Test]
        public void TestStaticProperties()
        {
            Assert.That(PowerUnit.Watt.Abbreviation, Is.EqualTo("W"));
            Assert.That(PowerUnit.Horsepower.Abbreviation, Is.EqualTo("hp"));
            Assert.That(PowerUnit.MechanicHorsepower.Abbreviation, Is.EqualTo("hpᵢ"));
            Assert.That(PowerUnit.MetricHorsepower.Abbreviation, Is.EqualTo("hpₘ"));
            Assert.That(PowerUnit.ElectricHorsepower.Abbreviation, Is.EqualTo("hpₑ"));
            Assert.That(PowerUnit.DecibelMilliwatt.Abbreviation, Is.EqualTo("dBm"));
        }

        [Test]
        public void TestCreateFromMassLengthTime()
        {
            var unit = PowerUnit.CreateFrom(MassUnit.Gram, LengthUnit.Meter, TimeUnit.Second);
            Assert.That(unit.Abbreviation, Is.EqualTo("g.m².s⁻³"));
            Assert.That(unit.Name, Is.EqualTo("gram meter squared per second cubed"));
        }

        [Test]
        public void TestCreateFromEnergyTime()
        {
            var unit = PowerUnit.CreateFrom(EnergyUnit.Joule, TimeUnit.Second);
            Assert.That(unit.Abbreviation, Is.EqualTo("J.s⁻¹"));
            Assert.That(unit.Name, Is.EqualTo("joule per second"));
        }

        [Test]
        public void TestCreateFromForceVelocity()
        {
            var unit = PowerUnit.CreateFrom(ForceUnit.Newton, VelocityUnit.Meter.Per.Second);
            Assert.That(unit.Abbreviation, Is.EqualTo("N.m.s⁻¹"));
            Assert.That(unit.Name, Is.EqualTo("newton meter per second"));
        }

        [Test]
        public void TestSIBaseUnit()
        {
            var unit = PowerUnit.SIBaseUnit;
            Assert.That(unit.Abbreviation, Is.EqualTo("kg.m².s⁻³"));
            Assert.That(unit.Name, Is.EqualTo("kilogram meter squared per second cubed"));
        }

        [Test]
        public void TestCompositeUnitBuilder()
        {
            var unit = PowerUnit.Gram.Meter.Squared.Per.Second.Cubed;
            Assert.That(unit.Abbreviation, Is.EqualTo("g.m².s⁻³"));
        }

        [Test]
        public void TestCompositeUnitBuilder2()
        {
            var unit = PowerUnit.FootPound.Per.Second;
            Assert.That(unit.Abbreviation, Is.EqualTo("ft.lbf.s⁻¹"));
            Assert.That(PowerUnit.Parse(unit.Abbreviation), Is.EqualTo(unit));
        }

        [Test]
        public void TestPrefixedPowerUnitBuilder()
        {
            var unit = PowerUnit.Kilo.Watt;
            Assert.That(unit.Abbreviation, Is.EqualTo("kW"));
        }
    }
}
