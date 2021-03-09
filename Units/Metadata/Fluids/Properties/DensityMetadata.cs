using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;

namespace Apocalibs.Units.Metadata.Fluids.Properties
{
    internal class DensityMetadata : QuantityMetadataBase<Density, DensityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Mass / c.Volume
        };

        public override SIDimensions Dimensions => new SIDimensions() {Length = -3, Mass = 1};
        public override string SI => "kg/m^3";
    }
}
