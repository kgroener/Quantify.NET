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
    /// Electric current density is the electric current per unit area.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricCurrentDensity : IQuantity<ElectricCurrentDensity, double, ElectricCurrentDensityUnit>,
        IMultiplyOperators<ElectricCurrentDensity, Area, ElectricCurrent>
    {


        /// <summary>
        /// Multiplies an electric current density by an area resulting in electric current (I = J*A).
        /// </summary>
        public static ElectricCurrent operator *(ElectricCurrentDensity left, Area right)
        {
            if (((ICompositeUnit<ElectricCurrentUnit, AreaUnit>)left.Unit).TryGetComponents(out ElectricCurrentUnit? resultUnit, out AreaUnit? rightUnit))
            {
                return ElectricCurrent.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return ElectricCurrent.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricCurrentUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an area by an electric current density resulting in electric current (I = A*J).
        /// </summary>
        public static ElectricCurrent operator *(Area left, ElectricCurrentDensity right)
        {
            if (((ICompositeUnit<ElectricCurrentUnit, AreaUnit>)right.Unit).TryGetComponents(out ElectricCurrentUnit? resultUnit, out AreaUnit? leftUnit))
            {
                return ElectricCurrent.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return ElectricCurrent.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricCurrentUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric current by an electric current density resulting in area (A = I/J).
        /// </summary>
        public static Area operator /(ElectricCurrent left, ElectricCurrentDensity right)
        {
            return Area.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AreaUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Electric current density is the electric current per unit area.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricCurrentDensity<TValue> : IQuantity<ElectricCurrentDensity<TValue>, TValue, ElectricCurrentDensityUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {


        /// <summary>
        /// Multiplies an electric current density by an area resulting in electric current (I = J*A).
        /// </summary>
        public static ElectricCurrent<TValue> operator *(ElectricCurrentDensity<TValue> left, Area<TValue> right)
        {
            if (((ICompositeUnit<ElectricCurrentUnit, AreaUnit>)left.Unit).TryGetComponents(out ElectricCurrentUnit? resultUnit, out AreaUnit? rightUnit))
            {
                return ElectricCurrent<TValue>.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return ElectricCurrent<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricCurrentUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an area by an electric current density resulting in electric current (I = A*J).
        /// </summary>
        public static ElectricCurrent<TValue> operator *(Area<TValue> left, ElectricCurrentDensity<TValue> right)
        {
            if (((ICompositeUnit<ElectricCurrentUnit, AreaUnit>)right.Unit).TryGetComponents(out ElectricCurrentUnit? resultUnit, out AreaUnit? leftUnit))
            {
                return ElectricCurrent<TValue>.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return ElectricCurrent<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricCurrentUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric current by an electric current density resulting in area (A = I/J).
        /// </summary>
        public static Area<TValue> operator /(ElectricCurrent<TValue> left, ElectricCurrentDensity<TValue> right)
        {
            return Area<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AreaUnit.BaseUnit);
        }
    }
}
