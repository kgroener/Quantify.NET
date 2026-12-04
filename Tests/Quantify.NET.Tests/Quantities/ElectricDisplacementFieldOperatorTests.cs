using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Gauss's law Q = D*A (C/m^2 * m^2 = C); BIPM SI Brochure 9th ed., Table 4.
    public class ElectricDisplacementFieldOperatorTests
    {
        [Test]
        public void DisplacementField_MultipliedByArea_IsCharge()
        {
            var left = new ElectricDisplacementField(2, ElectricDisplacementFieldUnit.BaseUnit);
            var right = new Area(3, AreaUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 6, ElectricChargeUnit.BaseUnit.ToString());
        }

        [Test]
        public void Area_MultipliedByDisplacementField_IsCharge()
        {
            var left = new Area(3, AreaUnit.BaseUnit);
            var right = new ElectricDisplacementField(2, ElectricDisplacementFieldUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 6, ElectricChargeUnit.BaseUnit.ToString());
        }

        [Test]
        public void Charge_DividedByDisplacementField_IsArea()
        {
            var left = new ElectricCharge(6, ElectricChargeUnit.BaseUnit);
            var right = new ElectricDisplacementField(2, ElectricDisplacementFieldUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 3, AreaUnit.BaseUnit.ToString());
        }
    }
}
