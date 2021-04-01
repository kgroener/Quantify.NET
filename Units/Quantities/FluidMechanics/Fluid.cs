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

        public string StructureFormula => _fluid.StructureFormula;
        public string Name => _fluid.Name;

        public string FormatUnitAbbreviation(string abbreviation, UnitMetadataFlags flags, string format = null)
        {
            return $"{abbreviation} ({StructureFormula} @ {FluidConditions.Temperature.ToString(format ?? "S")}, {FluidConditions.Pressure.ToString(format?? "S")})";
        }

        public string FormatUnitName(string name, UnitMetadataFlags flags, string format = null)
        {
            return $"{name} ({name} @ {FluidConditions.Temperature.ToString(format ?? "L")}, {FluidConditions.Pressure.ToString(format ?? "L")})";
        }
    }
}
