using Quantify.NET.Quantities.FluidMechanics;
using Quantify.NET.Quantities.Units;


namespace Quantify.NET.Quantities
{
    public partial struct MassFlow<TFluid>
    {
        static MassFlow()
        {
            Fluid = new TFluid();
        }

        public static TFluid Fluid { get; }

        public static implicit operator MassFlow(MassFlow<TFluid> massFlow)
        {
            return new MassFlow(massFlow.Value, (MassFlowUnit)massFlow.Unit.Abbreviation);
        }

        public VolumeFlow<TFluid, TFluidConditions> AsVolumeFlow<TFluidConditions>()
                    where TFluidConditions : FluidConditions, new()
        {
            return new VolumeFlow<TFluid, TFluidConditions>(AsSI() / Fluid.AtConditions<TFluidConditions>().Density.AsSI(), VolumeFlow<TFluid, TFluidConditions>.Metadata.SI);
        }
    }

    public partial struct MassFlow
    {
        public static VolumeFlow operator /(MassFlow v, Density d)
        {
            return new VolumeFlow(v.AsSI().Value / d.AsSI().Value, VolumeFlow.Metadata.SI);
        }
    }
}