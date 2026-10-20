using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// In radiometry, irradiance is the radiant flux received by a surface per unit area.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Irradiance : IQuantity<Irradiance, double, IrradianceUnit>,
        IMultiplyOperators<Irradiance, Area, Power>
    {

        /// <summary>
        /// Multiplies an irradiance by an area resulting in radiant power (P = E*A).
        /// </summary>
        public static Power operator *(Irradiance left, Area right)
        {
            if (((ICompositeUnit<PowerUnit, AreaUnit>)left.Unit).TryGetComponents(out PowerUnit? resultUnit, out AreaUnit? rightUnit))
            {
                return Power.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Power.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, PowerUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an area by an irradiance resulting in radiant power (P = A*E).
        /// </summary>
        public static Power operator *(Area left, Irradiance right)
        {
            if (((ICompositeUnit<PowerUnit, AreaUnit>)right.Unit).TryGetComponents(out PowerUnit? resultUnit, out AreaUnit? leftUnit))
            {
                return Power.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Power.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, PowerUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a radiant power by an irradiance resulting in area (A = P/E).
        /// </summary>
        public static Area operator /(Power left, Irradiance right)
        {
            return Area.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AreaUnit.BaseUnit);
        }
    }

    /// <summary>
    /// In radiometry, irradiance is the radiant flux received by a surface per unit area.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Irradiance<TValue> : IQuantity<Irradiance<TValue>, TValue, IrradianceUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies an irradiance by an area resulting in radiant power (P = E*A).
        /// </summary>
        public static Power<TValue> operator *(Irradiance<TValue> left, Area<TValue> right)
        {
            if (((ICompositeUnit<PowerUnit, AreaUnit>)left.Unit).TryGetComponents(out PowerUnit? resultUnit, out AreaUnit? rightUnit))
            {
                return Power<TValue>.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Power<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, PowerUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an area by an irradiance resulting in radiant power (P = A*E).
        /// </summary>
        public static Power<TValue> operator *(Area<TValue> left, Irradiance<TValue> right)
        {
            if (((ICompositeUnit<PowerUnit, AreaUnit>)right.Unit).TryGetComponents(out PowerUnit? resultUnit, out AreaUnit? leftUnit))
            {
                return Power<TValue>.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Power<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, PowerUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a radiant power by an irradiance resulting in area (A = P/E).
        /// </summary>
        public static Area<TValue> operator /(Power<TValue> left, Irradiance<TValue> right)
        {
            return Area<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AreaUnit.BaseUnit);
        }
    }
}
