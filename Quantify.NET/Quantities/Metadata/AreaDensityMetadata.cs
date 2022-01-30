using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinitionFromComposition(typeof(Mass), 1, typeof(Area), -1)]
    internal class AreaDensityMetadata : QuantityMetadataBase<AreaDensity, AreaDensityUnit, AreaDensityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions =>
            new Expression<Func<QuantityContainer, double>>[]
            {
                (c) => c.Mass() / c.Area()
            };

        public override AreaDensityUnit SI => AreaDensityUnit.Kilo.Gram.Per.MeterSquared;
        public override AreaDensity CreateQuantity(double value, string unit)
        {
            return new AreaDensity(value, AreaDensityUnit.Parse(unit));
        }
    }
}
