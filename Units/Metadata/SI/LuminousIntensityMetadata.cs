using Apocalibs.Units.Metadata;
using Apocalibs.Units.Types.Metadata.Models;
using Apocalibs.Units.Types.SI;
using System;
using System.Collections.Generic;

namespace Apocalibs.Units.Types.Metadata.SI
{
    internal class LuminousIntensityMetadata : UnitMetadataBase<LuminousIntensity, LuminousIntensityMetadata>
    {
        public override SIDimensions Dimensions => new SIDimensions() { LuminousIntensity = 1 };

        public override string SI => "cd";

        protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            return new Dictionary<string, Lazy<UnitDefinition>>()
            {
                {"cd", new Lazy<UnitDefinition>(() => new UnitDefinition("candela", (v) => v, (si) => si, UnitMetadataFlags.SI)) }
            };
        }
    }
}