using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities.FluidMechanics;
using Quantify.NET.Quantities;

namespace Quantify.NET.Metadata
{
    internal sealed class VolumeFlowMetadata : QuantityMetadataBase<VolumeFlow, VolumeFlowUnit, VolumeFlowMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Volume / c.Time
        };
        public VolumeFlowMetadata()
        {
            SI = $"{Quantify.NET.Quantities.Volume.Metadata.SI}/s";
        }
        public override SIDimensions Dimensions => new SIDimensions() { Length = 3, Time = -1 };
        public override string SI { get; }

        public override VolumeFlow CreateQuantity(double value, string unit)
        {
            return new VolumeFlow(value, (VolumeFlowUnit)unit);
        }
    }

    internal sealed class VolumeFlowMetadata<TFluid, TFluidConditions> : QuantityMetadataBase<Quantities.VolumeFlow<TFluid, TFluidConditions>, VolumeFlowUnit<TFluid, TFluidConditions>, VolumeFlowMetadata<TFluid, TFluidConditions>>
        where TFluid : IFluid, new()
        where TFluidConditions : FluidConditions, new()
    {
        public VolumeFlowMetadata()
        {
            SI = $"{Quantities.Volume<TFluid, TFluidConditions>.Metadata.SI}/s";
        }

        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.VolumeOf<TFluid, TFluidConditions>() / c.Time
        };

        public override SIDimensions Dimensions => new SIDimensions() { Length = 3, Time = -1 };
        public override string SI { get; }

        public override Quantities.VolumeFlow<TFluid, TFluidConditions> CreateQuantity(double value, string unit)
        {
            return new Quantities.VolumeFlow<TFluid, TFluidConditions>(value, (VolumeFlowUnit<TFluid, TFluidConditions>)unit);
        }
    }
}