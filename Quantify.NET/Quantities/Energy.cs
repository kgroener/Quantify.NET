using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    ///    Energy is the capacity to do work, where work is the action of a force through a distance.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Energy : IQuantity<Energy, double, EnergyUnit>
    {
        /// <summary>
        /// Explicitly converts <see cref="Energy"/> to <see cref="Heat"/>.
        /// </summary>
        /// <param name="energy"></param>
        public static explicit operator Heat(Energy energy)
        {
            if (HeatUnit.TryParse(energy.Unit, null, out var heatUnit))
            {
                return new Heat(energy.Value, heatUnit);
            }

            var baseEnergy = energy.ConvertToBaseUnit();

            return new Heat(baseEnergy.Value, HeatUnit.BaseUnit);
        }
    }
}
