using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Ohm's law V = I*R; resistivity rho = R*A/L has unit ohm*m (BIPM SI Brochure 9th ed., Table 4).
    public class ElectricalResistanceOperatorTests
    {
        [Test]
        public void Current_MultipliedByResistance_IsPotentialDifference()
        {
            var left = new ElectricCurrent(2, ElectricCurrentUnit.BaseUnit);
            var right = new ElectricalResistance(100, ElectricalResistanceUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 200, ElectricPotentialDifferenceUnit.BaseUnit.ToString());
        }

        [Test]
        public void PotentialDifference_DividedByResistance_IsCurrent()
        {
            var left = new ElectricPotentialDifference(230, ElectricPotentialDifferenceUnit.BaseUnit);
            var right = new ElectricalResistance(46, ElectricalResistanceUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 5, ElectricCurrentUnit.BaseUnit.ToString());
        }

        [Test]
        public void Resistance_MultipliedByLength_IsResistivity()
        {
            var left = new ElectricalResistance(3, ElectricalResistanceUnit.BaseUnit);
            var right = new Length(0.5, LengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 1.5, ElectricalResistivityUnit.BaseUnit.ToString());
        }

        [Test]
        public void Length_MultipliedByResistance_IsResistivity()
        {
            var left = new Length(0.5, LengthUnit.BaseUnit);
            var right = new ElectricalResistance(3, ElectricalResistanceUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 1.5, ElectricalResistivityUnit.BaseUnit.ToString());
        }
    }
}
