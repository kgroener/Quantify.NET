using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinition("g", "gram", Factor = 1E-3, AllowPrefixes = true)]
    [UnitDefinition("t", "ton", Factor = 1000)]
    [UnitDefinition("lb", "pound", Factor = 0.45359237)]
    [UnitDefinition("oz", "ounce", Factor = 0.02834952)]
    internal class MassMetadata : QuantityMetadataBase<Mass, MassUnit, MassMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => Array.Empty<Expression<Func<QuantityContainer, double>>>();

        public override MassUnit SI => MassUnit.Kilo.Gram;

        public override Mass CreateQuantity(double value, string unit)
        {
            return new Mass(value, (MassUnit)unit);
        }
    }
}