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
    [UnitDefinitionFromComposition(typeof(HeatCapacity), 1, typeof(AmountOfSubstance), -1)]
    internal class MolarHeatCapacityMetadata : QuantityMetadataBase<MolarHeatCapacity, MolarHeatCapacityUnit, MolarHeatCapacityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.HeatCapacity() / c.AmountOfSubstance()
        };

        public override MolarHeatCapacityUnit SI => MolarHeatCapacityUnit.Joule.Per.Kelvin.Per.Mole;
        public override MolarHeatCapacity CreateQuantity(double value, string unit)
        {
            return new MolarHeatCapacity(value, (MolarHeatCapacityUnit)unit);
        }
    }
}