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
    ///     The electric displacement field, also called electric flux density, is a vector field that appears in Maxwell's equations. It accounts for the electromagnetic effects of polarization and that of an electric field, combining the two in an auxiliary field.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricDisplacementField : IQuantity<ElectricDisplacementField, double, ElectricDisplacementFieldUnit>,
        IDivisionOperators<ElectricDisplacementField, Permittivity, ElectricFieldStrength>,
        IMultiplyOperators<ElectricDisplacementField, Area, ElectricCharge>
    {

        /// <summary>
        /// Multiplies an electric displacement field by an area resulting in electric charge (Q = D*A).
        /// </summary>
        public static ElectricCharge operator *(ElectricDisplacementField left, Area right)
        {
            if (((ICompositeUnit<ElectricChargeUnit, AreaUnit>)left.Unit).TryGetComponents(out ElectricChargeUnit? resultUnit, out AreaUnit? rightUnit))
            {
                return ElectricCharge.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return ElectricCharge.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricChargeUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an area by an electric displacement field resulting in electric charge (Q = A*D).
        /// </summary>
        public static ElectricCharge operator *(Area left, ElectricDisplacementField right)
        {
            if (((ICompositeUnit<ElectricChargeUnit, AreaUnit>)right.Unit).TryGetComponents(out ElectricChargeUnit? resultUnit, out AreaUnit? leftUnit))
            {
                return ElectricCharge.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return ElectricCharge.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricChargeUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric charge by an electric displacement field resulting in area (A = Q/D).
        /// </summary>
        public static Area operator /(ElectricCharge left, ElectricDisplacementField right)
        {
            return Area.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AreaUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric displacement field by a permittivity resulting in electric field strength (E = D/eps).
        /// </summary>
        public static ElectricFieldStrength operator /(ElectricDisplacementField left, Permittivity right)
        {
            return ElectricFieldStrength.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricFieldStrengthUnit.BaseUnit);
        }
    }

    /// <summary>
    ///     The electric displacement field, also called electric flux density, is a vector field that appears in Maxwell's equations. It accounts for the electromagnetic effects of polarization and that of an electric field, combining the two in an auxiliary field.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricDisplacementField<TValue> : IQuantity<ElectricDisplacementField<TValue>, TValue, ElectricDisplacementFieldUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies an electric displacement field by an area resulting in electric charge (Q = D*A).
        /// </summary>
        public static ElectricCharge<TValue> operator *(ElectricDisplacementField<TValue> left, Area<TValue> right)
        {
            if (((ICompositeUnit<ElectricChargeUnit, AreaUnit>)left.Unit).TryGetComponents(out ElectricChargeUnit? resultUnit, out AreaUnit? rightUnit))
            {
                return ElectricCharge<TValue>.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return ElectricCharge<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricChargeUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an area by an electric displacement field resulting in electric charge (Q = A*D).
        /// </summary>
        public static ElectricCharge<TValue> operator *(Area<TValue> left, ElectricDisplacementField<TValue> right)
        {
            if (((ICompositeUnit<ElectricChargeUnit, AreaUnit>)right.Unit).TryGetComponents(out ElectricChargeUnit? resultUnit, out AreaUnit? leftUnit))
            {
                return ElectricCharge<TValue>.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return ElectricCharge<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ElectricChargeUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric charge by an electric displacement field resulting in area (A = Q/D).
        /// </summary>
        public static Area<TValue> operator /(ElectricCharge<TValue> left, ElectricDisplacementField<TValue> right)
        {
            return Area<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AreaUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric displacement field by a permittivity resulting in electric field strength (E = D/eps).
        /// </summary>
        public static ElectricFieldStrength<TValue> operator /(ElectricDisplacementField<TValue> left, Permittivity<TValue> right)
        {
            return ElectricFieldStrength<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricFieldStrengthUnit.BaseUnit);
        }
    }
}
