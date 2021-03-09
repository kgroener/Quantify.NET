using Apocalibs.Units.Contracts;
using Apocalibs.Units.Metadata.Models;

namespace Apocalibs.Units.Quantities.FluidMechanics
{
    public abstract class Fluid : IUnitFormatExtension
    {
        public abstract string StructureFormula { get; }
        public abstract string Name { get; }
        public abstract Density Density { get; }
        public virtual string FormatUnit(string unit, UnitMetadataFlags flags, string format)
        {
            bool longFormat = format.StartsWith("L");

            return longFormat ? Name : $"({StructureFormula})";
        }
    }

    public abstract class Fluid<TFluidConditions> : Fluid where TFluidConditions : FluidConditions
    {
        public abstract TFluidConditions FluidConditions { get; }

        public override string FormatUnit(string unit, UnitMetadataFlags flags, string format)
        {
            bool longFormat = format.StartsWith("L");

            return longFormat 
                ? $"{Name} at {FluidConditions.Temperature.ToString(format)} and {FluidConditions.Pressure.ToString(format)}" 
                : $"({StructureFormula} @ {FluidConditions.Temperature.ToString(format)}, {FluidConditions.Pressure.ToString(format)})";
        }

    }
}
