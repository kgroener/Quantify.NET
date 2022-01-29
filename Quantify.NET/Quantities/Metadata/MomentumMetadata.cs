using Quantify.NET.Quantities.Metadata.Base;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinitionFromComposition(typeof(Mass), 1, typeof(Velocity), 1)]
    internal class MomentumMetadata : QuantityMetadataBase<Momentum, MomentumUnit, MomentumMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[] {
            c => c.Mass() * c.Velocity()
        };

        public override MomentumUnit SI => MomentumUnit.Kilo.Gram.Meter.Per.Second;

        public override Momentum CreateQuantity(double value, string unit)
        {
            return new Momentum(value, MomentumUnit.Parse(unit));
        }
    }
}