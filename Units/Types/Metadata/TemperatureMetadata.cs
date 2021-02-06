using System.Collections.Generic;
using Apocalibs.Units.Types.Metadata.Contracts;
using Apocalibs.Units.Types.Metadata.Models;

namespace Apocalibs.Units.Types.Metadata
{
    internal class TemperatureMetadata : IUnitMetadata
    {
        public string Dimension => $"{nameof(Temperature)}";

        public IUnitMetadata[] DimensionCompounds => new IUnitMetadata[] {Temperature.Metadata};

        public string SI => "K";

        public IReadOnlyDictionary<string, UnitDefinition> Units => new Dictionary<string, UnitDefinition>
        {
            {
                "K", new UnitDefinition("Kelvin",
                    v => v, si => si,
                    UnitMetadataFlags.SI | UnitMetadataFlags.NoPrefixAllowed, 1)
            },
            {
                "°C", new UnitDefinition("degree Celsius",
                    v => v + 273.15, si => si - 273.15,
                    UnitMetadataFlags.NoPrefixAllowed, 1)
            },
            {
                "°F", new UnitDefinition("degree Fahrenheit",
                    v => ((v - 32) * (5d / 9d)) + 273.15, si => ((si - 273.15) * (9d / 5d)) + 32,
                    UnitMetadataFlags.NoPrefixAllowed, 9d / 5d)
            },
            {
                "°R", new UnitDefinition("degree Rankine",
                    v => v * (5d / 9d), si => si * (9d / 5d),
                    UnitMetadataFlags.NoPrefixAllowed, 9d / 5d)
            }
        };
    }
}