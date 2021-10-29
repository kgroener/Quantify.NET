using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinitionFromComposition(typeof(RadiantIntensity), 1, typeof(Area), -1)]
    internal class RadianceMetadata : QuantityMetadataBase<Radiance, RadianceUnit, RadianceMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[] {
            c => c.RadiantIntensity() / c.Area()
        };

        public override RadianceUnit SI => RadianceUnit.Watt.Per.Steradian.MeterSquared;

        public override Radiance CreateQuantity(double value, string unit)
        {
            return new Radiance(value, RadianceUnit.Parse(unit));
        }
    }
}