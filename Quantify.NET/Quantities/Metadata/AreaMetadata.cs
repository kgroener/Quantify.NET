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
    [UnitDefinitionFromComposition(typeof(Length), 2)]
    internal class AreaMetadata : QuantityMetadataBase<Area, AreaUnit, AreaMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Length()^2
        };

        public override AreaUnit SI => AreaUnit.MeterSquared;

        public override Area CreateQuantity(double value, string unit)
        {
            return new Area(value, (AreaUnit)unit);
        }
    }
}