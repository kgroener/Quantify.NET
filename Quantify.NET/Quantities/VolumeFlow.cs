using Quantify.NET.Quantities.FluidMechanics;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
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

        public static implicit operator VolumeFlow(VolumeFlow<TFluid, TFluidConditions> volumeFlow)
        {
            return new VolumeFlow(volumeFlow.AsSI().Value, VolumeFlow.Metadata.SI);
        }

        public MassFlow<TFluid> AsMassFlow()
        {
            return new MassFlow<TFluid>(FluidAtConditions.Density.AsSI() * AsSI(), MassFlow<TFluid>.Metadata.SI);
        }
    }

    public partial struct VolumeFlow
    {
        public static MassFlow operator *(Density d, VolumeFlow v)
        {
            return new MassFlow(d.AsSI().Value * v.AsSI().Value, MassFlow.Metadata.SI);
        }

        public static MassFlow operator *(VolumeFlow v, Density d)
        {
            return new MassFlow(d.AsSI().Value * v.AsSI().Value, MassFlow.Metadata.SI);
        }
    }
}