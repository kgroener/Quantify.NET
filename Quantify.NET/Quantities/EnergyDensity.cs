using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Energy density is the amount of energy stored in a given system or region of space per unit volume.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct EnergyDensity : IQuantity<EnergyDensity, double, EnergyDensityUnit>,
        IMultiplyOperators<EnergyDensity, Volume, Energy>
    {

        /// <summary>
        /// Multiplies an energy density by a volume resulting in energy (J/m^3 * m^3 = J).
        /// </summary>
        public static Energy operator *(EnergyDensity left, Volume right)
        {
            if (((ICompositeUnit<EnergyUnit, VolumeUnit>)left.Unit).TryGetComponents(out EnergyUnit? resultUnit, out VolumeUnit? rightUnit))
            {
                return Energy.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Energy.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a volume by an energy density resulting in energy (m^3 * J/m^3 = J).
        /// </summary>
        public static Energy operator *(Volume left, EnergyDensity right)
        {
            if (((ICompositeUnit<EnergyUnit, VolumeUnit>)right.Unit).TryGetComponents(out EnergyUnit? resultUnit, out VolumeUnit? leftUnit))
            {
                return Energy.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Energy.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Energy density is the amount of energy stored in a given system or region of space per unit volume.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct EnergyDensity<TValue> : IQuantity<EnergyDensity<TValue>, TValue, EnergyDensityUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies an energy density by a volume resulting in energy (J/m^3 * m^3 = J).
        /// </summary>
        public static Energy<TValue> operator *(EnergyDensity<TValue> left, Volume<TValue> right)
        {
            if (((ICompositeUnit<EnergyUnit, VolumeUnit>)left.Unit).TryGetComponents(out EnergyUnit? resultUnit, out VolumeUnit? rightUnit))
            {
                return Energy<TValue>.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Energy<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a volume by an energy density resulting in energy (m^3 * J/m^3 = J).
        /// </summary>
        public static Energy<TValue> operator *(Volume<TValue> left, EnergyDensity<TValue> right)
        {
            if (((ICompositeUnit<EnergyUnit, VolumeUnit>)right.Unit).TryGetComponents(out EnergyUnit? resultUnit, out VolumeUnit? leftUnit))
            {
                return Energy<TValue>.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Energy<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }
    }
}
