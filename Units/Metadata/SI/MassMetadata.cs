using Apocalibs.Units.Metadata;
using Apocalibs.Units.Types.Metadata.Models;
using Apocalibs.Units.Types.SI;
using System;
using System.Collections.Generic;

namespace Apocalibs.Units.Types.Metadata.SI
{
    internal class MassMetadata : UnitMetadataBase<Mass, MassMetadata>
    {
        public override SIDimensions Dimensions => new SIDimensions() { Mass = 1 };
        public override string SI => "kg";

        protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            return new Dictionary<string, Lazy<UnitDefinition>>
        {
            {
                "g", new Lazy<UnitDefinition>(() => new UnitDefinition("gram", v => v / 1000,
                    si => si * 1000, UnitMetadataFlags.SI))
            },
            {
                "t", new Lazy<UnitDefinition>(() => new UnitDefinition("ton", v => v * 1000,
                    si => si / 1000))
            },
            {
                "lb", new Lazy<UnitDefinition>(() => new UnitDefinition("pound", v => v * 0.45359237,
                    si => si / 0.45359237, UnitMetadataFlags.Imperial))
            },
            {
                "oz", new Lazy<UnitDefinition>(() => new UnitDefinition("ounce", v => v * 0.02834952,
                    si => si / 0.02834952, UnitMetadataFlags.Imperial))
            }
        };
        }
    }
}