using Apocalibs.Units.Types.Metadata.Contracts;
using Apocalibs.Units.Types.Metadata.Models;
using System.Collections.Generic;

namespace Apocalibs.Units.Types.Metadata
{
    internal class ElectricalCurrentMetadata : IUnitMetadata
    {
        public SIDimensions Dimensions => new SIDimensions() { ElectricalCurrent = 1 };

        public string SI => "A";

        public IReadOnlyDictionary<string, UnitDefinition> Units => new Dictionary<string, UnitDefinition>()
        {
            { "A", new UnitDefinition("ampere", (v) => v, (si) => si, UnitMetadataFlags.SI) }
        };
    }
}