using System.Collections.Generic;
using System.Linq;
using Apocalibs.Units.Types.Metadata.Contracts;
using Apocalibs.Units.Types.Metadata.Models;
using Apocalibs.Units.Types.SI;

namespace Apocalibs.Units.Types.Metadata.Geometry
{
    internal class VolumeMetadata : IUnitMetadata
    {
        public VolumeMetadata()
        {
            var units = Length.Metadata.Units.ToDictionary(
                k => $"{k.Key}^3",
                k => new UnitDefinition($"cubic {k.Value.FullName}",
                    v => k.Value.ConvertToSI(k.Value.ConvertToSI(k.Value.ConvertToSI(v))),
                    si => k.Value.ConvertFromSI(k.Value.ConvertFromSI(k.Value.ConvertFromSI(si))),
                    k.Value.Flags));

            units.Add("l", new UnitDefinition("liter", (v) => v / 1000, (si) => si * 1000));
            units.Add("cc", new UnitDefinition("cubic centimeter", v => v / 1000000, si => si * 1000000, UnitMetadataFlags.NoPrefixAllowed));
            units.Add("drop", new UnitDefinition("drop", (v) => v / 20000000, (si) => si * 20000000, UnitMetadataFlags.NoPrefixAllowed));
            units.Add("cup", new UnitDefinition("cup", v => v / 4000, si => si * 4000, UnitMetadataFlags.NoPrefixAllowed));
            units.Add("tsp", new UnitDefinition("teaspoon", v => v * 0.5e-5, si => si / 0.5e-5, UnitMetadataFlags.NoPrefixAllowed));
            units.Add("tbs", new UnitDefinition("tablespoon", v => v * 1.5e-5, si => si / 1.5e-5, UnitMetadataFlags.NoPrefixAllowed));
            units.Add("gal (imperial)", new UnitDefinition("imperial gallon", v => v / 219.96924829909, si => si * 219.96924829909, UnitMetadataFlags.Imperial));
            units.Add("gal (US)", new UnitDefinition("US liquid gallon", v => v / 264.17205235815, si => si * 264.17205235815, UnitMetadataFlags.Imperial));
            units.Add("gal (dry)", new UnitDefinition("dry gallon", v => v / 227, si => si * 227, UnitMetadataFlags.Imperial));
            units.Add("pt (US)", new UnitDefinition("US pint", v => v / 2113.3764188652, si => si * 2113.3764188652, UnitMetadataFlags.Imperial));
            units.Add("qt (US)", new UnitDefinition("US quart", (v) => v / 1056.68821, (si) => si * 1056.68821, UnitMetadataFlags.Imperial));
            units.Add("fl oz", new UnitDefinition("ounces", v => v * 3E-5, si => si / 3E-5, UnitMetadataFlags.Imperial));
            units.Add("pt (UK)", new UnitDefinition("UK pint", v => v / 1759.7539863927, si => si * 1759.7539863927, UnitMetadataFlags.Imperial));
            units.Add("qt (UK)", new UnitDefinition("UK quart", (v) => v / 879.877, (si) => si * 879.877, UnitMetadataFlags.Imperial));

            Units = units;
        }

        public SIDimensions Dimensions => new SIDimensions() { Length = 3 };

        public string SI => "m^3";

        public IReadOnlyDictionary<string, UnitDefinition> Units { get; }
    }
}