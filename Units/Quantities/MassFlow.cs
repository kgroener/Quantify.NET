using System;
using System.Collections.Generic;
using System.Text;
using Apocalibs.Units.Quantities.FluidMechanics;

namespace Apocalibs.Units.Quantities
{
    public partial struct MassFlow<TFluid>
    {
        static MassFlow()
        {
            Fluid = new TFluid();
        }

        public static TFluid Fluid { get; }

        public VolumeFlow<TFluid, TFluidConditions> AsVolumeFlow<TFluidConditions>() 
            where TFluidConditions : FluidConditions, new()
        {
            return new VolumeFlow<TFluid, TFluidConditions>(AsSI() / Fluid.AtConditions<TFluidConditions>().Density.AsSI(), (VolumeFlowUnit<TFluid, TFluidConditions>) Metadata.SI);
        }

        public static implicit operator MassFlow(MassFlow<TFluid> massFlow)
        {
            return new MassFlow(massFlow.Value, MassFlowUnit.FromUnit(massFlow.Unit));
        }
    }

    public partial struct MassFlow
    {
        public static VolumeFlow operator /(MassFlow v, Density d)
        {
            return new VolumeFlow(v.AsSI().Value / d.AsSI().Value, (VolumeFlowUnit) Metadata.SI);
        }
    }
}
