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
    [UnitDefinitionFromComposition(typeof(Energy), 1)]
    internal class HeatMetadata : QuantityMetadataBase<Heat, HeatUnit, HeatMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]{
            c => c.Energy()
        };

        public override HeatUnit SI => HeatUnit.Joule;

        public override Heat CreateQuantity(double value, string unit)
        {
            return new Heat(value, HeatUnit.Parse(unit));
        }
    }
}