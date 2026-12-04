using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    ///     Electric charge is a physical property of matter that causes it to experience a force when placed in an
    ///     electromagnetic field.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricCharge : IQuantity<ElectricCharge, double, ElectricChargeUnit>,
        IDivisionOperators<ElectricCharge, Area, ElectricDisplacementField>,
        IDivisionOperators<ElectricCharge, Volume, ElectricChargeDensity>,
        IMultiplyOperators<ElectricCharge, Length, ElectricDipoleMoment>,
        IMultiplyOperators<ElectricCharge, ElectricFieldStrength, Force>,
        IDivisionOperators<ElectricCharge, Capacitance, ElectricPotential>,
        IDivisionOperators<ElectricCharge, ElectricPotentialDifference, Capacitance>,
        IMultiplyOperators<ElectricCharge, ElectricPotentialDifference, Energy>,
                                                    IDivisionOperators<ElectricCharge, Time, ElectricCurrent>,
                                                    IDivisionOperators<ElectricCharge, ElectricCurrent, Time>
    {
        /// <summary>
        ///     Divides the electric charge by time resulting in an electric current
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricCurrent operator /(ElectricCharge left, Time right)
        {
            if (left.Unit.TryGetComponents(out var electricCurrent, out var time))
            {
                right = right.ConvertTo(time);

                return ElectricCurrent.Of(left.Value / right.Value, electricCurrent);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricCurrent.Of(leftBase.Value / rightBase.Value, ElectricCurrentUnit.BaseUnit);
        }

        /// <summary>
        ///     Divides the electric charge by an electric current resulting in a time
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Time operator /(ElectricCharge left, ElectricCurrent right)
        {
            if (left.Unit.TryGetComponents(out var electricCurrent, out var time))
            {
                right = right.ConvertTo(electricCurrent);

                return Time.Of(left.Value / right.Value, time);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Time.Of(leftBase.Value / rightBase.Value, TimeUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electric charge by an electric potential difference resulting in energy (W = Q*V).
        /// </summary>
        public static Energy operator *(ElectricCharge left, ElectricPotentialDifference right)
        {
            if (((ICompositeUnit<EnergyUnit, ElectricChargeUnit>)right.Unit).TryGetComponents(out EnergyUnit? resultUnit, out ElectricChargeUnit? leftUnit))
            {
                return Energy.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Energy.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electric potential difference by an electric charge resulting in energy (W = V*Q).
        /// </summary>
        public static Energy operator *(ElectricPotentialDifference left, ElectricCharge right)
        {
            if (((ICompositeUnit<EnergyUnit, ElectricChargeUnit>)left.Unit).TryGetComponents(out EnergyUnit? resultUnit, out ElectricChargeUnit? rightUnit))
            {
                return Energy.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Energy.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric charge by an electric potential difference resulting in capacitance (C = Q/V).
        /// </summary>
        public static Capacitance operator /(ElectricCharge left, ElectricPotentialDifference right)
        {
            return Capacitance.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, CapacitanceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric charge by a capacitance resulting in electric potential (V = Q/C).
        /// </summary>
        public static ElectricPotential operator /(ElectricCharge left, Capacitance right)
        {
            return ElectricPotential.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricPotentialUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by an electric charge resulting in electric potential difference (V = W/Q).
        /// </summary>
        public static ElectricPotentialDifference operator /(Energy left, ElectricCharge right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return ElectricPotentialDifference.Of(left.Value / right.Value, ElectricPotentialDifferenceUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return ElectricPotentialDifference.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricPotentialDifferenceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electric charge by an electric field strength resulting in force (F = q*E).
        /// </summary>
        public static Force operator *(ElectricCharge left, ElectricFieldStrength right)
        {
            if (((ICompositeUnit<ForceUnit, ElectricChargeUnit>)right.Unit).TryGetComponents(out ForceUnit? resultUnit, out ElectricChargeUnit? leftUnit))
            {
                return Force.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Force.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ForceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electric charge by a length resulting in electric dipole moment (p = q*d).
        /// </summary>
        public static ElectricDipoleMoment operator *(ElectricCharge left, Length right)
        {
            return ElectricDipoleMoment.Of(left.Value * right.Value, ElectricDipoleMomentUnit.CreateFrom(left.Unit, right.Unit).Simplify());
        }

        /// <summary>
        /// Multiplies a length by an electric charge resulting in electric dipole moment (p = d*q).
        /// </summary>
        public static ElectricDipoleMoment operator *(Length left, ElectricCharge right)
        {
            return ElectricDipoleMoment.Of(left.Value * right.Value, ElectricDipoleMomentUnit.CreateFrom(right.Unit, left.Unit).Simplify());
        }

        /// <summary>
        /// Divides an electric charge by a volume resulting in electric charge density (rho = Q/V).
        /// </summary>
        public static ElectricChargeDensity operator /(ElectricCharge left, Volume right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return ElectricChargeDensity.Of(left.Value / right.Value, ElectricChargeDensityUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return ElectricChargeDensity.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricChargeDensityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric charge by an area resulting in electric displacement field (D = Q/A).
        /// </summary>
        public static ElectricDisplacementField operator /(ElectricCharge left, Area right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return ElectricDisplacementField.Of(left.Value / right.Value, ElectricDisplacementFieldUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return ElectricDisplacementField.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricDisplacementFieldUnit.BaseUnit);
        }
    }

    /// <summary>
    ///     Electric charge is a physical property of matter that causes it to experience a force when placed in an
    ///     electromagnetic field.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricCharge<TValue> : IQuantity<ElectricCharge<TValue>, TValue, ElectricChargeUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        ///     Divides the electric charge by time resulting in an electric current
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricCurrent<TValue> operator /(ElectricCharge<TValue> left, Time<TValue> right)
        {
            if (left.Unit.TryGetComponents(out var electricCurrent, out var time))
            {
                right = right.ConvertTo(time);

                return ElectricCurrent<TValue>.Of(left.Value / right.Value, electricCurrent);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricCurrent<TValue>.Of(leftBase.Value / rightBase.Value, ElectricCurrentUnit.BaseUnit);
        }

        /// <summary>
        ///     Divides the electric charge by an electric current resulting in a time
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Time<TValue> operator /(ElectricCharge<TValue> left, ElectricCurrent<TValue> right)
        {
            if (left.Unit.TryGetComponents(out var electricCurrent, out var time))
            {
                right = right.ConvertTo(electricCurrent);

                return Time<TValue>.Of(left.Value / right.Value, time);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Time<TValue>.Of(leftBase.Value / rightBase.Value, TimeUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electric charge by an electric potential difference resulting in energy (W = Q*V).
        /// </summary>
        public static Energy<TValue> operator *(ElectricCharge<TValue> left, ElectricPotentialDifference<TValue> right)
        {
            if (((ICompositeUnit<EnergyUnit, ElectricChargeUnit>)right.Unit).TryGetComponents(out EnergyUnit? resultUnit, out ElectricChargeUnit? leftUnit))
            {
                return Energy<TValue>.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Energy<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electric potential difference by an electric charge resulting in energy (W = V*Q).
        /// </summary>
        public static Energy<TValue> operator *(ElectricPotentialDifference<TValue> left, ElectricCharge<TValue> right)
        {
            if (((ICompositeUnit<EnergyUnit, ElectricChargeUnit>)left.Unit).TryGetComponents(out EnergyUnit? resultUnit, out ElectricChargeUnit? rightUnit))
            {
                return Energy<TValue>.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Energy<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric charge by an electric potential difference resulting in capacitance (C = Q/V).
        /// </summary>
        public static Capacitance<TValue> operator /(ElectricCharge<TValue> left, ElectricPotentialDifference<TValue> right)
        {
            return Capacitance<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, CapacitanceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric charge by a capacitance resulting in electric potential (V = Q/C).
        /// </summary>
        public static ElectricPotential<TValue> operator /(ElectricCharge<TValue> left, Capacitance<TValue> right)
        {
            return ElectricPotential<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricPotentialUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by an electric charge resulting in electric potential difference (V = W/Q).
        /// </summary>
        public static ElectricPotentialDifference<TValue> operator /(Energy<TValue> left, ElectricCharge<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return ElectricPotentialDifference<TValue>.Of(left.Value / right.Value, ElectricPotentialDifferenceUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return ElectricPotentialDifference<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricPotentialDifferenceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electric charge by an electric field strength resulting in force (F = q*E).
        /// </summary>
        public static Force<TValue> operator *(ElectricCharge<TValue> left, ElectricFieldStrength<TValue> right)
        {
            if (((ICompositeUnit<ForceUnit, ElectricChargeUnit>)right.Unit).TryGetComponents(out ForceUnit? resultUnit, out ElectricChargeUnit? leftUnit))
            {
                return Force<TValue>.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Force<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ForceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electric charge by a length resulting in electric dipole moment (p = q*d).
        /// </summary>
        public static ElectricDipoleMoment<TValue> operator *(ElectricCharge<TValue> left, Length<TValue> right)
        {
            return ElectricDipoleMoment<TValue>.Of(left.Value * right.Value, ElectricDipoleMomentUnit.CreateFrom(left.Unit, right.Unit).Simplify());
        }

        /// <summary>
        /// Multiplies a length by an electric charge resulting in electric dipole moment (p = d*q).
        /// </summary>
        public static ElectricDipoleMoment<TValue> operator *(Length<TValue> left, ElectricCharge<TValue> right)
        {
            return ElectricDipoleMoment<TValue>.Of(left.Value * right.Value, ElectricDipoleMomentUnit.CreateFrom(right.Unit, left.Unit).Simplify());
        }

        /// <summary>
        /// Divides an electric charge by a volume resulting in electric charge density (rho = Q/V).
        /// </summary>
        public static ElectricChargeDensity<TValue> operator /(ElectricCharge<TValue> left, Volume<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return ElectricChargeDensity<TValue>.Of(left.Value / right.Value, ElectricChargeDensityUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return ElectricChargeDensity<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricChargeDensityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric charge by an area resulting in electric displacement field (D = Q/A).
        /// </summary>
        public static ElectricDisplacementField<TValue> operator /(ElectricCharge<TValue> left, Area<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return ElectricDisplacementField<TValue>.Of(left.Value / right.Value, ElectricDisplacementFieldUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return ElectricDisplacementField<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricDisplacementFieldUnit.BaseUnit);
        }
    }
}
