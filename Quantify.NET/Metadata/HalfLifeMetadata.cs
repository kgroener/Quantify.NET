using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;

namespace Quantify.NET.Metadata
{
    [UnitDefinitionFromComposition(typeof(Time), 1)]
    internal class HalfLifeMetadata : QuantityMetadataBase<HalfLife, HalfLifeUnit, HalfLifeMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.Time
        };

        public override HalfLifeUnit SI => HalfLifeUnit.Second;
        public override HalfLife CreateQuantity(double value, string unit)
        {
            return new HalfLife(value, HalfLifeUnit.FromUnit(unit));
        }
    }
}
