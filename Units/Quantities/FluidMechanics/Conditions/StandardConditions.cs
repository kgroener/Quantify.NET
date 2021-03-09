using System;
using System.Collections.Generic;
using System.Text;
using Apocalibs.Units.Metadata.Models;

namespace Apocalibs.Units.Quantities.FluidMechanics.Conditions
{
    public sealed class StandardConditions : FluidConditions
    {
        public override Temperature Temperature => new Temperature(20, "°C");
        public override Pressure Pressure => new Pressure(1, "atm");
        public override string FormatUnit(string unit, UnitMetadataFlags flags, string format)
        {
            bool isLongFormat = format.StartsWith("L");

            return isLongFormat ? $"{unit} standard" : $"{unit}s";
        }
    }
}
