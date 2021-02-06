using System;
using System.Collections.Generic;
using System.Linq;
using Apocalibs.Units.Types.Metadata.Contracts;
using Apocalibs.Units.Types.Metadata.Models;

namespace Apocalibs.Units.Types.Metadata
{
    internal class AccelerationMetadata : IUnitMetadata
    {
        public string Dimension => $"{nameof(Length)}.{nameof(Time)}^-2";
        public IUnitMetadata[] DimensionCompounds => new IUnitMetadata[] { Length.Metadata, Time.Metadata };
        public string SI => "m.s^-2";

        public IReadOnlyDictionary<string, UnitDefinition> Units => Length.Metadata.Units
            .SelectMany(l => Time.Metadata.Units.Select(t => new { Length = l, Time = t }))
            .ToDictionary(
                k => $"{k.Length.Key}.{k.Time.Key}^-2",
                v => new UnitDefinition($"{v.Length.Value.FullName} per {v.Time.Value.FullName} squared", u => ConvertUnitToSI(u, v.Length.Value, v.Time.Value),
                    si => ConvertUnitFromSI(si, v.Length.Value, v.Time.Value),
                    v.Length.Value.Flags | v.Time.Value.Flags));

        private double ConvertUnitToSI(double value, UnitDefinition lengthUnitPart, UnitDefinition timeUnitPart)
        {
            var valueAsLengthSI = lengthUnitPart.ConvertToSI(value);
            var valueAsTimeSI = timeUnitPart.ConvertToSI(Math.Sqrt(value));

            return value * (valueAsLengthSI / (valueAsTimeSI * valueAsTimeSI));
        }

        private double ConvertUnitFromSI(double value, UnitDefinition lengthUnitPart, UnitDefinition timeUnitPart)
        {
            var valueAsLengthSI = lengthUnitPart.ConvertFromSI(value);
            var valueAsTimeSI = timeUnitPart.ConvertFromSI(Math.Sqrt(value));

            return value * (valueAsLengthSI / (valueAsTimeSI * valueAsTimeSI));
        }
    }
}