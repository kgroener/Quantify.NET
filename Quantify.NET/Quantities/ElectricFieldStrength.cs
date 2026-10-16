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
    /// The electric field strength is a measure of the electric force per unit charge.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricFieldStrength : IQuantity<ElectricFieldStrength, double, ElectricFieldStrengthUnit>,
        IMultiplyOperators<ElectricFieldStrength, ElectricCharge, Force>,
        IMultiplyOperators<ElectricFieldStrength, Length, ElectricPotentialDifference>
    {
        /// <summary>
        /// Multiplies the electric field strength by electric charge resulting in force
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Force operator *(ElectricFieldStrength left, ElectricCharge right)
        {
            if (left.Unit.TryGetComponents(out ForceUnit? force, out ElectricChargeUnit? electricCharge))
            {
                right = right.ConvertTo(electricCharge);
                return Force.Of(left.Value * right.Value, force);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Force.Of(leftBase.Value * rightBase.Value, ForceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies the electric field strength by length resulting in electric potential difference
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricPotentialDifference operator *(ElectricFieldStrength left, Length right)
        {
            if (left.Unit.TryGetComponents(out ElectricPotentialDifferenceUnit? electricPotentialDifference, out LengthUnit? length))
            {
                right = right.ConvertTo(length);
                return ElectricPotentialDifference.Of(left.Value * right.Value, electricPotentialDifference);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricPotentialDifference.Of(leftBase.Value * rightBase.Value, ElectricPotentialDifferenceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a length by an electric field strength resulting in electric potential difference (V = d*E).
        /// </summary>
        public static ElectricPotentialDifference operator *(Length left, ElectricFieldStrength right)
        {
            if (((ICompositeUnit<ElectricPotentialDifferenceUnit, LengthUnit>)right.Unit).TryGetComponents(out ElectricPotentialDifferenceUnit? resultUnit, out LengthUnit? leftUnit))
            {
                return ElectricPotentialDifference.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return ElectricPotentialDifference.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricPotentialDifferenceUnit.BaseUnit);
        }
    }

    /// <summary>
    /// The electric field strength is a measure of the electric force per unit charge.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricFieldStrength<TValue> : IQuantity<ElectricFieldStrength<TValue>, TValue, ElectricFieldStrengthUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Multiplies the electric field strength by electric charge resulting in force
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Force<TValue> operator *(ElectricFieldStrength<TValue> left, ElectricCharge<TValue> right)
        {
            if (left.Unit.TryGetComponents(out ForceUnit? force, out ElectricChargeUnit? electricCharge))
            {
                right = right.ConvertTo(electricCharge);
                return Force<TValue>.Of(left.Value * right.Value, force);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Force<TValue>.Of(leftBase.Value * rightBase.Value, ForceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies the electric field strength by length resulting in electric potential difference
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricPotentialDifference<TValue> operator *(ElectricFieldStrength<TValue> left, Length<TValue> right)
        {
            if (left.Unit.TryGetComponents(out ElectricPotentialDifferenceUnit? electricPotentialDifference, out LengthUnit? length))
            {
                right = right.ConvertTo(length);
                return ElectricPotentialDifference<TValue>.Of(left.Value * right.Value, electricPotentialDifference);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricPotentialDifference<TValue>.Of(leftBase.Value * rightBase.Value, ElectricPotentialDifferenceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a length by an electric field strength resulting in electric potential difference (V = d*E).
        /// </summary>
        public static ElectricPotentialDifference<TValue> operator *(Length<TValue> left, ElectricFieldStrength<TValue> right)
        {
            if (((ICompositeUnit<ElectricPotentialDifferenceUnit, LengthUnit>)right.Unit).TryGetComponents(out ElectricPotentialDifferenceUnit? resultUnit, out LengthUnit? leftUnit))
            {
                return ElectricPotentialDifference<TValue>.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return ElectricPotentialDifference<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricPotentialDifferenceUnit.BaseUnit);
        }
    }
}
