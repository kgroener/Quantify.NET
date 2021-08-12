using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Metadata.Base;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinitionFromComposition(typeof(HeatCapacity), 1, typeof(Mass), -1)]
    internal class SpecificHeatCapacityMetadata : QuantityMetadataBase<SpecificHeatCapacity, SpecificHeatCapacityUnit, SpecificHeatCapacityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.HeatCapacity / c.Mass
        };

        public override SpecificHeatCapacityUnit SI => SpecificHeatCapacityUnit.JoulePerKelvinPerKilogram;

        public override SpecificHeatCapacity CreateQuantity(double value, string unit)
        {
            return new SpecificHeatCapacity(value, (SpecificHeatCapacityUnit)unit);
        }
    }
}