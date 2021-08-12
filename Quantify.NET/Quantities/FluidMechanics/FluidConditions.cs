using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Metadata.Models;

namespace Quantify.NET.Quantities.FluidMechanics
{
    public abstract class FluidConditions : IUnitFormatExtension
    {
        public abstract Temperature Temperature { get; }
        public abstract Pressure Pressure { get; }
        public abstract string FormatUnitAbbreviation(string abbreviation, UnitMetadataFlags definition, string format = null);
        public abstract string FormatUnitName(string name, UnitMetadataFlags definition, string format = null);
    }
}
