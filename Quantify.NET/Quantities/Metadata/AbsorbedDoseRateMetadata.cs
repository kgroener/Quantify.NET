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
    [UnitDefinitionFromComposition(typeof(AbsorbedDose), 1, typeof(Time), -1)]
    internal class AbsorbedDoseRateMetadata : QuantityMetadataBase<AbsorbedDoseRate, AbsorbedDoseRateUnit, AbsorbedDoseRateMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.AbsorbedDose() / c.Time()
        };

        public override AbsorbedDoseRateUnit SI => AbsorbedDoseRateUnit.Gray.Per.Second;
        public override AbsorbedDoseRate CreateQuantity(double value, string unit)
        {
            return new AbsorbedDoseRate(value, (AbsorbedDoseRateUnit)unit);
        }
    }
}
