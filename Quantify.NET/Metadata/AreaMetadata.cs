using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;

namespace Quantify.NET.Metadata
{
    [UnitDefinitionFromComposition(typeof(Length), 2)]
    internal class AreaMetadata : QuantityMetadataBase<Area, AreaUnit, AreaMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Length^2
        };

        public override SIDimensions Dimensions => new SIDimensions { Length = 2 };

        public override string SI => "m^2";

        public override Area CreateQuantity(double value, string unit)
        {
            return new Area(value, (AreaUnit)unit);
        }
    }
}