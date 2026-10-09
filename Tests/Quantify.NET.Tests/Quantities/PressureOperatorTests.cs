using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // W = p*V; standard atmosphere 101325 Pa (NIST SP 330); BIPM SI Brochure 9th ed., Table 4; NIST SP 811.
    public class PressureOperatorTests
    {
        [Test]
        public void Pressure_MultipliedByVolume_IsEnergy()
        {
            var left = new Pressure(101325, PressureUnit.BaseUnit);
            var right = new Volume(0.001, VolumeUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 101.325, EnergyUnit.BaseUnit.ToString());
        }

        [Test]
        public void Volume_MultipliedByPressure_IsEnergy()
        {
            var left = new Volume(0.001, VolumeUnit.BaseUnit);
            var right = new Pressure(101325, PressureUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 101.325, EnergyUnit.BaseUnit.ToString());
        }

        [Test]
        public void Pressure_DividedByLength_IsPressureGradient()
        {
            var left = new Pressure(9806.65, PressureUnit.BaseUnit);
            var right = new Length(1, LengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 9806.65, PressureGradientUnit.BaseUnit.ToString());
        }
    }
}
