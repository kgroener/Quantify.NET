using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // R = r*d (m*K/W * m = m^2*K/W); ISO 6946.
    public class ThermalResistivityOperatorTests
    {
        [Test]
        public void Resistivity_MultipliedByLength_IsInsulance()
        {
            var left = new ThermalResistivity(25, ThermalResistivityUnit.BaseUnit);
            var right = new Length(0.1, LengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 2.5, ThermalInsulanceUnit.BaseUnit.ToString());
        }

        [Test]
        public void Length_MultipliedByResistivity_IsInsulance()
        {
            var left = new Length(0.1, LengthUnit.BaseUnit);
            var right = new ThermalResistivity(25, ThermalResistivityUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 2.5, ThermalInsulanceUnit.BaseUnit.ToString());
        }

        [Test]
        public void Insulance_DividedByLength_IsResistivity()
        {
            var left = new ThermalInsulance(2.5, ThermalInsulanceUnit.BaseUnit);
            var right = new Length(0.1, LengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 25, ThermalResistivityUnit.BaseUnit.ToString());
        }
    }
}
