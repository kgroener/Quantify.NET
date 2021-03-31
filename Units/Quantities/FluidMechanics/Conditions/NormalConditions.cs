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
        public override string FormatUnit(string unit, UnitMetadataFlags flags, string format)
        {
            bool isLongFormat = format != null && format.StartsWith("L");
            if (flags.HasFlag(UnitMetadataFlags.AmericanNotation))
            {
                return isLongFormat ? $"standard {unit}" : $"s{unit}";
            }

            return isLongFormat ? $"{unit} normal" : $"{unit}n";
        }
    }
}
