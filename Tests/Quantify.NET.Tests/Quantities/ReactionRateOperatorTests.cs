using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // dc = r*dt (mol/(m^3*s) * s = mol/m^3); IUPAC Green Book 3rd ed., section 2.12.
    public class ReactionRateOperatorTests
    {
        [Test]
        public void ReactionRate_MultipliedByTime_IsMolarConcentration()
        {
            var left = new ReactionRate(2, ReactionRateUnit.BaseUnit);
            var right = new Time(5, TimeUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 10, MolarConcentrationUnit.BaseUnit.ToString());
        }

        [Test]
        public void Time_MultipliedByReactionRate_IsMolarConcentration()
        {
            var left = new Time(5, TimeUnit.BaseUnit);
            var right = new ReactionRate(2, ReactionRateUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 10, MolarConcentrationUnit.BaseUnit.ToString());
        }
    }
}
