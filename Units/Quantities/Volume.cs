using System;
using System.Collections.Generic;
using System.Text;
using Apocalibs.Units.Quantities.FluidMechanics;

namespace Apocalibs.Units.Quantities
{
    public partial struct Volume<TFluid, TFluidConditions>
    {
        static Volume()
        {
            Fluid = new TFluid();
        }

        public static TFluid Fluid { get; }

        public static implicit operator Volume(Volume<TFluid, TFluidConditions> volume)
        {
            return new Volume(volume.Value, VolumeUnit.FromUnit(volume.Unit));
        }
    }

    public partial struct Volume
    {
        public Volume<TFluid, TFluidConditions> OfFluid<TFluid, TFluidConditions>() 
            where TFluid : IFluid, new()
            where TFluidConditions : FluidConditions, new()
        {
            return new Volume<TFluid, TFluidConditions>(Value,VolumeUnit<TFluid, TFluidConditions>.FromUnit(Unit));
        }
    }
}
