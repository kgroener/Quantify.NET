using System;
using System.Collections.Generic;
using System.Text;
using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities.Offsets;

namespace Apocalibs.Units.Quantities.FluidMechanics.Conditions
{
    public sealed class NormalConditions : FluidConditions
    {
        public override Temperature Temperature => new Temperature(0, TemperatureUnit.DegreeCelsius);
        public override Pressure Pressure => new Pressure(1, PressureUnit.Atmosphere);
        public override string FormatUnitAbbreviation(string abbreviation, UnitMetadataFlags definition, string format = null)
        {
            return definition.HasFlag(UnitMetadataFlags.AmericanNotation) ? $"s{abbreviation}" : $"{abbreviation}n";
        }

        public override string FormatUnitName(string name, UnitMetadataFlags definition, string format = null)
        {
            return definition.HasFlag(UnitMetadataFlags.AmericanNotation) ? $"standard {name}" : $"{name} normal";
        }
    }
}
