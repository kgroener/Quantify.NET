using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // p = q*d (C*m); IUPAC Green Book 3rd ed., section 2.3.
    public class ElectricDipoleMomentOperatorTests
    {
        [Test]
        public void DipoleMoment_DividedByLength_IsCharge()
        {
            var left = new ElectricDipoleMoment(1.602176634e-29, ElectricDipoleMomentUnit.BaseUnit);
            var right = new Length(1e-10, LengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 1.602176634e-19, ElectricChargeUnit.BaseUnit.ToString());
        }

        [Test]
        public void DipoleMoment_DividedByCharge_IsLength()
        {
            var left = new ElectricDipoleMoment(1.602176634e-29, ElectricDipoleMomentUnit.BaseUnit);
            var right = new ElectricCharge(1.602176634e-19, ElectricChargeUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 1e-10, LengthUnit.BaseUnit.ToString());
        }
    }
}
