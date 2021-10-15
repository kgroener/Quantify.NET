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
    [UnitDefinitionFromComposition(typeof(Energy), 1, typeof(Temperature), -1)]
    internal class HeatCapacityMetadata : QuantityMetadataBase<HeatCapacity, HeatCapacityUnit, HeatCapacityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Energy() / c.Temperature()
        };

        public override HeatCapacityUnit SI => HeatCapacityUnit.Joule.Per.Kelvin;

        public override HeatCapacity CreateQuantity(double value, string unit)
        {
            return new HeatCapacity(value, (HeatCapacityUnit)unit);
        }
    }
}