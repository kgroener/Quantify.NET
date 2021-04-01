using Apocalibs.Units.Attributes;
using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Apocalibs.Units.Metadata.SI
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