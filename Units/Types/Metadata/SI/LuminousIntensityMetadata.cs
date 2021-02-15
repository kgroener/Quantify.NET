using System.Collections.Generic;
using Apocalibs.Units.Types.Metadata.Contracts;
using Apocalibs.Units.Types.Metadata.Models;

namespace Apocalibs.Units.Types.Metadata.SI
{
    internal class LuminousIntensityMetadata : IUnitMetadata
    {
        public SIDimensions Dimensions => new SIDimensions() { LuminousIntensity = 1 };

        public string SI => "cd";

        public IReadOnlyDictionary<string, UnitDefinition> Units => new Dictionary<string, UnitDefinition>()
        {
            {"cd", new UnitDefinition("candela", (v) => v, (si) => si, UnitMetadataFlags.SI) }
        };
    }
}