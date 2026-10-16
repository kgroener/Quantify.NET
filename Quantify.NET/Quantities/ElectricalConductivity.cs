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
    /// The electrical conductance of an object is a measure of its ability to conduct an electric current per unit of length.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricalConductivity : IQuantity<ElectricalConductivity, double, ElectricalConductivityUnit>,
        IMultiplyOperators<ElectricalConductivity, Length, ElectricalConductance>
    {
        /// <summary>
        /// Multiplies the electrical conductivity by length resulting in electrical conductance
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricalConductance operator *(ElectricalConductivity left, Length right)
        {
            if (left.Unit.TryGetComponents(out ElectricalConductanceUnit? electricalConductance, out LengthUnit? length))
            {
                right = right.ConvertTo(length);
                return ElectricalConductance.Of(left.Value * right.Value, electricalConductance);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricalConductance.Of(leftBase.Value * rightBase.Value, ElectricalConductanceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a length by an electrical conductivity resulting in electrical conductance (m * S/m = S).
        /// </summary>
        public static ElectricalConductance operator *(Length left, ElectricalConductivity right)
        {
            if (((ICompositeUnit<ElectricalConductanceUnit, LengthUnit>)right.Unit).TryGetComponents(out ElectricalConductanceUnit? resultUnit, out LengthUnit? leftUnit))
            {
                return ElectricalConductance.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return ElectricalConductance.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricalConductanceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electrical conductance by an electrical conductivity resulting in length (S / (S/m) = m).
        /// </summary>
        public static Length operator /(ElectricalConductance left, ElectricalConductivity right)
        {
            return Length.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, LengthUnit.BaseUnit);
        }
    }

    /// <summary>
    /// The electrical conductance of an object is a measure of its ability to conduct an electric current per unit of length.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricalConductivity<TValue> : IQuantity<ElectricalConductivity<TValue>, TValue, ElectricalConductivityUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Multiplies the electrical conductivity by length resulting in electrical conductance
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricalConductance<TValue> operator *(ElectricalConductivity<TValue> left, Length<TValue> right)
        {
            if (left.Unit.TryGetComponents(out ElectricalConductanceUnit? electricalConductance, out LengthUnit? length))
            {
                right = right.ConvertTo(length);
                return ElectricalConductance<TValue>.Of(left.Value * right.Value, electricalConductance);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricalConductance<TValue>.Of(leftBase.Value * rightBase.Value, ElectricalConductanceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a length by an electrical conductivity resulting in electrical conductance (m * S/m = S).
        /// </summary>
        public static ElectricalConductance<TValue> operator *(Length<TValue> left, ElectricalConductivity<TValue> right)
        {
            if (((ICompositeUnit<ElectricalConductanceUnit, LengthUnit>)right.Unit).TryGetComponents(out ElectricalConductanceUnit? resultUnit, out LengthUnit? leftUnit))
            {
                return ElectricalConductance<TValue>.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return ElectricalConductance<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricalConductanceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electrical conductance by an electrical conductivity resulting in length (S / (S/m) = m).
        /// </summary>
        public static Length<TValue> operator /(ElectricalConductance<TValue> left, ElectricalConductivity<TValue> right)
        {
            return Length<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, LengthUnit.BaseUnit);
        }
    }
}
