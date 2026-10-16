using Quantify.NET.Quantities.Base;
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
        IMultiplyOperators<AreaDensity, Area, Mass>,
        IDivisionOperators<AreaDensity, Length, Density>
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

                return Mass.Of(left.Value * right.Value, mass);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Mass.Of(leftBase.Value * rightBase.Value, MassUnit.SIBaseUnit);
        }

        /// <summary>
        /// Divides an area density by a length to get a density.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Density operator /(AreaDensity left, Length right)
        {
            if (left.Unit.TryGetComponents(out MassUnit? mass, out LengthUnit? leftLength))
            {
                right = right.ConvertTo(leftLength);

                return Density.Of(left.Value / right.Value, DensityUnit.CreateFrom(mass, leftLength).Simplify());
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Density.Of(leftBase.Value / rightBase.Value, DensityUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an area by an area density to get the mass (m = rhoA * A).
        /// </summary>
        public static Mass operator *(Area left, AreaDensity right) => right * left;

        /// <summary>
        /// Divides an area density by a density to get the thickness (l = rhoA / rho).
        /// </summary>
        public static Length operator /(AreaDensity left, Density right)
        {
            var length = Length.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, LengthUnit.SIBaseUnit);
            if (left.Unit.TryGetComponents(out MassUnit? _, out LengthUnit? leftLength))
            {
                return length.ConvertTo(leftLength);
            }

            return length;
        }
    }

    /// <summary>
    /// Area density is the mass per unit area.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct AreaDensity<TValue> :
        IQuantity<AreaDensity<TValue>, TValue, AreaDensityUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Multiplies an area density by an area to get the mass.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Mass<TValue> operator *(AreaDensity<TValue> left, Area<TValue> right)
        {
            if (left.Unit.TryGetComponents(out MassUnit? mass, out AreaUnit? leftArea))
            {
                right = right.ConvertTo(leftArea);

                return Mass<TValue>.Of(left.Value * right.Value, mass);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Mass<TValue>.Of(leftBase.Value * rightBase.Value, MassUnit.SIBaseUnit);
        }

        /// <summary>
        /// Divides an area density by a length to get a density.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Density<TValue> operator /(AreaDensity<TValue> left, Length<TValue> right)
        {
            if (left.Unit.TryGetComponents(out MassUnit? mass, out LengthUnit? leftLength))
            {
                right = right.ConvertTo(leftLength);

                return Density<TValue>.Of(left.Value / right.Value, DensityUnit.CreateFrom(mass, leftLength).Simplify());
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Density<TValue>.Of(leftBase.Value / rightBase.Value, DensityUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an area by an area density to get the mass (m = rhoA * A).
        /// </summary>
        public static Mass<TValue> operator *(Area<TValue> left, AreaDensity<TValue> right) => right * left;

        /// <summary>
        /// Divides an area density by a density to get the thickness (l = rhoA / rho).
        /// </summary>
        public static Length<TValue> operator /(AreaDensity<TValue> left, Density<TValue> right)
        {
            var length = Length<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, LengthUnit.SIBaseUnit);
            if (left.Unit.TryGetComponents(out MassUnit? _, out LengthUnit? leftLength))
            {
                return length.ConvertTo(leftLength);
            }

            return length;
        }
    }
}
