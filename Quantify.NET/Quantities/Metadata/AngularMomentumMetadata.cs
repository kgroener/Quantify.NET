using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinitionFromComposition(typeof(Mass), 1, typeof(Length), 2, typeof(Time), -1)]
    internal class AngularMomentumMetadata : QuantityMetadataBase<AngularMomentum, AngularMomentumUnit, AngularMomentumMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.Mass() * (c.Length() ^ 2) / c.Time()
        };

        public override AngularMomentumUnit SI => AngularMomentumUnit.Kilo.Gram.MeterSquared.Per.Second;
        public override AngularMomentum CreateQuantity(double value, string unit)
        {
            return new AngularMomentum(value, AngularMomentumUnit.Parse(unit));
        }
    }
}
