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
    [UnitDefinitionFromComposition(typeof(Force), 1, typeof(Time), 1)]
    internal class ImpulseMetadata : QuantityMetadataBase<Impulse, ImpulseUnit, ImpulseMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[] {
            c => c.Force() * c.Time()
        };

        public override ImpulseUnit SI => ImpulseUnit.Newton.Second;

        public override Impulse CreateQuantity(double value, string unit)
        {
            return new Impulse(value, ImpulseUnit.Parse(unit));
        }
    }
}