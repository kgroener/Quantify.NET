using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents a volume concentration measurement, typically used to express the ratio of a solute's volume to the
    /// total volume of a solution.
    /// </summary>
    /// <remarks>Volume concentration is commonly used in scientific and engineering contexts to quantify the
    /// proportion of one substance within a mixture. This struct provides type safety and unit support for volume
    /// concentration values.</remarks>
    [GeneratedQuantity]
    public readonly partial struct VolumeConcentration : IQuantity<VolumeConcentration, double, VolumeConcentrationUnit>
    {
    }
}
