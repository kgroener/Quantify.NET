using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Quantify.NET.Metadata
{
    [UnitDefinitionFromComposition(typeof(Mass), 1, typeof(Volume), -1)]
    internal class DensityMetadata : QuantityMetadataBase<Density, DensityUnit, DensityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Mass / c.Volume
        };

        public override DensityUnit SI => DensityUnit.KilogramPerMeterCubed;

        public override Density CreateQuantity(double value, string unit)
        {
            return new Density(value, (DensityUnit)unit);
        }
    }
}