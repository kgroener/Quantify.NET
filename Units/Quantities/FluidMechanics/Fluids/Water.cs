using System;
using System.Collections.Generic;
using System.Text;

namespace Apocalibs.Units.Quantities.FluidMechanics.Fluids
{
    public class Water : IFluid
    {
        public Fluid<TFluidConditions> AtConditions<TFluidConditions>() where TFluidConditions : FluidConditions, new()
        {
            return new Fluid<TFluidConditions>(this);
        }

        public string StructureFormula => "H2O";
        public string Name => "Water";
        public Density CalculateDensity(FluidConditions conditions)
        {
            throw new NotImplementedException();
        }
    }
}
