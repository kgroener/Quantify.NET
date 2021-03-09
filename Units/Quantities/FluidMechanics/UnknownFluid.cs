using System;
using System.Collections.Generic;
using System.Text;

namespace Apocalibs.Units.Quantities.FluidMechanics
{
    internal class UnknownFluid : Fluid<UnknownFluidConditions>
    {
        public UnknownFluid()
        {
            FluidConditions = new UnknownFluidConditions();
        }

        public override string StructureFormula => string.Empty;
        public override string Name => string.Empty;
        public override Density Density => throw new NotSupportedException("Unknown fluid.");
        public override UnknownFluidConditions FluidConditions { get; }

        public override string GetUnitExtension(string format)
        {
            return string.Empty;
        }
    }
}
