using System;
using System.Collections.Generic;
using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using Apocalibs.Units.Quantities.FluidMechanics;

namespace Apocalibs.Units.Metadata.Fluids.Mechanics.FlowRates
{
    internal class VolumeFlowMetadata : VolumeFlowMetadata<UnknownFluid, UnknownFluidConditions>
    {

    }

    internal class VolumeFlowMetadata<TFluid, TFluidConditions> : QuantityMetadataBase<VolumeFlow<TFluid, TFluidConditions>, VolumeFlowMetadata<TFluid, TFluidConditions>> 
        where TFluid : Fluid<TFluidConditions>, new()
        where TFluidConditions : FluidConditions
    {
        public override SIDimensions Dimensions => new SIDimensions() {Length = 3, Time = -1};
        public override string SI => "m^3/s";
        protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            throw new NotImplementedException();
        }
    }
}
