using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Hydrostatic gradient rho*g ~ 9806.65 Pa/m for water at 1000 kg/m^3 (NIST SP 330).
    public class PressureGradientOperatorTests
    {
        [Test]
        public void PressureGradient_MultipliedByLength_IsPressure()
        {
            var left = new PressureGradient(9806.65, PressureGradientUnit.BaseUnit);
            var right = new Length(10, LengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 98066.5, PressureUnit.BaseUnit.ToString());
        }

        [Test]
        public void Length_MultipliedByPressureGradient_IsPressure()
        {
            var left = new Length(10, LengthUnit.BaseUnit);
            var right = new PressureGradient(9806.65, PressureGradientUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 98066.5, PressureUnit.BaseUnit.ToString());
        }

        [Test]
        public void Pressure_DividedByPressureGradient_IsLength()
        {
            var left = new Pressure(98066.5, PressureUnit.BaseUnit);
            var right = new PressureGradient(9806.65, PressureGradientUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 10, LengthUnit.BaseUnit.ToString());
        }
    }
}
