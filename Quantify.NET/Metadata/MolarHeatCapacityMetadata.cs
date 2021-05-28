using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Quantify.NET.Metadata
{
    [UnitDefinitionFromComposition(typeof(HeatCapacity), 1, typeof(AmountOfSubstance), -1)]
    internal class MolarHeatCapacityMetadata : QuantityMetadataBase<MolarHeatCapacity, MolarHeatCapacityUnit, MolarHeatCapacityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.HeatCapacity / c.AmountOfSubstance
        };

        public override MolarHeatCapacityUnit SI => MolarHeatCapacityUnit.JoulePerKelvinPerMole;
        public override MolarHeatCapacity CreateQuantity(double value, string unit)
        {
            return new MolarHeatCapacity(value, (MolarHeatCapacityUnit)unit);
        }
    }
}