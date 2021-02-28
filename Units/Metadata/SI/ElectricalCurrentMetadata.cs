using Apocalibs.Units.Metadata;
using Apocalibs.Units.Types.Metadata.Models;
using Apocalibs.Units.Types.SI;
using System;
using System.Collections.Generic;

namespace Apocalibs.Units.Types.Metadata.SI
{
    internal class ElectricalCurrentMetadata : UnitMetadataBase<ElectricalCurrent, ElectricalCurrentMetadata>
    {
        public override SIDimensions Dimensions => new SIDimensions() { ElectricalCurrent = 1 };

        public override string SI => "A";

        protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            return new Dictionary<string, Lazy<UnitDefinition>>()
        {
            { "A", new Lazy<UnitDefinition>(() => new UnitDefinition("ampere", (v) => v, (si) => si, UnitMetadataFlags.SI)) }
        };
        }
    }
}