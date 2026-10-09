using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // W = V*Q and I = V/R (1 V = 1 J/C = 1 A*ohm); BIPM SI Brochure 9th ed., Table 4.
    public class ElectricPotentialOperatorTests
    {
        [Test]
        public void Potential_MultipliedByCharge_IsEnergy()
        {
            var left = new ElectricPotential(1, ElectricPotentialUnit.BaseUnit);
            var right = new ElectricCharge(1.602176634e-19, ElectricChargeUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 1.602176634e-19, EnergyUnit.BaseUnit.ToString());
        }

        [Test]
        public void Charge_MultipliedByPotential_IsEnergy()
        {
            var left = new ElectricCharge(5, ElectricChargeUnit.BaseUnit);
            var right = new ElectricPotential(12, ElectricPotentialUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 60, EnergyUnit.BaseUnit.ToString());
        }

        [Test]
        public void Potential_DividedByResistance_IsCurrent()
        {
            var left = new ElectricPotential(230, ElectricPotentialUnit.BaseUnit);
            var right = new ElectricalResistance(46, ElectricalResistanceUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 5, ElectricCurrentUnit.BaseUnit.ToString());
        }
    }
}
