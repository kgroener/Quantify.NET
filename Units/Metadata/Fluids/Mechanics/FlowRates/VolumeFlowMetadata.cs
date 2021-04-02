using Apocalibs.Units.Contracts;
using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using Apocalibs.Units.Quantities.FluidMechanics;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Apocalibs.Units.Metadata.Fluids.Mechanics.FlowRates
{
    internal sealed class VolumeFlowMetadata : QuantityMetadataBase<VolumeFlow, VolumeFlowUnit, VolumeFlowMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Volume / c.Time
        };
        public VolumeFlowMetadata()
        {
            SI = $"{Volume.Metadata.SI}/s";
        }
        public override SIDimensions Dimensions => new SIDimensions() { Length = 3, Time = -1 };
        public override string SI { get; }

        public override VolumeFlow CreateQuantity(double value, string unit)
        {
            return new VolumeFlow(value, (VolumeFlowUnit)unit);
        }
    }

    internal sealed class VolumeFlowMetadata<TFluid, TFluidConditions> : QuantityMetadataBase<VolumeFlow<TFluid, TFluidConditions>, VolumeFlowUnit<TFluid, TFluidConditions>, VolumeFlowMetadata<TFluid, TFluidConditions>>
        where TFluid : IFluid, new()
        where TFluidConditions : FluidConditions, new()
    {
        public VolumeFlowMetadata()
        {
            SI = $"{Volume<TFluid, TFluidConditions>.Metadata.SI}/s";
        }

        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.VolumeOf<TFluid, TFluidConditions>() / c.Time
        };

        public override SIDimensions Dimensions => new SIDimensions() { Length = 3, Time = -1 };
        public override string SI { get; }

        public override VolumeFlow<TFluid, TFluidConditions> CreateQuantity(double value, string unit)
        {
            return new VolumeFlow<TFluid, TFluidConditions>(value, (VolumeFlowUnit<TFluid, TFluidConditions>)unit);
        }
    }
}