using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Area density is the mass per unit area.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct AreaDensity :
        IQuantity<AreaDensity, double, AreaDensityUnit>,
        IMultiplyOperators<AreaDensity, Area, Mass>
    {
        /// <summary>
        /// Multiplies an area density by an area to get the mass.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Mass operator *(AreaDensity left, Area right)
        {
            if (left.Unit.TryGetComponents(out MassUnit? mass, out AreaUnit? leftArea))
            {
                right = right.ConvertTo(leftArea);

                return mass.WithValue(left.Value * right.Value);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Mass.Create(leftBase.Value * rightBase.Value, MassUnit.SIBaseUnit);
        }
    }
}
