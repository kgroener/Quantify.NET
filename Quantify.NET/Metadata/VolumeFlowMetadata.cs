using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.FluidMechanics;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Quantify.NET.Metadata
{
    [UnitDefinitionFromComposition(typeof(Volume), 1, typeof(Time), -1)]
    internal sealed class VolumeFlowMetadata : QuantityMetadataBase<VolumeFlow, VolumeFlowUnit, VolumeFlowMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
                {
            (c) => c.Volume / c.Time
        };

        public override VolumeFlowUnit SI => VolumeFlowUnit.MeterCubedPerSecond;

        public override VolumeFlow CreateQuantity(double value, string unit)
        {
            return new VolumeFlow(value, (VolumeFlowUnit)unit);
        }
    }

    [UnitDefinition("ccm", "cubic centimeter per minute", Alias = "cc.m^-1", AllowPrefixes = false, Flags = UnitMetadataFlags.AmericanNotation)]
    [UnitDefinitionFromComposition(typeof(Volume<,>), 1, typeof(Time), -1)]
    internal sealed class VolumeFlowMetadata<TFluid, TFluidConditions> : QuantityMetadataBase<VolumeFlow<TFluid, TFluidConditions>, VolumeFlowUnit<TFluid, TFluidConditions>, VolumeFlowMetadata<TFluid, TFluidConditions>>
        where TFluid : IFluid, new()
        where TFluidConditions : FluidConditions, new()
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.VolumeOf<TFluid, TFluidConditions>() / c.Time
        };

        public override VolumeFlowUnit<TFluid, TFluidConditions> SI => VolumeFlowUnit<TFluid, TFluidConditions>.MeterCubedPerSecond;

        public override Quantities.VolumeFlow<TFluid, TFluidConditions> CreateQuantity(double value, string unit)
        {
            return new Quantities.VolumeFlow<TFluid, TFluidConditions>(value, (VolumeFlowUnit<TFluid, TFluidConditions>)unit);
        }
    }
}