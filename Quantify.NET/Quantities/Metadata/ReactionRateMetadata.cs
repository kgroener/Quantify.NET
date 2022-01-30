using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Metadata.Base;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Extensions;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinitionFromComposition(typeof(AmountOfSubstance), 1, typeof(Length), -3, typeof(Time), -1)]
    internal class ReactionRateMetadata : QuantityMetadataBase<ReactionRate, ReactionRateUnit, ReactionRateMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.AmountOfSubstance() / ((c.Length()^3) * c.Time())
        };

        public override ReactionRateUnit SI => ReactionRateUnit.Mole.Per.MeterCubed.Second;

        public override ReactionRate CreateQuantity(double value, string unit)
        {
            return new ReactionRate(value, (ReactionRateUnit)unit);
        }
    }
}
