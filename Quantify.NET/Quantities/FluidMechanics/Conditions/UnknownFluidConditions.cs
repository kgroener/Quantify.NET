using Quantify.NET.Metadata.Models;

namespace Quantify.NET.Quantities.FluidMechanics.Conditions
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
