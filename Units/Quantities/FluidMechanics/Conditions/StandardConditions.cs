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

        public override string FormatUnitAbbreviation(string abbreviation, UnitMetadataFlags definition, string format = null)
        {
            return $"{abbreviation}s";
        }

        public override string FormatUnitName(string name, UnitMetadataFlags definition, string format = null)
        {
            return $"{name} standard";
        }
    }
}
