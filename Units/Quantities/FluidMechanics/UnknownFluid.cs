using System;
using System.Collections.Generic;
using System.Text;
using Apocalibs.Units.Metadata.Models;

namespace Apocalibs.Units.Quantities.FluidMechanics
{
    internal class UnknownFluid : IFluid
    {

        public Fluid<TFluidConditions> AtConditions<TFluidConditions>() where TFluidConditions : FluidConditions, new()
        {
            return new Fluid<TFluidConditions>(this);
        }

        public string StructureFormula => string.Empty;
        public string Name => string.Empty;
        public Density CalculateDensity(FluidConditions conditions)
        {
            throw new NotSupportedException("Unknown fluid.");
        }
    }
}
