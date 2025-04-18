using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents the quantity of mass, a measure of resistance to acceleration. The SI unit is the kilogram (kg).
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Mass :
        IQuantity<Mass, double, MassUnit>,
        IDivisionOperators<Mass, Area, AreaDensity>
    {
        /// <summary>
        /// Divides the mass by an area to get an area density.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static AreaDensity operator /(Mass left, Area right)
        {
            return AreaDensity.Of(left.Value /  right.Value, AreaDensityUnit.CreateFrom(left.Unit, right.Unit));
        }

        /// <summary>
        /// Divides the mass by a volume to get a density.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Density operator /(Mass left, Volume right)
        {
            return Density.Of(left.Value / right.Value, DensityUnit.CreateFrom(left.Unit, right.Unit));
        }
    }
}
