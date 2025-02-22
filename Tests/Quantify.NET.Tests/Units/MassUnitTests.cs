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
                (MassUnit.SIBaseUnit, "kg"),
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
            Assert.That(MassUnit.SIBaseUnit, Is.EqualTo(MassUnit.Kilo.Gram));
            Assert.That(MassUnit.Kilo.Gram.IsBaseUnit(), Is.True);
            Assert.That(MassUnit.Kilo.Gram.IsSIUnit(), Is.True);
        }

        [Test]
        public void MassUnit_Constructor_CreatesInstance()
        {
            var unit = new MassUnit("kg", "kilogram", 1.0, true);
            Assert.That(unit.Abbreviation, Is.EqualTo("kg"));
            Assert.That(unit.Name, Is.EqualTo("kilogram"));
            Assert.That(unit.FactorToBase, Is.EqualTo(1.0));
            Assert.That(unit.IsMetricPrefixAllowed, Is.True);
        }

        [Test]
        public void MassUnit_StaticProperties_ReturnCorrectUnits()
        {
            Assert.That(MassUnit.Gram.Abbreviation, Is.EqualTo("g"));
            Assert.That(MassUnit.Ton.Abbreviation, Is.EqualTo("t"));
            Assert.That(MassUnit.Pound.Abbreviation, Is.EqualTo("lb"));
            Assert.That(MassUnit.Ounce.Abbreviation, Is.EqualTo("oz"));
            Assert.That(MassUnit.SIBaseUnit.Abbreviation, Is.EqualTo("kg"));
        }

        [Test]
        public void CompositeUnitBuilder_CreatesCompositeUnits()
        {
            var builder = MassUnit.CompositeUnitBuilder<None, MassUnit>.Create(None.SIBaseUnit);
            var gramUnit = builder.Gram;
            var tonUnit = builder.Ton;

            Assert.That(gramUnit.Abbreviation, Is.EqualTo("g"));
            Assert.That(tonUnit.Abbreviation, Is.EqualTo("t"));
        }
    }
}
