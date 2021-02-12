using System;
using System.Collections.Generic;
using System.Linq;
using Apocalibs.Units.Types.Metadata.Contracts;
using Apocalibs.Units.Types.Metadata.Models;
using Apocalibs.Units.Types.SI;

namespace Apocalibs.Units.Types.Metadata.Mechanics.Kinematics
{
    internal abstract class KinematicsMetadataBase : IUnitMetadata
    {
        private readonly int _timePower;

        protected KinematicsMetadataBase(int timePower)
        {
            _timePower = timePower;

            string fullNameTimePart;
            switch (timePower)
            {
                case -3:
                    fullNameTimePart = "per {0} cubed";
                    break;
                case -2:
                    fullNameTimePart = "per {0} squared";
                    break;
                case -1:
                    fullNameTimePart = "per {0}";
                    break;
                case 0:
                    fullNameTimePart = string.Empty;
                    break;
                case 1:
                    fullNameTimePart = "{0}";
                    break;
                case 2:
                    fullNameTimePart = "{0} squared";
                    break;
                case 3:
                    fullNameTimePart = "{0} cubed";
                    break;
                default:
                    fullNameTimePart = timePower < 0 ? $"per {{0}} to the {timePower}th" : $"{{0}} to the {timePower}th";
                    break;
            }


            SI = timePower == 1 ? "m.s" : $"m.s^{timePower}";
            var units = Length.Metadata.Units
                .SelectMany(l => Time.Metadata.Units.Select(t => new {Length = l, Time = t}))
                .ToDictionary(
                    k => timePower == 1 ? $"{k.Length.Key}.{k.Time.Key}" : $"{k.Length.Key}.{k.Time.Key}^{timePower}",
                    v => new UnitDefinition($"{v.Length.Value.FullName} {string.Format(fullNameTimePart, v.Time.Value.FullName)}",
                        u => ConvertUnitToSI(u, v.Length.Value, v.Time.Value),
                        si => ConvertUnitFromSI(si, v.Length.Value, v.Time.Value),
                        v.Length.Value.Flags | v.Time.Value.Flags | UnitMetadataFlags.IsComposedOfMultipleBaseUnits));

            ConfigureUnits(units);

            Units = units;
        }

        protected virtual void ConfigureUnits(Dictionary<string, UnitDefinition> units)
        {
        }

        public string SI { get; }

        public IReadOnlyDictionary<string, UnitDefinition> Units { get; }

        public SIDimensions Dimensions => new SIDimensions {Length = 1, Time = _timePower};

        private double ConvertUnitToSI(double value, UnitDefinition lengthUnitPart, UnitDefinition timeUnitPart)
        {
            var valueAsLengthSI = lengthUnitPart.ConvertToSI(value);

            var valueAsTimeSI = timeUnitPart.ConvertToSI(1);
            return valueAsLengthSI * Math.Pow(valueAsTimeSI, _timePower);
        }

        private double ConvertUnitFromSI(double value, UnitDefinition lengthUnitPart, UnitDefinition timeUnitPart)
        {
            var valueAsLengthSI = lengthUnitPart.ConvertFromSI(value);

            var valueAsTimeSI = timeUnitPart.ConvertFromSI(1);
            return valueAsLengthSI * Math.Pow(valueAsTimeSI, _timePower);
        }
    }
}
