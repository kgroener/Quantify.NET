using NUnit.Framework;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    public class AmountOfSubstanceTests
    {
        [Test]
        public void AmountOfSubstance_IsSI()
        {
            Assert.That(AmountOfSubstanceUnit.Dimensions.IsSI(), Is.True);
        }

        // c = n / V, unit mol/m³ (BIPM SI Brochure 9th ed., Table 5).
        [TestCase(2, "mol", 1, "l", 2, "mol.l⁻¹")]
        [TestCase(5, "mol", 2, "m^3", 2.5, "mol.m³⁻¹")]
        public void AmountOfSubstance_DividedByVolume_IsMolarConcentration(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new AmountOfSubstance(a, (AmountOfSubstanceUnit)unitA) / new Volume(b, (VolumeUnit)unitB);
            OperatorAssert.IsExpected(result, expected, expectedUnit);
        }

        [TestCase(2, "mol", 0.5, "mol", "l", 4, "l")]
        [TestCase(1, "kmol", 2, "mol", "l", 500, "l")]
        public void AmountOfSubstance_DividedByMolarConcentration_IsVolume(double a, string unitA, double b, string amountUnitB, string volumeUnitB, double expected, string expectedUnit)
        {
            var concentrationUnit = MolarConcentrationUnit.CreateFrom((AmountOfSubstanceUnit)amountUnitB, (VolumeUnit)volumeUnitB);
            var result = new AmountOfSubstance(a, (AmountOfSubstanceUnit)unitA) / new MolarConcentration(b, concentrationUnit);
            OperatorAssert.IsExpected(result, expected, expectedUnit);
        }

        // E = n·Eₘ, unit J/mol (BIPM SI Brochure 9th ed., Table 5).
        [TestCase(2, "mol", 10, "kJ/mol", 20, "kJ")]
        [TestCase(500, "mmol", 4, "J/mol", 2, "J")]
        public void AmountOfSubstance_MultipliedByMolarEnergy_IsEnergy(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var amount = new AmountOfSubstance(a, (AmountOfSubstanceUnit)unitA);
            var molarEnergy = new MolarEnergy(b, (MolarEnergyUnit)unitB);

            OperatorAssert.IsExpected(amount * molarEnergy, expected, expectedUnit);
            OperatorAssert.IsExpected(molarEnergy * amount, expected, expectedUnit);
        }

        [TestCase(1, "mol", 1, "mol")]
        [TestCase(1, "mmol", 0.001, "mol")]
        [TestCase(1, "lb-mol", 453.59237, "mol")]
        public void AmountOfSubstance_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new AmountOfSubstance(valueFrom, (AmountOfSubstanceUnit)unitFrom);
            var convertedTo = from.ConvertTo((AmountOfSubstanceUnit)unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);
            Assert.That(from == convertedTo, Is.True);
            Assert.That(convertedTo == from, Is.True);

            var convertedBack = convertedTo.ConvertTo((AmountOfSubstanceUnit)unitFrom);

            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);

            var to = new AmountOfSubstance(expectedValue, (AmountOfSubstanceUnit)unitTo);
            var convertedFrom = to.ConvertTo((AmountOfSubstanceUnit)unitFrom);

            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(3).Ulps);
        }
    }
}