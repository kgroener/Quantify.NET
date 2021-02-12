using System.Collections.Generic;
using Apocalibs.Units.Types.Metadata.Contracts;
using Apocalibs.Units.Types.Metadata.Models;

namespace Apocalibs.Units.Types.Metadata.SI
{
    internal class AmountOfSubstanceMetadata : IUnitMetadata
    {
        public SIDimensions Dimensions => new SIDimensions() { AmountOfSubstance = 1 };

        public string SI => "mol";

        public IReadOnlyDictionary<string, UnitDefinition> Units => new Dictionary<string, UnitDefinition>()
        {
            { "mol", new UnitDefinition("mole", (v) => v, (si) => si, UnitMetadataFlags.SI) },
            { "particles", new UnitDefinition("particles", (v) => v / 6.02214076E+23, (si) => si * 6.02214076E+23, UnitMetadataFlags.NoPrefixAllowed) },
            { "lb-mol", new UnitDefinition("pound-mole", (v) => v * 453.59237, (si) => si / 453.59237, UnitMetadataFlags.Imperial) },
        };
    }
}