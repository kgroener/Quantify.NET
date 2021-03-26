using Apocalibs.Units.Contracts;
using Apocalibs.Units.Metadata.Models;
using System;

namespace Apocalibs.Units.Quantities.FluidMechanics
{
    public interface IFluid 
    {
        Fluid<TFluidConditions> AtConditions<TFluidConditions>() where TFluidConditions : FluidConditions, new();

        string StructureFormula { get; }
        string Name { get; }

        Density CalculateDensity(FluidConditions conditions);
    }

    public sealed class Fluid<TFluidConditions> : IUnitFormatExtension
        where TFluidConditions : FluidConditions, new()
    {
        private readonly IFluid _fluid;

        public Fluid(IFluid fluid)
        {
            FluidConditions = new TFluidConditions();
            _fluid = fluid;
            Density = fluid.CalculateDensity(FluidConditions);
        }

        public Density Density { get; }

        public FluidConditions FluidConditions { get; }

        public string FormatUnit(string unit, UnitMetadataFlags flags, string format)
        {
            bool longFormat = format.StartsWith("L");

            return longFormat
                ? $"{Name} at {FluidConditions.Temperature.ToString(format)} and {FluidConditions.Pressure.ToString(format)}"
                : $"({StructureFormula} @ {FluidConditions.Temperature.ToString(format)}, {FluidConditions.Pressure.ToString(format)})";
        }

        public string StructureFormula => _fluid.StructureFormula;
        public string Name => _fluid.Name;
    }
}
