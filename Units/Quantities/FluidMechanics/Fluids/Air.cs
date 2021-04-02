using System;
using System.Collections.Generic;
using System.Text;
using Apocalibs.Units.Metadata.Models;

namespace Apocalibs.Units.Quantities.FluidMechanics.Fluids
{
    public class Air : IFluid
    {
        private const double SPECIFIC_GAS_CONSTANT = 287.05;

        public Fluid<TFluidConditions> AtConditions<TFluidConditions>() where TFluidConditions : FluidConditions, new()
        {
            return new Fluid<TFluidConditions>(this);
        }

        public string StructureFormula => "Air";
        public string Name => "Air";
        public Density CalculateDensity(FluidConditions conditions)
        {
            var dens = conditions.Pressure.AsSI() / (SPECIFIC_GAS_CONSTANT * conditions.Temperature.AsSI());

            return new Density(dens, DensityUnit.KilogramPerMeterCubed);
        }
    }
}
