using Apocalibs.Units.Types.Geometry;
using Apocalibs.Units.Types.Metadata.Models;
using Apocalibs.Units.Types.SI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Apocalibs.Units.Metadata.Geometry
{
    internal class AreaMetadata : UnitMetadataBase<Area, AreaMetadata>
    {
        public override SIDimensions Dimensions => new SIDimensions() { Length = 2 };

        public override string SI => "m^2";

        protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            return Length.Units.ToDictionary(
                k => $"{k}^2",
                k => new Lazy<UnitDefinition>(() => new UnitDefinition(
                    $"{Length.Metadata.Units[k].Value.FullName} squared",
                    (v) => Length.Metadata.Units[k].Value.ConvertToSI(Length.Metadata.Units[k].Value.ConvertToSI(v)),
                    (si) => Length.Metadata.Units[k].Value.ConvertFromSI(Length.Metadata.Units[k].Value.ConvertFromSI(si)),
                    Length.Metadata.Units[k].Value.Flags))
            );
        }
    }
}