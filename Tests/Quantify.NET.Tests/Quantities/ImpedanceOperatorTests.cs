using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Ohm law for AC magnitudes |V| = |Z|*|I| (IEC 60050-131; NIST SP 811).
    public class ImpedanceOperatorTests
    {
        [Test]
        public void Impedance_MultipliedByCurrent_IsPotentialDifference()
        {
            var left = new Impedance(50, ImpedanceUnit.BaseUnit);
            var right = new ElectricCurrent(0.2, ElectricCurrentUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 10, ElectricPotentialDifferenceUnit.BaseUnit.ToString());
        }

        [Test]
        public void Current_MultipliedByImpedance_IsPotentialDifference()
        {
            var left = new ElectricCurrent(0.2, ElectricCurrentUnit.BaseUnit);
            var right = new Impedance(50, ImpedanceUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 10, ElectricPotentialDifferenceUnit.BaseUnit.ToString());
        }
    }
}
