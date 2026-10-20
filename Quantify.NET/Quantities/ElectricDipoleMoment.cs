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
    /// The electric dipole moment is a measure of the separation of positive and negative electrical charges within a system: that is, a measure of the system's overall polarity.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricDipoleMoment : IQuantity<ElectricDipoleMoment, double, ElectricDipoleMomentUnit>,
        IDivisionOperators<ElectricDipoleMoment, ElectricCharge, Length>,
        IDivisionOperators<ElectricDipoleMoment, Length, ElectricCharge>
    {

        /// <summary>
        /// Divides an electric dipole moment by a length resulting in electric charge (q = p/d).
        /// </summary>
        public static ElectricCharge operator /(ElectricDipoleMoment left, Length right)
        {
            if (((ICompositeUnit<ElectricChargeUnit, LengthUnit>)left.Unit).TryGetComponents(out ElectricChargeUnit? resultUnit, out LengthUnit? rightUnit))
            {
                return ElectricCharge.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return ElectricCharge.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricChargeUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric dipole moment by an electric charge resulting in length (d = p/q).
        /// </summary>
        public static Length operator /(ElectricDipoleMoment left, ElectricCharge right)
        {
            if (((ICompositeUnit<ElectricChargeUnit, LengthUnit>)left.Unit).TryGetComponents(out ElectricChargeUnit? rightUnit, out LengthUnit? resultUnit))
            {
                return Length.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Length.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, LengthUnit.BaseUnit);
        }
    }

    /// <summary>
    /// The electric dipole moment is a measure of the separation of positive and negative electrical charges within a system: that is, a measure of the system's overall polarity.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricDipoleMoment<TValue> : IQuantity<ElectricDipoleMoment<TValue>, TValue, ElectricDipoleMomentUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Divides an electric dipole moment by a length resulting in electric charge (q = p/d).
        /// </summary>
        public static ElectricCharge<TValue> operator /(ElectricDipoleMoment<TValue> left, Length<TValue> right)
        {
            if (((ICompositeUnit<ElectricChargeUnit, LengthUnit>)left.Unit).TryGetComponents(out ElectricChargeUnit? resultUnit, out LengthUnit? rightUnit))
            {
                return ElectricCharge<TValue>.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return ElectricCharge<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricChargeUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric dipole moment by an electric charge resulting in length (d = p/q).
        /// </summary>
        public static Length<TValue> operator /(ElectricDipoleMoment<TValue> left, ElectricCharge<TValue> right)
        {
            if (((ICompositeUnit<ElectricChargeUnit, LengthUnit>)left.Unit).TryGetComponents(out ElectricChargeUnit? rightUnit, out LengthUnit? resultUnit))
            {
                return Length<TValue>.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Length<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, LengthUnit.BaseUnit);
        }
    }
}
