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
    /// The electrical resistivity of an object is a measure of its opposition to the flow of electric current per unit of length.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricalResistivity : IQuantity<ElectricalResistivity, double, ElectricalResistivityUnit>,
        IDivisionOperators<ElectricalResistivity, ElectricalResistance, Length>,
        IDivisionOperators<ElectricalResistivity, Length, ElectricalResistance>
    {
        /// <summary>
        /// Divides the electrical resistivity by electrical resistance resulting in length
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Length operator /(ElectricalResistivity left, ElectricalResistance right)
        {
            if (left.Unit.TryGetComponents(out ElectricalResistanceUnit? electricalResistance, out LengthUnit? length))
            {
                right = right.ConvertTo(electricalResistance);
                return Length.Of(left.Value / right.Value, length);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Length.Of(leftBase.Value / rightBase.Value, LengthUnit.BaseUnit);
        }

        /// <summary>
        /// Divides the electrical resistivity by length resulting in electrical resistance
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricalResistance operator /(ElectricalResistivity left, Length right)
        {
            if (left.Unit.TryGetComponents(out ElectricalResistanceUnit? electricalResistance, out LengthUnit? length))
            {
                right = right.ConvertTo(length);
                return ElectricalResistance.Of(left.Value / right.Value, electricalResistance);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricalResistance.Of(leftBase.Value / rightBase.Value, ElectricalResistanceUnit.BaseUnit);
        }
    }

    /// <summary>
    /// The electrical resistivity of an object is a measure of its opposition to the flow of electric current per unit of length.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricalResistivity<TValue> : IQuantity<ElectricalResistivity<TValue>, TValue, ElectricalResistivityUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Divides the electrical resistivity by electrical resistance resulting in length
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Length<TValue> operator /(ElectricalResistivity<TValue> left, ElectricalResistance<TValue> right)
        {
            if (left.Unit.TryGetComponents(out ElectricalResistanceUnit? electricalResistance, out LengthUnit? length))
            {
                right = right.ConvertTo(electricalResistance);
                return Length<TValue>.Of(left.Value / right.Value, length);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Length<TValue>.Of(leftBase.Value / rightBase.Value, LengthUnit.BaseUnit);
        }

        /// <summary>
        /// Divides the electrical resistivity by length resulting in electrical resistance
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricalResistance<TValue> operator /(ElectricalResistivity<TValue> left, Length<TValue> right)
        {
            if (left.Unit.TryGetComponents(out ElectricalResistanceUnit? electricalResistance, out LengthUnit? length))
            {
                right = right.ConvertTo(length);
                return ElectricalResistance<TValue>.Of(left.Value / right.Value, electricalResistance);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricalResistance<TValue>.Of(leftBase.Value / rightBase.Value, ElectricalResistanceUnit.BaseUnit);
        }
    }
}
