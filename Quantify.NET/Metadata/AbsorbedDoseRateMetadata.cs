using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;

namespace Quantify.NET.Metadata
{
    [UnitDefinitionFromComposition(typeof(AbsorbedDose), 1, typeof(Time), -1)]
    internal class AbsorbedDoseRateMetadata : QuantityMetadataBase<AbsorbedDoseRate, AbsorbedDoseRateUnit, AbsorbedDoseRateMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.AbsorbedDose / c.Time
        };

        public override AbsorbedDoseRateUnit SI => AbsorbedDoseRateUnit.GrayPerSecond;
        public override AbsorbedDoseRate CreateQuantity(double value, string unit)
        {
            return new AbsorbedDoseRate(value, AbsorbedDoseRateUnit.FromUnit(unit));
        }
    }
}
