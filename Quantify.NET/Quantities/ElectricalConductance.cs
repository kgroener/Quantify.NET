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
    /// The electrical conductance of an object is a measure of its ability to conduct an electric current.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricalConductance : IQuantity<ElectricalConductance, double, ElectricalConductanceUnit>,
        IDivisionOperators<ElectricalConductance, Length, ElectricalConductivity>,
        IMultiplyOperators<ElectricalConductance, ElectricPotentialDifference, ElectricCurrent>
    {
        /// <summary>
        /// Divides the electrical conductance by electric current resulting in electric potential difference
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricCurrent operator *(ElectricalConductance left, ElectricPotentialDifference right)
        {
            var baseLeft = left.ConvertToBaseUnit();
            var baseRight = right.ConvertToBaseUnit();

            return ElectricCurrent.Of(baseLeft.Value * baseRight.Value, ElectricCurrentUnit.BaseUnit);
        }

        /// <summary>
        /// Inverses the electrical conductance resulting in electrical resistance
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static ElectricalResistance operator /(double left, ElectricalConductance right)
        {
            var baseRight = right.ConvertToBaseUnit();

            return ElectricalResistance.Of(left / baseRight.Value, ElectricalResistanceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electric potential difference by an electrical conductance resulting in electric current (I = V*G).
        /// </summary>
        public static ElectricCurrent operator *(ElectricPotentialDifference left, ElectricalConductance right)
        {
            return ElectricCurrent.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricCurrentUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric current by an electrical conductance resulting in electric potential difference (V = I/G).
        /// </summary>
        public static ElectricPotentialDifference operator /(ElectricCurrent left, ElectricalConductance right)
        {
            return ElectricPotentialDifference.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricPotentialDifferenceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electrical conductance by a length resulting in electrical conductivity (S/m).
        /// </summary>
        public static ElectricalConductivity operator /(ElectricalConductance left, Length right)
        {
            if (right.Unit.Abbreviation.IndexOf('.') < 0)
            {
                return ElectricalConductivity.Of(left.Value / right.Value, ElectricalConductivityUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return ElectricalConductivity.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricalConductivityUnit.BaseUnit);
        }
    }

    /// <summary>
    /// The electrical conductance of an object is a measure of its ability to conduct an electric current.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricalConductance<TValue> : IQuantity<ElectricalConductance<TValue>, TValue, ElectricalConductanceUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Divides the electrical conductance by electric current resulting in electric potential difference
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricCurrent<TValue> operator *(ElectricalConductance<TValue> left, ElectricPotentialDifference<TValue> right)
        {
            var baseLeft = left.ConvertToBaseUnit();
            var baseRight = right.ConvertToBaseUnit();

            return ElectricCurrent<TValue>.Of(baseLeft.Value * baseRight.Value, ElectricCurrentUnit.BaseUnit);
        }

        /// <summary>
        /// Inverses the electrical conductance resulting in electrical resistance
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static ElectricalResistance<TValue> operator /(TValue left, ElectricalConductance<TValue> right)
        {
            var baseRight = right.ConvertToBaseUnit();

            return ElectricalResistance<TValue>.Of(left / baseRight.Value, ElectricalResistanceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electric potential difference by an electrical conductance resulting in electric current (I = V*G).
        /// </summary>
        public static ElectricCurrent<TValue> operator *(ElectricPotentialDifference<TValue> left, ElectricalConductance<TValue> right)
        {
            return ElectricCurrent<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricCurrentUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric current by an electrical conductance resulting in electric potential difference (V = I/G).
        /// </summary>
        public static ElectricPotentialDifference<TValue> operator /(ElectricCurrent<TValue> left, ElectricalConductance<TValue> right)
        {
            return ElectricPotentialDifference<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricPotentialDifferenceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electrical conductance by a length resulting in electrical conductivity (S/m).
        /// </summary>
        public static ElectricalConductivity<TValue> operator /(ElectricalConductance<TValue> left, Length<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('.') < 0)
            {
                return ElectricalConductivity<TValue>.Of(left.Value / right.Value, ElectricalConductivityUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return ElectricalConductivity<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricalConductivityUnit.BaseUnit);
        }
    }
}
