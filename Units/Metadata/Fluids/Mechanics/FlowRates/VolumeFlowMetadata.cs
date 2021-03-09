using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using Apocalibs.Units.Quantities.FluidMechanics;

namespace Apocalibs.Units.Metadata.Fluids.Mechanics.FlowRates
{
    internal class VolumeFlowMetadata : VolumeFlowMetadata<UnknownFluid, UnknownFluidConditions>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Volume / c.Time
        };
    }

    internal class VolumeFlowMetadata<TFluid, TFluidConditions> : QuantityMetadataBase<VolumeFlow<TFluid, TFluidConditions>, VolumeFlowMetadata<TFluid, TFluidConditions>> 
        where TFluid : Fluid<TFluidConditions>, new()
        where TFluidConditions : FluidConditions, new()
    {
        public VolumeFlowMetadata()
        {
            IUnitFormatExtension unitFormatter = new TFluidConditions();
            SI = $"{unitFormatter.FormatUnit("m^3", UnitMetadataFlags.SI)}/s";
        }

        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.VolumeOf<TFluidConditions>() / c.Time
        };

        public override SIDimensions Dimensions => new SIDimensions() {Length = 3, Time = -1};
        public override string SI { get; }
    }
}
