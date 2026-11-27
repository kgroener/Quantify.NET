using Quantify.NET.Quantities.Base;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Quantify.NET.Quantities.Units.Base.Contracts;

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

                return AreaDensity.Of(left.Value * right.Value, AreaDensityUnit.CreateFrom(massUnit, lengthUnit).Simplify());
            }

            var baseLeft = left.ConvertToBaseUnit();
            var baseRight = right.ConvertToBaseUnit();

            return AreaDensity.Of(baseLeft.Value * baseRight.Value, AreaDensityUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a volume by a density to get a mass (m = rho * V).
        /// </summary>
        public static Mass operator *(Volume left, Density right) => right * left;

        /// <summary>
        /// Multiplies a length by a density to get an area density.
        /// </summary>
        public static AreaDensity operator *(Length left, Density right) => right * left;

        /// <summary>
        /// Divides a mass by a density to get a volume (V = m / rho).
        /// </summary>
        public static Volume operator /(Mass left, Density right)
        {
            if (right.Unit.TryGetComponents(out MassUnit? massUnit, out VolumeUnit? volumeUnit))
            {
                return Volume.Of(left.ConvertTo(massUnit).Value / right.Value, volumeUnit);
            }

            return Volume.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, VolumeUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Density is a measure of the amount of mass in a given volume.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Density<TValue> : IQuantity<Density<TValue>, TValue, DensityUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Multiplies the density by a volume to get a mass.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Mass<TValue> operator *(Density<TValue> left, Volume<TValue> right)
        {
            if (left.Unit.TryGetComponents(out MassUnit? massUnit, out VolumeUnit? volumeUnit))
            {
                right = right.ConvertTo(volumeUnit);

                return Mass<TValue>.Of(left.Value * right.Value, massUnit);
            }

            var baseLeft = left.ConvertToBaseUnit();
            var baseRight = right.ConvertToBaseUnit();

            return Mass<TValue>.Of(baseLeft.Value * baseRight.Value, MassUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies the density by a length to get an area density.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static AreaDensity<TValue> operator *(Density<TValue> left, Length<TValue> right)
        {
            if (left.Unit.TryGetComponents(out MassUnit? massUnit, out LengthUnit? lengthUnit))
            {
                right = right.ConvertTo(lengthUnit);

                return AreaDensity<TValue>.Of(left.Value * right.Value, AreaDensityUnit.CreateFrom(massUnit, lengthUnit).Simplify());
            }

            var baseLeft = left.ConvertToBaseUnit();
            var baseRight = right.ConvertToBaseUnit();

            return AreaDensity<TValue>.Of(baseLeft.Value * baseRight.Value, AreaDensityUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a volume by a density to get a mass (m = rho * V).
        /// </summary>
        public static Mass<TValue> operator *(Volume<TValue> left, Density<TValue> right) => right * left;

        /// <summary>
        /// Multiplies a length by a density to get an area density.
        /// </summary>
        public static AreaDensity<TValue> operator *(Length<TValue> left, Density<TValue> right) => right * left;

        /// <summary>
        /// Divides a mass by a density to get a volume (V = m / rho).
        /// </summary>
        public static Volume<TValue> operator /(Mass<TValue> left, Density<TValue> right)
        {
            if (right.Unit.TryGetComponents(out MassUnit? massUnit, out VolumeUnit? volumeUnit))
            {
                return Volume<TValue>.Of(left.ConvertTo(massUnit).Value / right.Value, volumeUnit);
            }

            return Volume<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, VolumeUnit.BaseUnit);
        }
    }
}
