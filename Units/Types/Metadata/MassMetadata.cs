using System.Collections.Generic;
using Apocalibs.Units.Types.Metadata.Contracts;
using Apocalibs.Units.Types.Metadata.Models;

namespace Apocalibs.Units.Types.Metadata
{
    internal class MassMetadata : IUnitMetadata
    {
        public string Dimension => nameof(Mass);
        public IUnitMetadata[] DimensionCompounds => new[] {Mass.Metadata};
        public string SI => "kg";

        public IReadOnlyDictionary<string, UnitDefinition> Units => new Dictionary<string, UnitDefinition>
        {
            {
                "g", new UnitDefinition("gram", v => v / 1000,
                    si => si * 1000, UnitMetadataFlags.SI)
            },
            {
                "t", new UnitDefinition("ton", v => v * 1000,
                    si => si / 1000)
            },
            {
                "lb", new UnitDefinition("pound", v => v * 0.45359237,
                    si => si / 0.45359237, UnitMetadataFlags.Imperial)
            },
            {
                "oz", new UnitDefinition("ounce", v => v * 0.02834952,
                    si => si / 0.02834952, UnitMetadataFlags.Imperial)
            }
        };
    }
}