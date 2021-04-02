using Apocalibs.Units.Attributes;
using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Apocalibs.Units.Metadata.Fluids.Properties
{
    [UnitDefinitionFromComposition(typeof(Mass), 1, typeof(Volume), -1)]
    internal class DensityMetadata : QuantityMetadataBase<Density, DensityUnit, DensityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Mass / c.Volume
        };

        public override SIDimensions Dimensions => new SIDimensions() { Length = -3, Mass = 1 };
        public override string SI => "kg/m^3";

        public override Density CreateQuantity(double value, string unit)
        {
            return new Density(value, (DensityUnit)unit);
        }
    }
}