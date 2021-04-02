using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;

namespace Quantify.NET.Metadata.SI
{
    [UnitDefinition("s", "second", AllowPrefixes = true)]
    [UnitDefinition("m", "minute", Factor = 60)]
    [UnitDefinition("min", "minute", Factor = 60)]
    [UnitDefinition("h", "hour", Factor = 3600)]
    [UnitDefinition("d", "day", Factor = 86400)]
    [UnitDefinition("wk", "week", Factor = 604800)]
    [UnitDefinition("mo", "month", Factor = 2628000)]
    [UnitDefinition("yr", "year", Factor = 31536000)]
    [UnitDefinition("fn", "fortnight", Factor = 1209600)]
    [UnitDefinition("century", "century", Factor = 3153600000)]
    internal class TimeMetadata : QuantityMetadataBase<Time, TimeUnit, TimeMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => Array.Empty<Expression<Func<QuantityContainer, double>>>();

        public override SIDimensions Dimensions => new SIDimensions { Time = 1 };
        public override string SI => "s";

        public override Time CreateQuantity(double value, string unit)
        {
            return new Time(value, (TimeUnit)unit);
        }
    }
}