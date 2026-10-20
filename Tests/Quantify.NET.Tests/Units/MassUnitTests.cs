using NUnit.Framework;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base;
using System.Linq;
using Quantify.NET.Numerics;

namespace Quantify.NET.Tests.Units
{
    public class MassUnitTests
    {
        public static (MassUnit Unit, string ExpectedString)[] MassUnit_FromBuilder_TestCases { get; } =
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
            var unit = MassUnit.Kilo.Gram;
            Assert.That(unit.Abbreviation, Is.EqualTo("kg"));
            Assert.That(unit.Name, Is.EqualTo("kilogram"));
            Assert.That(unit.FactorToBase, Is.EqualTo(Rational128.One));
            Assert.That(unit.IsMetricPrefixAllowed, Is.False);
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

        [Test]
        public void CreateCustomUnit_CreatesCustomUnit()
        {
            var customUnit = MassUnit.CreateCustomUnit("cu", "custom", 42);

            Assert.That(customUnit.Abbreviation, Is.EqualTo("cu"));
            Assert.That(customUnit.Name, Is.EqualTo("custom"));
            Assert.That(customUnit.FactorToBase, Is.EqualTo(new Rational128(42)));
            Assert.That(customUnit.IsMetricPrefixAllowed, Is.False);

            var value  = customUnit.Convert(1000, MassUnit.BaseUnit);
            Assert.That(value, Is.EqualTo(42000));
        }
    }
}
