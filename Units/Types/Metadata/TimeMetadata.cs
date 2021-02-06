using System.Collections.Generic;
using Apocalibs.Units.Types.Metadata.Contracts;
using Apocalibs.Units.Types.Metadata.Models;

namespace Apocalibs.Units.Types.Metadata
{
    internal class TimeMetadata : IUnitMetadata
    {
        public string Dimension => nameof(Time);

        public IUnitMetadata[] DimensionCompounds => new[] {Time.Metadata};
        public string SI => "s";

        public IReadOnlyDictionary<string, UnitDefinition> Units => new Dictionary<string, UnitDefinition>
        {
            {"s", new UnitDefinition("seconds", v => v, si => si, UnitMetadataFlags.SI)},
            {"m", new UnitDefinition("minutes", v => v * 60, si => si / 60, UnitMetadataFlags.NoPrefixAllowed)},
            {"min", new UnitDefinition("minutes", v => v * 60, si => si / 60, UnitMetadataFlags.NoPrefixAllowed)},
            {"h", new UnitDefinition("hours", v => v * 3600, si => si / 3600, UnitMetadataFlags.NoPrefixAllowed)},
            {"d", new UnitDefinition("days", v => v * 86400, si => si / 86400, UnitMetadataFlags.NoPrefixAllowed)},
            {"wk", new UnitDefinition("weeks", v => v * 604800, si => si / 604800, UnitMetadataFlags.NoPrefixAllowed)},
            {"mo", new UnitDefinition("months", v => v * 2628000, si => si / 2628000, UnitMetadataFlags.NoPrefixAllowed)},
            {"yr", new UnitDefinition("years", v => v * 31536000, si => si / 31536000, UnitMetadataFlags.NoPrefixAllowed)},
            {"fn", new UnitDefinition("fortnight", v => v * 1209600, si => si / 1209600, UnitMetadataFlags.NoPrefixAllowed)},
            {"planck", new UnitDefinition("planck time", v => v / 5.391247E-44, si => si * 5.391247E-44, UnitMetadataFlags.NoPrefixAllowed)},
            {"century", new UnitDefinition("century", v => v * 3153600000, si => si / 3153600000, UnitMetadataFlags.NoPrefixAllowed)}
        };
    }
}