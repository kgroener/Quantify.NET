using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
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
    /// The electric charge density is a measure of the electric charge per unit volume.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricChargeDensity : IQuantity<ElectricChargeDensity, double, ElectricChargeDensityUnit>,
        IMultiplyOperators<ElectricChargeDensity, Volume, ElectricCharge>
    {
        /// <summary>
        /// Multiplies the electric charge density by volume resulting in electric charge
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricCharge operator *(ElectricChargeDensity left, Volume right)
        {
            if (left.Unit.TryGetComponents(out ElectricChargeUnit? electricCharge, out VolumeUnit? volume))
            {
                right = right.ConvertTo(volume);
                return ElectricCharge.Of(left.Value * right.Value, electricCharge);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricCharge.Of(leftBase.Value * rightBase.Value, ElectricChargeUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a volume by an electric charge density resulting in electric charge (Q = V*rho).
        /// </summary>
        public static ElectricCharge operator *(Volume left, ElectricChargeDensity right)
        {
            if (((ICompositeUnit<ElectricChargeUnit, VolumeUnit>)right.Unit).TryGetComponents(out ElectricChargeUnit? resultUnit, out VolumeUnit? leftUnit))
            {
                return ElectricCharge.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return ElectricCharge.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricChargeUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric charge by an electric charge density resulting in volume (V = Q/rho).
        /// </summary>
        public static Volume operator /(ElectricCharge left, ElectricChargeDensity right)
        {
            return Volume.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, VolumeUnit.BaseUnit);
        }
    }

    /// <summary>
    /// The electric charge density is a measure of the electric charge per unit volume.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricChargeDensity<TValue> : IQuantity<ElectricChargeDensity<TValue>, TValue, ElectricChargeDensityUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Multiplies the electric charge density by volume resulting in electric charge
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricCharge<TValue> operator *(ElectricChargeDensity<TValue> left, Volume<TValue> right)
        {
            if (left.Unit.TryGetComponents(out ElectricChargeUnit? electricCharge, out VolumeUnit? volume))
            {
                right = right.ConvertTo(volume);
                return ElectricCharge<TValue>.Of(left.Value * right.Value, electricCharge);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricCharge<TValue>.Of(leftBase.Value * rightBase.Value, ElectricChargeUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a volume by an electric charge density resulting in electric charge (Q = V*rho).
        /// </summary>
        public static ElectricCharge<TValue> operator *(Volume<TValue> left, ElectricChargeDensity<TValue> right)
        {
            if (((ICompositeUnit<ElectricChargeUnit, VolumeUnit>)right.Unit).TryGetComponents(out ElectricChargeUnit? resultUnit, out VolumeUnit? leftUnit))
            {
                return ElectricCharge<TValue>.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return ElectricCharge<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricChargeUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric charge by an electric charge density resulting in volume (V = Q/rho).
        /// </summary>
        public static Volume<TValue> operator /(ElectricCharge<TValue> left, ElectricChargeDensity<TValue> right)
        {
            return Volume<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, VolumeUnit.BaseUnit);
        }
    }
}
