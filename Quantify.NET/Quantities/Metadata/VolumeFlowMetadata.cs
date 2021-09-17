using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities.FluidMechanics;
using Quantify.NET.Quantities.FluidMechanics.Conditions;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities.Metadata.Models;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinitionFromComposition(typeof(Volume), 1, typeof(Time), -1)]
    internal sealed class VolumeFlowMetadata : QuantityMetadataBase<VolumeFlow, VolumeFlowUnit, VolumeFlowMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
                {
            (c) => c.Volume() / c.Time()
        };

        public override VolumeFlowUnit SI => VolumeFlowUnit.MeterCubed.Per.Second;

        public override VolumeFlow CreateQuantity(double value, string unit)
        {
            return new VolumeFlow(value, (VolumeFlowUnit)unit);
        }
    }

    [UnitDefinitionFromComposition(typeof(Volume<,>), 1, typeof(Time), -1)]
    internal sealed class VolumeFlowMetadata<TFluid, TFluidConditions> : QuantityMetadataBase<VolumeFlow<TFluid, TFluidConditions>, VolumeFlowUnit<TFluid, TFluidConditions>, VolumeFlowMetadata<TFluid, TFluidConditions>>
        where TFluid : IFluid, new()
        where TFluidConditions : FluidConditions, new()
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Volume<TFluid, TFluidConditions>() / c.Time()
        };

        public override VolumeFlowUnit<TFluid, TFluidConditions> SI => VolumeFlowUnit<TFluid, TFluidConditions>.MeterCubed.Per.Second;

        public override Quantities.VolumeFlow<TFluid, TFluidConditions> CreateQuantity(double value, string unit)
        {
            return new Quantities.VolumeFlow<TFluid, TFluidConditions>(value, (VolumeFlowUnit<TFluid, TFluidConditions>)unit);
        }
    }

    [UnitDefinition("sccm", "standard cubic centimeter per minute", Alias = "cc.m^-1", AllowPrefixes = false, Flags = UnitMetadataFlags.AmericanNotation)]
    [UnitDefinition("slm", "standard liter per minute", Alias = "l.m^-1", AllowPrefixes = false, Flags = UnitMetadataFlags.AmericanNotation)]
    [UnitDefinitionFromComposition(typeof(Volume<,>), 1, typeof(Time), -1,
        ExplicitGenericTypes = new []{ "TFluidConditions:Quantify.NET.Quantities.FluidMechanics.Conditions.NormalConditions"})]
    internal sealed class NormalVolumeFlowMetadata<TFluid> : QuantityMetadataBase<NormalVolumeFlow<TFluid>, NormalVolumeFlowUnit<TFluid>, NormalVolumeFlowMetadata<TFluid>>
        where TFluid : IFluid, new()
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Volume<TFluid, NormalConditions>() / c.Time()
        };

        public override NormalVolumeFlowUnit<TFluid> SI => NormalVolumeFlowUnit<TFluid>.MeterCubed.Per.Second;

        public override NormalVolumeFlow<TFluid> CreateQuantity(double value, string unit)
        {
            return new NormalVolumeFlow<TFluid>(value, (NormalVolumeFlowUnit<TFluid>)unit);
        }
    }

    [UnitDefinitionFromComposition(typeof(Volume<,>), 1, typeof(Time), -1,
        ExplicitGenericTypes = new []{ "TFluidConditions:Quantify.NET.Quantities.FluidMechanics.Conditions.StandardConditions"})]
    internal sealed class StandardVolumeFlowMetadata<TFluid> : QuantityMetadataBase<StandardVolumeFlow<TFluid>, StandardVolumeFlowUnit<TFluid>, StandardVolumeFlowMetadata<TFluid>>
        where TFluid : IFluid, new()
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Volume<TFluid, StandardConditions>() / c.Time()
        };

        public override StandardVolumeFlowUnit<TFluid> SI => StandardVolumeFlowUnit<TFluid>.MeterCubed.Per.Second;

        public override StandardVolumeFlow<TFluid> CreateQuantity(double value, string unit)
        {
            return new StandardVolumeFlow<TFluid>(value, (StandardVolumeFlowUnit<TFluid>)unit);
        }
    }

}