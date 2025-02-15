using NUnit.Framework;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base;
using System.Linq;

namespace Quantify.NET.Tests.Units
{
    public class MassUnitTests
    {
        public static (MassUnit Unit, string ExpectedString)[] MassUnit_FromBuilder_TestCases =>
           [
                (MassUnit.BaseUnit, "kg"),
                (MassUnit.Gram, "g"),
                (MassUnit.Kilo.Gram, "kg"),
                (MassUnit.Yotta.Gram, "Yg"),
                (MassUnit.Ton, "t"),
                (MassUnit.Ounce, "oz"),
            ];

        [TestCaseSource(nameof(MassUnit_FromBuilder_TestCases))]
        public void MassUnit_FromBuilder_CorrectResult((MassUnit, string) testCase)
        {
            var (unit, expectedString) = testCase;
            Assert.That(unit.ToString(), Is.EqualTo(expectedString));
        }

        [Test]
        public void MassUnit_kg_IsSI()
        {
            Assert.That(MassUnit.BaseUnit, Is.EqualTo(MassUnit.Kilo.Gram));
            Assert.That(MassUnit.Kilo.Gram.IsBaseUnit(), Is.True);
            Assert.That(MassUnit.Kilo.Gram.IsSIUnit(), Is.True);

            foreach (var unit in MassUnit.Units.Where(u => u != MassUnit.Kilo.Gram))
            {
                Assert.That(unit.IsBaseUnit(), Is.False);
                Assert.That(unit.IsSIUnit(), Is.False);
            }
        }

        [Test]
        public void MassUnit_Constructor_CreatesInstance()
        {
            var unit = new MassUnit("kg", "kilogram", 1.0, true);
            Assert.That(unit.Abbreviation, Is.EqualTo("kg"));
            Assert.That(unit.Name, Is.EqualTo("kilogram"));
            Assert.That(unit.FactorToBase, Is.EqualTo(1.0));
            Assert.That(unit.IsPrefixAllowed, Is.True);
        }

        [Test]
        public void MassUnit_StaticProperties_ReturnCorrectUnits()
        {
            Assert.That(MassUnit.Gram.Abbreviation, Is.EqualTo("g"));
            Assert.That(MassUnit.Ton.Abbreviation, Is.EqualTo("t"));
            Assert.That(MassUnit.Pound.Abbreviation, Is.EqualTo("lb"));
            Assert.That(MassUnit.Ounce.Abbreviation, Is.EqualTo("oz"));
            Assert.That(MassUnit.BaseUnit.Abbreviation, Is.EqualTo("kg"));
        }

        [Test]
        public void MassUnit_Units_ContainsAllUnits()
        {
            var units = MassUnit.Units;
            Assert.That(units, Is.EquivalentTo([
            MassUnit.Ounce,
            MassUnit.Pound,
            MassUnit.Gram,
            MassUnit.Yotta.Gram,
            MassUnit.Zetta.Gram,
            MassUnit.Exa.Gram,
            MassUnit.Peta.Gram,
            MassUnit.Tera.Gram,
            MassUnit.Giga.Gram,
            MassUnit.Mega.Gram,
            MassUnit.Kilo.Gram,
            MassUnit.Hecto.Gram,
            MassUnit.Deca.Gram,
            MassUnit.Deci.Gram,
            MassUnit.Centi.Gram,
            MassUnit.Milli.Gram,
            MassUnit.Micro.Gram,
            MassUnit.Nano.Gram,
            MassUnit.Pico.Gram,
            MassUnit.Femto.Gram,
            MassUnit.Atto.Gram,
            MassUnit.Zepto.Gram,
            MassUnit.Yocto.Gram,
            MassUnit.Ton,
            MassUnit.Yotta.Ton,
            MassUnit.Zetta.Ton,
            MassUnit.Exa.Ton,
            MassUnit.Peta.Ton,
            MassUnit.Tera.Ton,
            MassUnit.Giga.Ton,
            MassUnit.Mega.Ton,
            MassUnit.Kilo.Ton,
            MassUnit.Hecto.Ton,
            MassUnit.Deca.Ton,
            MassUnit.Deci.Ton,
            MassUnit.Centi.Ton,
            MassUnit.Milli.Ton,
            MassUnit.Micro.Ton,
            MassUnit.Nano.Ton,
            MassUnit.Pico.Ton,
            MassUnit.Femto.Ton,
            MassUnit.Atto.Ton,
            MassUnit.Zepto.Ton,
            MassUnit.Yocto.Ton,
            ]));
        }

        [Test]
        public void CompositeUnitBuilder_CreatesCompositeUnits()
        {
            var builder = MassUnit.CompositeUnitBuilder<None, MassUnit>.Create(None.BaseUnit);
            var gramUnit = builder.Gram;
            var tonUnit = builder.Ton;

            Assert.That(gramUnit.Abbreviation, Is.EqualTo("g"));
            Assert.That(tonUnit.Abbreviation, Is.EqualTo("t"));
        }
    }
}
