using System;
using System.Collections.Generic;
using System.Text;

namespace Apocalibs.Units.Quantities.FluidMechanics
{
    internal class UnknownFluidConditions : FluidConditions
    {
        public override Temperature Temperature { get; }
        public override Pressure Pressure { get; }
    }
}
