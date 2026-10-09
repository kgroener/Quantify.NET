using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // dT = R*P (K/W * W = K); ISO 80000-5.
    public class ThermalResistanceOperatorTests
    {
        [Test]
        public void Resistance_MultipliedByPower_IsTemperatureDifference()
        {
            var left = new ThermalResistance(0.5, ThermalResistanceUnit.BaseUnit);
            var right = new Power(40, PowerUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 20, TemperatureDifferenceUnit.BaseUnit.ToString());
        }

        [Test]
        public void Power_MultipliedByResistance_IsTemperatureDifference()
        {
            var left = new Power(40, PowerUnit.BaseUnit);
            var right = new ThermalResistance(0.5, ThermalResistanceUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 20, TemperatureDifferenceUnit.BaseUnit.ToString());
        }

        [Test]
        public void TemperatureDifference_DividedByResistance_IsPower()
        {
            var left = new TemperatureDifference(20, TemperatureDifferenceUnit.BaseUnit);
            var right = new ThermalResistance(0.5, ThermalResistanceUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 40, PowerUnit.BaseUnit.ToString());
        }

        [Test]
        public void TemperatureDifference_DividedByPower_IsResistance()
        {
            var left = new TemperatureDifference(20, TemperatureDifferenceUnit.BaseUnit);
            var right = new Power(40, PowerUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 0.5, ThermalResistanceUnit.BaseUnit.ToString());
        }
    }
}
