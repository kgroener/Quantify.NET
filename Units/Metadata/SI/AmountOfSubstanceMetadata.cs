using System;
using System.Collections.Generic;
using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities.SI;

namespace Apocalibs.Units.Metadata.SI
{
    internal class AmountOfSubstanceMetadata : QuantityMetadataBase<AmountOfSubstance, AmountOfSubstanceMetadata>
    {
        public override SIDimensions Dimensions => new SIDimensions {AmountOfSubstance = 1};

        public override string SI => "mol";

        protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            return new Dictionary<string, Lazy<UnitDefinition>>
            {
                {"mol", new Lazy<UnitDefinition>(() => new UnitDefinition("mole", v => v, si => si, UnitMetadataFlags.SI))},
                {
                    "particles",
                    new Lazy<UnitDefinition>(() => new UnitDefinition("particles", v => v / 6.02214076E+23, si => si * 6.02214076E+23, UnitMetadataFlags.NoPrefixAllowed))
                },
                {"lb-mol", new Lazy<UnitDefinition>(() => new UnitDefinition("pound-mole", v => v * 453.59237, si => si / 453.59237, UnitMetadataFlags.Imperial))}
            };
        }
    }
}