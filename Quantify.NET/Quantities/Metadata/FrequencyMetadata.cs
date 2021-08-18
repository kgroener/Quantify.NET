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
    [UnitDefinition("Hz", "Hertz", AllowPrefixes = true)]
    [UnitDefinition("Bd", "Baud", AllowPrefixes = true, Alias = "Hz")]
    [UnitDefinition("cps", "cycles per second", Alias = "Hz")]
    [UnitDefinition("rpm", "revolutions per minute", Alias = "min^-1")]
    [UnitDefinition("bpm", "beats per minute", Alias = "min^-1")]
    [UnitDefinition("bps", "beats per second", Alias = "s^-1")]
    [UnitDefinitionFromComposition(typeof(Time), -1)]
    internal class FrequencyMetadata : QuantityMetadataBase<Frequency, FrequencyUnit, FrequencyMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Time() ^ -1
        };

        public override FrequencyUnit SI => FrequencyUnit.Hertz;
        public override Frequency CreateQuantity(double value, string unit)
        {
            return new Frequency(value, (FrequencyUnit)unit);
        }
    }
}
