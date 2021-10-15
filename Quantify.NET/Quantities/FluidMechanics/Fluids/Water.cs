using System;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.FluidMechanics.Fluids
{
    public sealed class Water : IFluid
    {
        public Fluid<TFluidConditions> AtConditions<TFluidConditions>() where TFluidConditions : FluidConditions, new()
        {
            return new Fluid<TFluidConditions>(this);
        }

        public string StructureFormula => "H2O";
        public string Name => "Water";

        //Approximation formula for density of water 
        public Density CalculateDensity(FluidConditions conditions)
        {
            const double A = 999.945530591353;
            const double B = 0.030656818611;
            const double C = -0.006169210121;
            const double D = 0.000017101472;

            var tempC = conditions.Temperature.AsUnit(TemperatureUnit.DegreeCelsius);
            var pressPa = conditions.Pressure.AsUnit(PressureUnit.Pascal);

            var rho = (A + (B * tempC) + (C * Math.Pow(tempC, 2.0)) + (D * Math.Pow(tempC, 3.0))) / (1 - ((pressPa - 1E05) / 2.15E09));
            return new Density(rho, DensityUnit.Kilo.Gram.Per.MeterCubed);
        }
    }
}
