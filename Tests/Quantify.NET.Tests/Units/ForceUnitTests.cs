using System.Globalization;
using NUnit.Framework;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Units
{
    public class ForceUnitTests
    {
        [Test]
        public void GetBaseUnit_CorrectUnit()
        {
            var baseUnit = ForceUnit.SIBaseUnit;

            Assert.That(baseUnit.Abbreviation, Is.EqualTo("kg.m.s⁻²"));
            Assert.That(baseUnit.Name, Is.EqualTo("kilogram meter per second squared"));
        }

        [Test]
        public void CreateCompositeUnit_CorrectUnit()
        {
            var unit = ForceUnit.CreateFrom(MassUnit.Ton, LengthUnit.Yard, TimeUnit.Hour);

            Assert.That(unit.Abbreviation, Is.EqualTo("t.yd.h⁻²"));
            Assert.That(unit.Name, Is.EqualTo("ton yard per hour squared"));
        }

        [Test]
        public void CreatePrefixedUnit_CorrectUnit()
        {
            var unit = ForceUnit.Kilo.Gram.Milli.Meter.Per.Centi.Second.Squared;

            Assert.That(unit.Abbreviation, Is.EqualTo("kg.mm.cs⁻²"));
            Assert.That(unit.Name, Is.EqualTo("kilogram millimeter per centisecond squared"));
        }

        [Test]
        public void CreateNonePrefixedUnit_CorrectUnit()
        {
            var unit = ForceUnit.Gram.Meter.Per.Second.Squared;

            Assert.That(unit.Abbreviation, Is.EqualTo("g.m.s⁻²"));
            Assert.That(unit.Name, Is.EqualTo("gram meter per second squared"));
        }

        [Test]
        public void CreateNonCompositeUnit_CorrectUnit()
        {
            var unit1 = ForceUnit.GramForce;
            var unit2 = ForceUnit.Kilo.GramForce;

            Assert.That(unit1.Abbreviation, Is.EqualTo("gf"));
            Assert.That(unit1.Name, Is.EqualTo("gram-force"));

            Assert.That(unit2.Abbreviation, Is.EqualTo("kgf"));
            Assert.That(unit2.Name, Is.EqualTo("kilogram-force"));
        }

        [TestCase("N", "newton")]
        [TestCase("kgf", "kilogram-force")]
        [TestCase("lbf", "pound-force")]
        [TestCase("dyn", "dyne")]
        [TestCase("pdl", "poundal")]
        [TestCase("kp", "kilopond")]
        [TestCase("kip", "kip")]
        [TestCase("kg.mm.cs⁻²", "kilogram millimeter per centisecond squared")]
        public void ParseUnit_CorrectUnit(string str, string expectedName)
        {
            var unit = ForceUnit.Parse(str, CultureInfo.InvariantCulture);

            Assert.That(unit.Name, Is.EqualTo(expectedName));
        }
    }
}
