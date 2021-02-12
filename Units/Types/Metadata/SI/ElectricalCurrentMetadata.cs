using System.Collections.Generic;
using Apocalibs.Units.Types.Metadata.Contracts;
using Apocalibs.Units.Types.Metadata.Models;

namespace Apocalibs.Units.Types.Metadata.SI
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