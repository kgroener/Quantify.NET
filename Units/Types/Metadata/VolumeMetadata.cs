using Apocalibs.Units.Types.Metadata.Contracts;
using Apocalibs.Units.Types.Metadata.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Apocalibs.Units.Types.Metadata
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
            units.Add("gal (UK)", new UnitDefinition("UK liquid gallon", (v) => v / 220, (si) => si * 220, UnitMetadataFlags.Imperial));
            units.Add("gal (US)", new UnitDefinition("US liquid gallon", (v) => v / 264.2, (si) => si * 264.2, UnitMetadataFlags.Imperial));
            units.Add("gal (dry)", new UnitDefinition("dry gallon", (v) => v / 227, (si) => si * 227, UnitMetadataFlags.Imperial));
            units.Add("cc", new UnitDefinition("cubic centimeter", (v) => v / 1000000, (si) => si * 1000000, UnitMetadataFlags.Imperial));
            units.Add("drop", new UnitDefinition("drop", (v) => v / 20000000, (si) => si * 20000000, UnitMetadataFlags.NoPrefixAllowed));
            units.Add("cup", new UnitDefinition("cup", (v) => v / 4000, (si) => si * 4000, UnitMetadataFlags.Imperial));
            units.Add("tsp", new UnitDefinition("teaspoon", (v) => v / 0.5e-5, (si) => si * 0.5e-5, UnitMetadataFlags.NoPrefixAllowed));
            units.Add("tbl", new UnitDefinition("tablespoon", (v) => v / 1.5e-5, (si) => si * 1.5e-5, UnitMetadataFlags.NoPrefixAllowed));
            units.Add("pt (US)", new UnitDefinition("US pint", (v) => v / 2113.376419, (si) => si * 2113.376419, UnitMetadataFlags.Imperial));
            units.Add("qt (US)", new UnitDefinition("US quart", (v) => v / 1056.68821, (si) => si * 1056.68821, UnitMetadataFlags.Imperial));
            units.Add("fl oz (US)", new UnitDefinition("ounces", (v) => v / 33814.02272, (si) => si * 33814.02272, UnitMetadataFlags.Imperial));
            units.Add("pt (UK)", new UnitDefinition("UK pint", (v) => v / 1759.75, (si) => si * 1759.75, UnitMetadataFlags.Imperial));
            units.Add("qt (UK)", new UnitDefinition("UK quart", (v) => v / 879.877, (si) => si * 879.877, UnitMetadataFlags.Imperial));

            Units = units;
        }

        public SIDimensions Dimensions => new SIDimensions() { Length = 3 };

        public string SI => "m^3";

        public IReadOnlyDictionary<string, UnitDefinition> Units { get; }
    }
}