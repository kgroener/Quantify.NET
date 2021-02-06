using System.Collections.Generic;
using Apocalibs.Units.Types.Metadata.Contracts;
using Apocalibs.Units.Types.Metadata.Models;

namespace Apocalibs.Units.Types.Metadata
{
    internal class LengthMetadata : IUnitMetadata
    {
        public string Dimension => nameof(Length);
        public IUnitMetadata[] DimensionCompounds => new[] { Length.Metadata };

        public string SI => "m";

        public IReadOnlyDictionary<string, UnitDefinition> Units => new Dictionary<string, UnitDefinition>
        {
            {
                "m", new UnitDefinition("meter",
                    v => v,
                    si => si, UnitMetadataFlags.SI)
            },
            {
                "Å", new UnitDefinition("ångström",
                    v => v / 1E+10,
                    si => si * 1E+10)
            },
            {
                "mi", new UnitDefinition("mile",
                    v => v / 0.00062137119,
                    si => si * 0.00062137119, UnitMetadataFlags.Imperial)
            },
            {
                "fur", new UnitDefinition("furlong",
                    v => v / 0.004970960,
                    si => si * 0.004970960, UnitMetadataFlags.Imperial)
            },
            {
                "ch", new UnitDefinition("chain",
                    v => v / 0.049710,
                    si => si * 0.049710, UnitMetadataFlags.Imperial)
            },
            {
                "rd", new UnitDefinition("rod",
                    v => v * (1D / 198D),
                    si => si / (1D / 198D), UnitMetadataFlags.Imperial)
            },
            {
                "pole", new UnitDefinition("pole",
                    v => v / 0.19883878151594686,
                    si => si * 0.19883878151594686, UnitMetadataFlags.Imperial)
            },
            {
                "perch", new UnitDefinition("perch",
                    v => v / 0.19883878151594686,
                    si => si * 0.19883878151594686, UnitMetadataFlags.Imperial)
            },
            {
                "fathom", new UnitDefinition("fathom",
                    v => v / 0.5464480874,
                    si => si * 0.5464480874, UnitMetadataFlags.Imperial)
            },
            {
                "yd", new UnitDefinition("yard",
                    v => v * 0.9144,
                    si => si / 0.9144, UnitMetadataFlags.Imperial)
            },
            {
                "ft", new UnitDefinition("foot",
                    v => v * 0.3048,
                    si => si / 0.3048, UnitMetadataFlags.Imperial)
            },
            {
                "h", new UnitDefinition("hand",
                    v => v / 9.842519685,
                    si => si * 9.842519685, UnitMetadataFlags.Imperial)
            },
            {
                "in", new UnitDefinition("inch",
                    v => v * 0.0254,
                    si => si / 0.0254, UnitMetadataFlags.Imperial)
            },
            {
                "nmi", new UnitDefinition("nautical mile",
                    v => v / 0.0005399568035,
                    si => si * 0.0005399568035, UnitMetadataFlags.Maritime | UnitMetadataFlags.Imperial)
            },
            {
                "pc", new UnitDefinition("parsec",
                    v => v / 3.24077885e-17,
                    si => si * 3.24077885e-17)
            },
            {
                "ly", new UnitDefinition("light-year",
                    v => v * 9460730472580800,
                    si => si / 9460730472580800)
            },
            {
                "AU", new UnitDefinition("astronomical unit",
                    v => v / 6.684578083e-12,
                    si => si * 6.684578083e-12)
            },
            {
                "planck", new UnitDefinition("planck length",
                    v => v * 1.616255E-35,
                    si => si / 1.616255E-35)
            }
        };
    }
}