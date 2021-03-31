using System;
using System.Collections.Generic;
using System.Text;
using Apocalibs.Units.Metadata.Models;

namespace Apocalibs.Units.Quantities.FluidMechanics.Conditions
{
    public sealed class StandardConditions : FluidConditions
    {
        public override Temperature Temperature => new Temperature(20, TemperatureUnit.DegreeCelsius);
        public override Pressure Pressure => new Pressure(1, PressureUnit.Atmosphere);
        public override string FormatUnit(string unit, UnitMetadataFlags flags, string format)
        {
            bool isLongFormat = format.StartsWith("L");

            return isLongFormat ? $"{unit} standard" : $"{unit}s";
        }
    }
}
