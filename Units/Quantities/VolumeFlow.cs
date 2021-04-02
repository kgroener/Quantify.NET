using System;
using System.Collections.Generic;
using System.Text;
using Apocalibs.Units.Quantities.FluidMechanics;

namespace Apocalibs.Units.Quantities
{
    public partial struct VolumeFlow<TFluid, TFluidConditions>
    {
        private static readonly Fluid<TFluidConditions> FluidAtConditions;

        static VolumeFlow()
        {
            Fluid = new TFluid();
            FluidAtConditions = Fluid.AtConditions<TFluidConditions>();
        }

        public static TFluid Fluid { get; }

        public MassFlow<TFluid> AsMassFlow()
        {
            return new MassFlow<TFluid>(FluidAtConditions.Density.AsSI() * AsSI(), (MassFlowUnit<TFluid>) Metadata.SI);
        }

        public static implicit operator VolumeFlow(VolumeFlow<TFluid, TFluidConditions> volumeFlow)
        {
            return new VolumeFlow(volumeFlow.Value, VolumeFlowUnit.FromUnit(volumeFlow.Unit));
        }
    }

    public partial struct VolumeFlow
    {
        public static MassFlow operator *(Density d, VolumeFlow v)
        {
            return new MassFlow(d.AsSI().Value * v.AsSI().Value, (MassFlowUnit)Metadata.SI);
        }

        public static MassFlow operator *(VolumeFlow v, Density d)
        {
            return new MassFlow(d.AsSI().Value * v.AsSI().Value, (MassFlowUnit)Metadata.SI);
        }
    }
}
