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
        IMultiplyOperators<Density, Length, AreaDensity>,
        IDivisionOperators<Density, Mass, Volume>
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

                return massUnit.WithValue(left.Value * right.Value);
            }

            var baseLeft = left.ConvertToBaseUnit();
            var baseRight = right.ConvertToBaseUnit();

            return MassUnit.BaseUnit.WithValue(baseLeft.Value * baseRight.Value);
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

                return AreaDensityUnit.CreateFrom(massUnit, lengthUnit).WithValue(left.Value * right.Value);
            }

            var baseLeft = left.ConvertToBaseUnit();
            var baseRight = right.ConvertToBaseUnit();

            return AreaDensityUnit.BaseUnit.WithValue(baseLeft.Value * baseRight.Value);
        }

        /// <summary>
        /// Divides the density by a mass to get a volume.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static Volume operator /(Density left, Mass right)
        {
            if (left.Unit.TryGetComponents(out MassUnit? massUnit, out VolumeUnit? volumeUnit))
            {
                right = right.ConvertTo(massUnit);

                return volumeUnit.WithValue(left.Value / right.Value);
            }

            var baseLeft = left.ConvertToBaseUnit();
            var baseRight = right.ConvertToBaseUnit();

            return VolumeUnit.BaseUnit.WithValue(baseLeft.Value / baseRight.Value);
        }
    }
}
