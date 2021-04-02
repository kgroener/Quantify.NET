using Apocalibs.Units.Attributes;
using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Apocalibs.Units.Metadata.Geometry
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