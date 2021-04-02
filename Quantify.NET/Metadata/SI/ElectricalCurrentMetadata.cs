using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;

namespace Quantify.NET.Metadata.SI
{
    [UnitDefinition("A", "ampere", AllowPrefixes = true)]
    internal class ElectricalCurrentMetadata : QuantityMetadataBase<ElectricalCurrent, ElectricalCurrentUnit, ElectricalCurrentMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => Array.Empty<Expression<Func<QuantityContainer, double>>>();

        public override SIDimensions Dimensions => new SIDimensions { ElectricalCurrent = 1 };

        public override string SI => "A";

        public override ElectricalCurrent CreateQuantity(double value, string unit)
        {
            return new ElectricalCurrent(value, (ElectricalCurrentUnit)unit);
        }
    }
}