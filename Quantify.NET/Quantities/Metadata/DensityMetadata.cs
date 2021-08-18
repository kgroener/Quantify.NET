using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinitionFromComposition(typeof(Mass), 1, typeof(Volume), -1)]
    internal class DensityMetadata : QuantityMetadataBase<Density, DensityUnit, DensityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Mass() / c.Volume()
        };

        public override DensityUnit SI => DensityUnit.Kilo.Gram.Per.Liter; //TODO

        public override Density CreateQuantity(double value, string unit)
        {
            return new Density(value, (DensityUnit)unit);
        }
    }
}