using System;
using System.Collections.Generic;
using System.Text;
using Apocalibs.Units.Quantities.FluidMechanics;

namespace Apocalibs.Units.Quantities
{
    public partial struct Volume<TFluidConditions>
    {
        static Volume()
        {
            Conditions = new TFluidConditions();
        }

        public static TFluidConditions Conditions { get; }

        public static implicit operator Volume(Volume<TFluidConditions> volume)
        {
            return new Volume(volume.Value, volume.Unit);
        }
    }

    public partial struct Volume
    {
        public Volume<TFluidConditions> AtConditions<TFluidConditions>() where TFluidConditions : FluidConditions, new()
        {
            return new Volume<TFluidConditions>(Value, Unit);
        }
    }
}
