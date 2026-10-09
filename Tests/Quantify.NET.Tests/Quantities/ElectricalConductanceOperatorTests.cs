using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Ohm's law I = G*V; sigma = G/L (BIPM SI Brochure 9th ed., Table 4; NIST SP 811). 1 S = 1 A/V.
    public class ElectricalConductanceOperatorTests
    {
        [Test]
        public void ElectricPotentialDifference_MultipliedByConductance_IsCurrent()
        {
            var left = new ElectricPotentialDifference(12, ElectricPotentialDifferenceUnit.BaseUnit);
            var right = new ElectricalConductance(0.5, ElectricalConductanceUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 6, ElectricCurrentUnit.BaseUnit.ToString());
        }

        [Test]
        public void Current_DividedByConductance_IsPotentialDifference()
        {
            var left = new ElectricCurrent(2, ElectricCurrentUnit.BaseUnit);
            var right = new ElectricalConductance(0.25, ElectricalConductanceUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 8, ElectricPotentialDifferenceUnit.BaseUnit.ToString());
        }

        [Test]
        public void Conductance_DividedByLength_IsConductivity()
        {
            var left = new ElectricalConductance(10, ElectricalConductanceUnit.BaseUnit);
            var right = new Length(2, LengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 5, ElectricalConductivityUnit.BaseUnit.ToString());
        }
    }
}
