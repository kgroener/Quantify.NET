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
    [UnitDefinitionFromComposition(typeof(Power), 1, typeof(Area), -1)]
    internal class HeatFluxDensityMetadata : QuantityMetadataBase<HeatFluxDensity, HeatFluxDensityUnit, HeatFluxDensityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[] {
            c => c.Power() /  c.Area()
        };

        public override HeatFluxDensityUnit SI => HeatFluxDensityUnit.Watt.Per.MeterSquared;

        public override HeatFluxDensity CreateQuantity(double value, string unit)
        {
            return new HeatFluxDensity(value, HeatFluxDensityUnit.Parse(unit));
        }
    }
}