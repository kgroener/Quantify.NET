using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Density is a measure of the amount of mass in a given volume.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Density : IQuantity<Density, double, DensityUnit>,
        IMultiplyOperators<Density, Volume, Mass>,
        IMultiplyOperators<Density, Length, AreaDensity>
    {
        /// <summary>
        /// Multiplies the density by a volume to get a mass.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Mass operator *(Density left, Volume right)
        {
            if (left.Unit.TryGetComponents(out MassUnit? massUnit, out VolumeUnit? volumeUnit))
            {
                right = right.ConvertTo(volumeUnit);

                return Mass.Of(left.Value * right.Value, massUnit);
            }

            var baseLeft = left.ConvertToBaseUnit();
            var baseRight = right.ConvertToBaseUnit();

            return Mass.Of(baseLeft.Value * baseRight.Value, MassUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies the density by a length to get an area density.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static AreaDensity operator *(Density left, Length right)
        {
            if (left.Unit.TryGetComponents(out MassUnit? massUnit, out LengthUnit? lengthUnit))
            {
                right = right.ConvertTo(lengthUnit);

                return AreaDensity.Of(left.Value * right.Value, AreaDensityUnit.CreateFrom(massUnit, lengthUnit));
            }

            var baseLeft = left.ConvertToBaseUnit();
            var baseRight = right.ConvertToBaseUnit();

            return AreaDensity.Of(baseLeft.Value * baseRight.Value, AreaDensityUnit.BaseUnit);
        }
    }
}
