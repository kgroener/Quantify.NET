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
    [UnitDefinition("Bq", "becquerel")]
    [UnitDefinition("Ci", "curie", Factor = 3.7E10)]
    internal class RadioactivityMetadata : QuantityMetadataBase<Radioactivity, RadioactivityUnit, RadioactivityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.Time() ^ -1
        };

        public override RadioactivityUnit SI => RadioactivityUnit.Becquerel;
        public override Radioactivity CreateQuantity(double value, string unit)
        {
            return new Radioactivity(value, (RadioactivityUnit)unit);
        }
    }
}
