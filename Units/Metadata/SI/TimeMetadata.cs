using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Apocalibs.Units.Metadata.SI
{
    internal class TimeMetadata : QuantityMetadataBase<Time, TimeMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Time
        };

        public override SIDimensions Dimensions => new SIDimensions { Time = 1 };
        public override string SI => "s";

        protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            return new Dictionary<string, Lazy<UnitDefinition>>
            {
                {"s", new Lazy<UnitDefinition>(() => new UnitDefinition("second", v => v, si => si, UnitMetadataFlags.SI))},
                {"m", new Lazy<UnitDefinition>(() => new UnitDefinition("minute", v => v * 60, si => si / 60, UnitMetadataFlags.NoPrefixAllowed))},
                {"min", new Lazy<UnitDefinition>(() => new UnitDefinition("minute", v => v * 60, si => si / 60, UnitMetadataFlags.NoPrefixAllowed))},
                {"h", new Lazy<UnitDefinition>(() => new UnitDefinition("hour", v => v * 3600, si => si / 3600, UnitMetadataFlags.NoPrefixAllowed))},
                {"d", new Lazy<UnitDefinition>(() => new UnitDefinition("day", v => v * 86400, si => si / 86400, UnitMetadataFlags.NoPrefixAllowed))},
                {"wk", new Lazy<UnitDefinition>(() => new UnitDefinition("week", v => v * 604800, si => si / 604800, UnitMetadataFlags.NoPrefixAllowed))},
                {"mo", new Lazy<UnitDefinition>(() => new UnitDefinition("month", v => v * 2628000, si => si / 2628000, UnitMetadataFlags.NoPrefixAllowed))},
                {"yr", new Lazy<UnitDefinition>(() => new UnitDefinition("year", v => v * 31536000, si => si / 31536000, UnitMetadataFlags.NoPrefixAllowed))},
                {"fn", new Lazy<UnitDefinition>(() => new UnitDefinition("fortnight", v => v * 1209600, si => si / 1209600, UnitMetadataFlags.NoPrefixAllowed))},
                {"planck", new Lazy<UnitDefinition>(() => new UnitDefinition("planck time", v => v / 5.391247E-44, si => si * 5.391247E-44, UnitMetadataFlags.NoPrefixAllowed))},
                {"century", new Lazy<UnitDefinition>(() => new UnitDefinition("century", v => v * 3153600000, si => si / 3153600000, UnitMetadataFlags.NoPrefixAllowed))}
            };
        }
    }
}