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
    [UnitDefinitionFromComposition(typeof(Mass), 1, typeof(Length), 2)]
    internal class MomentOfInertiaMetadata : QuantityMetadataBase<MomentOfInertia, MomentOfInertiaUnit, MomentOfInertiaMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[] {
            c => c.Mass() * (c.Length()^2)
        };

        public override MomentOfInertiaUnit SI => MomentOfInertiaUnit.Kilo.Gram.MeterSquared;

        public override MomentOfInertia CreateQuantity(double value, string unit)
        {
            return new MomentOfInertia(value, MomentOfInertiaUnit.Parse(unit));
        }
    }
}