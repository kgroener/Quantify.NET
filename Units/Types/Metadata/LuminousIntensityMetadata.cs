using Apocalibs.Units.Types.Metadata.Contracts;
using Apocalibs.Units.Types.Metadata.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Apocalibs.Units.Types.Metadata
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