using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using System;
using System.Collections.Generic;

namespace Apocalibs.Units.Metadata.SI
{
    internal class LuminousIntensityMetadata : QuantityMetadataBase<LuminousIntensity, LuminousIntensityMetadata>
    {
        public override SIDimensions Dimensions => new SIDimensions { LuminousIntensity = 1 };

        public override string SI => "cd";

        protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            return new Dictionary<string, Lazy<UnitDefinition>>
            {
                {"cd", new Lazy<UnitDefinition>(() => new UnitDefinition("candela", v => v, si => si, UnitMetadataFlags.SI))}
            };
        }
    }
}