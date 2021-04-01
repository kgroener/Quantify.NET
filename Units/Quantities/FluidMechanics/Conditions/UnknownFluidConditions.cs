using System;
using System.Collections.Generic;
using System.Text;
using Apocalibs.Units.Metadata.Models;

namespace Apocalibs.Units.Quantities.FluidMechanics
{
    internal sealed class UnknownFluidConditions : FluidConditions
    {
        public override Temperature Temperature { get; }
        public override Pressure Pressure { get; }
        public override string FormatUnitAbbreviation(string abbreviation, UnitMetadataFlags definition, string format = null)
        {
            return abbreviation;
        }

        public override string FormatUnitName(string name, UnitMetadataFlags definition, string format = null)
        {
            return name;
        }

    }
}
