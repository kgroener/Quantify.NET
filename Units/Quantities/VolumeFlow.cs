using System;
using System.Collections.Generic;
using System.Text;

namespace Apocalibs.Units.Quantities
{
    public partial struct VolumeFlow<TFluid, TFluidConditions>
    {
        static VolumeFlow()
        {
            Fluid = new TFluid();
            Conditions = Fluid.FluidConditions;
        }

        public static TFluidConditions Conditions { get; }

        public static TFluid Fluid { get; }

        public MassFlow<TFluid> AsMassFlow()
        {
            return new MassFlow<TFluid>(Fluid.Density.AsSI() * AsSI(), Metadata.SI);
        }

        public static implicit operator VolumeFlow(VolumeFlow<TFluid, TFluidConditions> volumeFlow)
        {
            return new VolumeFlow(volumeFlow.Value, volumeFlow.Unit);
        }
    }

    public partial struct VolumeFlow
    {
        public static MassFlow operator *(Density d, VolumeFlow v)
        {
            return new MassFlow(d.AsSI().Value * v.AsSI().Value, Metadata.SI);
        }

        public static MassFlow operator *(VolumeFlow v, Density d)
        {
            return new MassFlow(d.AsSI().Value * v.AsSI().Value, Metadata.SI);
        }
    }
}
