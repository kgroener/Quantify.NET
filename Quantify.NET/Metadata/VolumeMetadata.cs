using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities.FluidMechanics;
using Quantify.NET.Quantities;

namespace Quantify.NET.Metadata
{
    [UnitDefinition("l", "liter", Factor = 1E-3, AllowPrefixes = true)]
    [UnitDefinition("cc", "cubic centimeter", Factor = 1E-6)]
    [UnitDefinition("drop", "drop", Factor = 2E-7)]
    [UnitDefinition("cup", "cup", Factor = 4E-3)]
    [UnitDefinition("tsp", "teaspoon", Factor = 0.5e-5)]
    [UnitDefinition("tbs", "tablespoon", Factor = 1.5e-5)]
    [UnitDefinition("gal (imperial)", "imperial gallon", Factor = 0.00454609)]
    [UnitDefinition("gal (US)", "US liquid gallon", Factor = 0.003785411784)]
    [UnitDefinition("gal (dry)", "dry gallon", Factor = 1 / 227.0)]
    [UnitDefinition("pt (US)", "US pint", Factor = 4.73176473E-4)]
    [UnitDefinition("qt (US)", "US quart", Factor = 9.4635294549184E-4)]
    [UnitDefinition("fl oz", "ounces", Factor = 3E-5)]
    [UnitDefinition("pt (UK)", "UK pint", Factor = 5.6826125E-4)]
    [UnitDefinition("qt (UK)", "UK quart", Factor = 1 / 879.877)]
    [UnitDefinitionFromComposition(typeof(Length), 3)]
    internal class VolumeMetadata : QuantityMetadataBase<Volume, VolumeUnit, VolumeMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Length^3
        };

        public override SIDimensions Dimensions => new SIDimensions { Length = 3 };

        public override string SI => "m^3";

        public override Volume CreateQuantity(double value, string unit)
        {
            return new Volume(value, (VolumeUnit)unit);
        }
    }

    [UnitDefinitionFromComposition(typeof(Volume), 1, RequiresReformatOfAbbreviation = true)]
    [UnitDefinitionFromComposition(typeof(Length), 3)]
    internal class VolumeMetadata<TFluid, TFluidConditions> : QuantityMetadataBase<Quantities.Volume<TFluid, TFluidConditions>, VolumeUnit<TFluid, TFluidConditions>, VolumeMetadata<TFluid, TFluidConditions>>
        where TFluid : IFluid, new()
        where TFluidConditions : FluidConditions, new()
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => VolumeMetadata.Instance.Compositions
            .Concat(new Expression<Func<QuantityContainer, double>>[]
            {
                (c) => c.Volume
            });

        public override SIDimensions Dimensions => VolumeMetadata.Instance.Dimensions;
        public override string SI => FormatUnitAbbreviation(VolumeMetadata.Instance.SI, UnitMetadataFlags.SI, "S");

        public override Quantities.Volume<TFluid, TFluidConditions> CreateQuantity(double value, string unit)
        {
            return new Quantities.Volume<TFluid, TFluidConditions>(value, (VolumeUnit<TFluid, TFluidConditions>)unit);
        }
    }
}