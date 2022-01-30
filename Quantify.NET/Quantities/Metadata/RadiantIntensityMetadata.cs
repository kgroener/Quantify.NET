using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinitionFromComposition(typeof(Power), 1, typeof(SolidAngle), -1)]
    internal class RadiantIntensityMetadata : QuantityMetadataBase<RadiantIntensity, RadiantIntensityUnit, RadiantIntensityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[] {
            c => c.Power() / c.SolidAngle()
        };

        public override RadiantIntensityUnit SI => RadiantIntensityUnit.Watt.Per.Steradian;

        public override RadiantIntensity CreateQuantity(double value, string unit)
        {
            return new RadiantIntensity(value, RadiantIntensityUnit.Parse(unit));
        }
    }
}