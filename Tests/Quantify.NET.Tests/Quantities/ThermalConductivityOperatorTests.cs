using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Fourier law q = k*gradT; copper k ~ 401 W/(m*K) (CRC Handbook).
    public class ThermalConductivityOperatorTests
    {
        [Test]
        public void Conductivity_MultipliedByGradient_IsHeatFlux()
        {
            var left = new ThermalConductivity(401, ThermalConductivityUnit.BaseUnit);
            var right = new TemperatureGradient(10, TemperatureGradientUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 4010, HeatFluxUnit.BaseUnit.ToString());
        }

        [Test]
        public void Gradient_MultipliedByConductivity_IsHeatFlux()
        {
            var left = new TemperatureGradient(10, TemperatureGradientUnit.BaseUnit);
            var right = new ThermalConductivity(401, ThermalConductivityUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 4010, HeatFluxUnit.BaseUnit.ToString());
        }

        [Test]
        public void HeatFlux_DividedByGradient_IsConductivity()
        {
            var left = new HeatFlux(4010, HeatFluxUnit.BaseUnit);
            var right = new TemperatureGradient(10, TemperatureGradientUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 401, ThermalConductivityUnit.BaseUnit.ToString());
        }

        [Test]
        public void HeatFlux_DividedByConductivity_IsGradient()
        {
            var left = new HeatFlux(4010, HeatFluxUnit.BaseUnit);
            var right = new ThermalConductivity(401, ThermalConductivityUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 10, TemperatureGradientUnit.BaseUnit.ToString());
        }
    }
}
