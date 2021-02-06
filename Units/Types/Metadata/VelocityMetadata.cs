using System.Collections.Generic;
using System.Linq;
using Apocalibs.Units.Types.Metadata.Contracts;
using Apocalibs.Units.Types.Metadata.Models;

namespace Apocalibs.Units.Types.Metadata
{
    internal class VelocityMetadata : IUnitMetadata
    {
        public VelocityMetadata()
        {
            var units = Length.Metadata.Units
                .SelectMany(l => Time.Metadata.Units.Select(t => new {Length = l, Time = t}))
                .ToDictionary(
                    k => $"{k.Length.Key}.{k.Time.Key}^-1",
                    v => new UnitDefinition($"{v.Length.Value.FullName} per {v.Time.Value.FullName}", u => ConvertUnitToSI(u, v.Length.Value, v.Time.Value),
                        si => ConvertUnitFromSI(si, v.Length.Value, v.Time.Value),
                        v.Length.Value.Flags | v.Time.Value.Flags));

            units.Add("mph", units["mi.h^-1"]);
            units.Add("c", new UnitDefinition("speed of light", v => v * 299792458, si => si / 299792458));

            Units = units;
        }

        public string Dimension => $"{nameof(Length)}.{nameof(Time)}^-1";
        public IUnitMetadata[] DimensionCompounds => new IUnitMetadata[] {Length.Metadata, Time.Metadata};

        public string SI => "m.s^-1";

        public IReadOnlyDictionary<string, UnitDefinition> Units { get; }

        private double ConvertUnitToSI(double value, UnitDefinition lengthUnitPart, UnitDefinition timeUnitPart)
        {
            var valueAsLengthSI = lengthUnitPart.ConvertToSI(value);
            var valueAsTimeSI = timeUnitPart.ConvertToSI(value);

            return value * (valueAsLengthSI / valueAsTimeSI);
        }

        private double ConvertUnitFromSI(double value, UnitDefinition lengthUnitPart, UnitDefinition timeUnitPart)
        {
            var valueAsLengthSI = lengthUnitPart.ConvertFromSI(value);
            var valueAsTimeSI = timeUnitPart.ConvertFromSI(value);

            return value * (valueAsLengthSI / valueAsTimeSI);
        }
    }
}
