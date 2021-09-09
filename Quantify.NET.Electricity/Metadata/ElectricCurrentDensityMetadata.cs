using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Electricity.Units;
using Quantify.NET.Electricity;

namespace Quantify.NET.Electricity.Metadata
{
    [UnitDefinitionFromComposition(typeof(ElectricCurrent), 1, typeof(Area), -1)]
    class ElectricCurrentDensityMetadata : QuantityMetadataBase<ElectricCurrentDensity, ElectricCurrentDensityUnit, ElectricCurrentDensityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.ElectricCurrent() / c.Area()
        };

        public override ElectricCurrentDensityUnit SI => ElectricCurrentDensityUnit.Ampere.Per.MeterSquared;

        public override ElectricCurrentDensity CreateQuantity(double value, string unit)
        {
            return new ElectricCurrentDensity(value, (ElectricCurrentDensityUnit)unit);
        }
    }
}
