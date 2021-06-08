using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Quantify.NET.Metadata
{
    [UnitDefinitionFromComposition(typeof(ElectricCurrent), 1, typeof(Area), -1)]
    class ElectricCurrentDensityMetadata : QuantityMetadataBase<ElectricCurrentDensity, ElectricCurrentDensityUnit, ElectricCurrentDensityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.ElectricCurrent / c.Area
        };

        public override ElectricCurrentDensityUnit SI => ElectricCurrentDensityUnit.AmperePerMeterSquared;

        public override ElectricCurrentDensity CreateQuantity(double value, string unit)
        {
            return new ElectricCurrentDensity(value, (ElectricCurrentDensityUnit)unit);
        }
    }
}
