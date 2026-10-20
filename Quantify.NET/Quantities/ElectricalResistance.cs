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

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// The electrical resistance of an object is a measure of its opposition to the flow of electric current.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricalResistance : IQuantity<ElectricalResistance, double, ElectricalResistanceUnit>,
        IMultiplyOperators<ElectricalResistance, Length, ElectricalResistivity>,
        IMultiplyOperators<ElectricalResistance, ElectricCurrent, ElectricPotentialDifference>
    {
        /// <summary>
        /// Multiplies the electrical resistance by electric current resulting in electric potential difference
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricPotentialDifference operator *(ElectricalResistance left, ElectricCurrent right)
        {
            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricPotentialDifference.Of(leftBase.Value * rightBase.Value, ElectricPotentialDifferenceUnit.BaseUnit);
        }

        /// <summary>
        /// Inverses the electrical resistance resulting in electrical conductance
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricalConductance operator /(double left, ElectricalResistance right)
        {
            var baseRight = right.ConvertToBaseUnit(); 
            return ElectricalConductance.Of(left / baseRight.Value, ElectricalConductanceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electric current by an electrical resistance resulting in electric potential difference (V = I*R).
        /// </summary>
        public static ElectricPotentialDifference operator *(ElectricCurrent left, ElectricalResistance right)
        {
            return ElectricPotentialDifference.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricPotentialDifferenceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric potential difference by an electrical resistance resulting in electric current (I = V/R).
        /// </summary>
        public static ElectricCurrent operator /(ElectricPotentialDifference left, ElectricalResistance right)
        {
            return ElectricCurrent.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricCurrentUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electrical resistance by a length resulting in electrical resistivity (ohm*m).
        /// </summary>
        public static ElectricalResistivity operator *(ElectricalResistance left, Length right)
        {
            return ElectricalResistivity.Of(left.Value * right.Value, ElectricalResistivityUnit.CreateFrom(left.Unit, right.Unit).Simplify());
        }

        /// <summary>
        /// Multiplies a length by an electrical resistance resulting in electrical resistivity (ohm*m).
        /// </summary>
        public static ElectricalResistivity operator *(Length left, ElectricalResistance right)
        {
            return ElectricalResistivity.Of(left.Value * right.Value, ElectricalResistivityUnit.CreateFrom(right.Unit, left.Unit).Simplify());
        }
    }

    /// <summary>
    /// The electrical resistance of an object is a measure of its opposition to the flow of electric current.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricalResistance<TValue> : IQuantity<ElectricalResistance<TValue>, TValue, ElectricalResistanceUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Multiplies the electrical resistance by electric current resulting in electric potential difference
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricPotentialDifference<TValue> operator *(ElectricalResistance<TValue> left, ElectricCurrent<TValue> right)
        {
            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricPotentialDifference<TValue>.Of(leftBase.Value * rightBase.Value, ElectricPotentialDifferenceUnit.BaseUnit);
        }

        /// <summary>
        /// Inverses the electrical resistance resulting in electrical conductance
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricalConductance<TValue> operator /(TValue left, ElectricalResistance<TValue> right)
        {
            var baseRight = right.ConvertToBaseUnit(); 
            return ElectricalConductance<TValue>.Of(left / baseRight.Value, ElectricalConductanceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electric current by an electrical resistance resulting in electric potential difference (V = I*R).
        /// </summary>
        public static ElectricPotentialDifference<TValue> operator *(ElectricCurrent<TValue> left, ElectricalResistance<TValue> right)
        {
            return ElectricPotentialDifference<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricPotentialDifferenceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric potential difference by an electrical resistance resulting in electric current (I = V/R).
        /// </summary>
        public static ElectricCurrent<TValue> operator /(ElectricPotentialDifference<TValue> left, ElectricalResistance<TValue> right)
        {
            return ElectricCurrent<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricCurrentUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electrical resistance by a length resulting in electrical resistivity (ohm*m).
        /// </summary>
        public static ElectricalResistivity<TValue> operator *(ElectricalResistance<TValue> left, Length<TValue> right)
        {
            return ElectricalResistivity<TValue>.Of(left.Value * right.Value, ElectricalResistivityUnit.CreateFrom(left.Unit, right.Unit).Simplify());
        }

        /// <summary>
        /// Multiplies a length by an electrical resistance resulting in electrical resistivity (ohm*m).
        /// </summary>
        public static ElectricalResistivity<TValue> operator *(Length<TValue> left, ElectricalResistance<TValue> right)
        {
            return ElectricalResistivity<TValue>.Of(left.Value * right.Value, ElectricalResistivityUnit.CreateFrom(right.Unit, left.Unit).Simplify());
        }
    }
}
