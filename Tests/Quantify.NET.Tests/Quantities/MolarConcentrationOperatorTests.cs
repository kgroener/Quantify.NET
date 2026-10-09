using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // n = c*V, r = dc/dt; IUPAC Green Book 3rd ed., section 2.10.
    public class MolarConcentrationOperatorTests
    {
        [Test]
        public void MolarConcentration_MultipliedByVolume_IsAmountOfSubstance()
        {
            var left = new MolarConcentration(1000, MolarConcentrationUnit.BaseUnit);
            var right = new Volume(0.002, VolumeUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 2, AmountOfSubstanceUnit.BaseUnit.ToString());
        }

        [Test]
        public void Volume_MultipliedByMolarConcentration_IsAmountOfSubstance()
        {
            var left = new Volume(0.002, VolumeUnit.BaseUnit);
            var right = new MolarConcentration(1000, MolarConcentrationUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 2, AmountOfSubstanceUnit.BaseUnit.ToString());
        }

        [Test]
        public void AmountOfSubstance_DividedByMolarConcentration_IsVolume()
        {
            var left = new AmountOfSubstance(2, AmountOfSubstanceUnit.BaseUnit);
            var right = new MolarConcentration(1000, MolarConcentrationUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 0.002, VolumeUnit.BaseUnit.ToString());
        }

        [Test]
        public void MolarConcentration_DividedByTime_IsReactionRate()
        {
            var left = new MolarConcentration(10, MolarConcentrationUnit.BaseUnit);
            var right = new Time(5, TimeUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 2, ReactionRateUnit.BaseUnit.ToString());
        }
    }
}
