using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Apocalibs.Units.Metadata.SI
{
    internal class TimeMetadata : QuantityMetadataBase<Time, TimeMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => Array.Empty<Expression<Func<QuantityContainer, double>>>();

        public override SIDimensions Dimensions => new SIDimensions { Time = 1 };
        public override string SI => "s";

        protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            return new Dictionary<string, Lazy<UnitDefinition>>
            {
                {"s", new Lazy<UnitDefinition>(() => new UnitDefinition("second", 1, flags: UnitMetadataFlags.SI))},
                {"m", new Lazy<UnitDefinition>(() => new UnitDefinition("minute", 60, flags: UnitMetadataFlags.NoPrefixAllowed))},
                {"min", new Lazy<UnitDefinition>(() => new UnitDefinition("minute", 60, flags: UnitMetadataFlags.NoPrefixAllowed))},
                {"h", new Lazy<UnitDefinition>(() => new UnitDefinition("hour", 3600, flags: UnitMetadataFlags.NoPrefixAllowed))},
                {"d", new Lazy<UnitDefinition>(() => new UnitDefinition("day", 86400, flags: UnitMetadataFlags.NoPrefixAllowed))},
                {"wk", new Lazy<UnitDefinition>(() => new UnitDefinition("week", 604800, flags: UnitMetadataFlags.NoPrefixAllowed))},
                {"mo", new Lazy<UnitDefinition>(() => new UnitDefinition("month", 2628000, flags: UnitMetadataFlags.NoPrefixAllowed))},
                {"yr", new Lazy<UnitDefinition>(() => new UnitDefinition("year", 31536000, flags: UnitMetadataFlags.NoPrefixAllowed))},
                {"fn", new Lazy<UnitDefinition>(() => new UnitDefinition("fortnight", 1209600, flags: UnitMetadataFlags.NoPrefixAllowed))},
                {"century", new Lazy<UnitDefinition>(() => new UnitDefinition("century", 3153600000, flags: UnitMetadataFlags.NoPrefixAllowed))}
            };
        }
    }
}