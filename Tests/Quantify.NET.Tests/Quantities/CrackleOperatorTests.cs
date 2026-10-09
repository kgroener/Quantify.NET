using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Crackle is the 5th time derivative of position (m/s^5); snap = crackle * t, pop = crackle / t (NIST SP 811; BIPM SI Brochure 9th ed.).
    public class CrackleOperatorTests
    {
        [Test]
        public void Crackle_MultipliedByTime_IsSnap()
        {
            var crackle = new Crackle(6, CrackleUnit.SIBaseUnit);
            var time = new Time(2, (TimeUnit)"s");
            var expectedUnit = SnapUnit.SIBaseUnit.ToString();

            OperatorAssert.IsExpected(crackle * time, 12, expectedUnit);
            OperatorAssert.IsExpected(time * crackle, 12, expectedUnit);
        }

        [Test]
        public void Crackle_DividedByTime_IsPop()
        {
            var crackle = new Crackle(6, CrackleUnit.SIBaseUnit);
            var time = new Time(2000, (TimeUnit)"ms");

            OperatorAssert.IsExpected(crackle / time, 3, PopUnit.SIBaseUnit.ToString());
        }

        [Test]
        public void Crackle_InComposedUnit_MultipliedByTime_KeepsUnits()
        {
            var crackle = new Crackle(10, CrackleUnit.CreateFrom((LengthUnit)"km", (TimeUnit)"min"));
            var time = new Time(30, (TimeUnit)"s");

            OperatorAssert.IsExpected(crackle * time, 5, SnapUnit.CreateFrom((LengthUnit)"km", (TimeUnit)"min").ToString());
            OperatorAssert.IsExpected(crackle / time, 20, PopUnit.CreateFrom((LengthUnit)"km", (TimeUnit)"min").ToString());
        }
    }
}
