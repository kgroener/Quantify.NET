using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;

namespace Quantify.NET.Metadata.SI
{
    [UnitDefinition("g", "gram", Factor = 1E-3, AllowPrefixes = true)]
    [UnitDefinition("t", "ton", Factor = 1000)]
    [UnitDefinition("lb", "pound", Factor = 0.45359237)]
    [UnitDefinition("oz", "ounce", Factor = 0.02834952)]
    internal class MassMetadata : QuantityMetadataBase<Mass, MassUnit, MassMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => Array.Empty<Expression<Func<QuantityContainer, double>>>();

        public override SIDimensions Dimensions => new SIDimensions { Mass = 1 };
        public override string SI => "kg";

        public override Mass CreateQuantity(double value, string unit)
        {
            return new Mass(value, (MassUnit)unit);
        }
    }
}