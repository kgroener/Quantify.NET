using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Pressure gradient is the change of pressure per unit of length.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct PressureGradient : IQuantity<PressureGradient, double, PressureGradientUnit>,
        IMultiplyOperators<PressureGradient, Length, Pressure>
    {

        /// <summary>
        /// Multiplies a pressure gradient by a length resulting in pressure (Pa/m * m = Pa).
        /// </summary>
        public static Pressure operator *(PressureGradient left, Length right)
        {
            if (((ICompositeUnit<PressureUnit, LengthUnit>)left.Unit).TryGetComponents(out PressureUnit? resultUnit, out LengthUnit? rightUnit))
            {
                return Pressure.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Pressure.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, PressureUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a length by a pressure gradient resulting in pressure (m * Pa/m = Pa).
        /// </summary>
        public static Pressure operator *(Length left, PressureGradient right)
        {
            if (((ICompositeUnit<PressureUnit, LengthUnit>)right.Unit).TryGetComponents(out PressureUnit? resultUnit, out LengthUnit? leftUnit))
            {
                return Pressure.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Pressure.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, PressureUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a pressure by a pressure gradient resulting in length (m = Pa / (Pa/m)).
        /// </summary>
        public static Length operator /(Pressure left, PressureGradient right)
        {
            return Length.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, LengthUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Pressure gradient is the change of pressure per unit of length.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct PressureGradient<TValue> : IQuantity<PressureGradient<TValue>, TValue, PressureGradientUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies a pressure gradient by a length resulting in pressure (Pa/m * m = Pa).
        /// </summary>
        public static Pressure<TValue> operator *(PressureGradient<TValue> left, Length<TValue> right)
        {
            if (((ICompositeUnit<PressureUnit, LengthUnit>)left.Unit).TryGetComponents(out PressureUnit? resultUnit, out LengthUnit? rightUnit))
            {
                return Pressure<TValue>.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Pressure<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, PressureUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a length by a pressure gradient resulting in pressure (m * Pa/m = Pa).
        /// </summary>
        public static Pressure<TValue> operator *(Length<TValue> left, PressureGradient<TValue> right)
        {
            if (((ICompositeUnit<PressureUnit, LengthUnit>)right.Unit).TryGetComponents(out PressureUnit? resultUnit, out LengthUnit? leftUnit))
            {
                return Pressure<TValue>.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Pressure<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, PressureUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a pressure by a pressure gradient resulting in length (m = Pa / (Pa/m)).
        /// </summary>
        public static Length<TValue> operator /(Pressure<TValue> left, PressureGradient<TValue> right)
        {
            return Length<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, LengthUnit.BaseUnit);
        }
    }
}
