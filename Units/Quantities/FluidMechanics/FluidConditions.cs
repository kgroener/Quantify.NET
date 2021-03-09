using Apocalibs.Units.Contracts;
using Apocalibs.Units.Metadata.Models;

namespace Apocalibs.Units.Quantities.FluidMechanics
{
    public abstract class FluidConditions : IUnitFormatExtension
    {
        public abstract Temperature Temperature { get; }
        public abstract Pressure Pressure { get; }
        public abstract string FormatUnit(string unit, UnitMetadataFlags flags, string format);
    }
}
