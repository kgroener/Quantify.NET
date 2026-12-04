using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // G = sigma*L; copper sigma ~ 5.96e7 S/m (CRC Handbook; NIST SP 811).
    public class ElectricalConductivityOperatorTests
    {
        [Test]
        public void Length_MultipliedByConductivity_IsConductance()
        {
            var left = new Length(2, LengthUnit.BaseUnit);
            var right = new ElectricalConductivity(5.96e7, ElectricalConductivityUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 1.192e8, ElectricalConductanceUnit.BaseUnit.ToString());
        }

        [Test]
        public void Conductance_DividedByConductivity_IsLength()
        {
            var left = new ElectricalConductance(1.192e8, ElectricalConductanceUnit.BaseUnit);
            var right = new ElectricalConductivity(5.96e7, ElectricalConductivityUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 2, LengthUnit.BaseUnit.ToString());
        }
    }
}
