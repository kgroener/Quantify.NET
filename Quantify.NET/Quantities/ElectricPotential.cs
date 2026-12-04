using Quantify.NET.Quantities.Base;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    ///     Electric potential, not to be confused with <see cref="Voltage" /> or <see cref="ElectricPotentialDifference" />,
    ///     is defined as the amount of energy or work needed per unit of electric charge to move the charge from a reference
    ///     point to a specific point in an electric field.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricPotential : IQuantity<ElectricPotential, double, ElectricPotentialUnit, ElectricPotentialDifference, ElectricPotentialDifferenceUnit>
    {

        /// <summary>
        /// Multiplies an electric potential by an electric charge resulting in (potential) energy (W = V*Q).
        /// </summary>
        public static Energy operator *(ElectricPotential left, ElectricCharge right)
        {
            return Energy.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electric charge by an electric potential resulting in (potential) energy (W = Q*V).
        /// </summary>
        public static Energy operator *(ElectricCharge left, ElectricPotential right)
        {
            return Energy.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric potential by an electrical resistance resulting in electric current (I = V/R).
        /// </summary>
        public static ElectricCurrent operator /(ElectricPotential left, ElectricalResistance right)
        {
            return ElectricCurrent.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricCurrentUnit.BaseUnit);
        }
    }

    /// <summary>
    ///     Electric potential, not to be confused with <see cref="Voltage{TValue}" /> or <see cref="ElectricPotentialDifference{TValue}" />,
    ///     is defined as the amount of energy or work needed per unit of electric charge to move the charge from a reference
    ///     point to a specific point in an electric field.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricPotential<TValue> : IQuantity<ElectricPotential<TValue>, TValue, ElectricPotentialUnit, ElectricPotentialDifference<TValue>, ElectricPotentialDifferenceUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies an electric potential by an electric charge resulting in (potential) energy (W = V*Q).
        /// </summary>
        public static Energy<TValue> operator *(ElectricPotential<TValue> left, ElectricCharge<TValue> right)
        {
            return Energy<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an electric charge by an electric potential resulting in (potential) energy (W = Q*V).
        /// </summary>
        public static Energy<TValue> operator *(ElectricCharge<TValue> left, ElectricPotential<TValue> right)
        {
            return Energy<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric potential by an electrical resistance resulting in electric current (I = V/R).
        /// </summary>
        public static ElectricCurrent<TValue> operator /(ElectricPotential<TValue> left, ElectricalResistance<TValue> right)
        {
            return ElectricCurrent<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricCurrentUnit.BaseUnit);
        }
    }

    /// <summary>
    ///     A difference in <see cref="ElectricPotential" />>
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricPotentialDifference : IQuantity<ElectricPotentialDifference, double, ElectricPotentialDifferenceUnit>,
        IDivisionOperators<ElectricPotentialDifference, ElectricFieldStrength, Length>,
        IDivisionOperators<ElectricPotentialDifference, Length, ElectricFieldStrength>,
        IMultiplyOperators<ElectricPotentialDifference, ElectricCurrent, Power>,
        IDivisionOperators<ElectricPotentialDifference, ElectricCurrent, ElectricalResistance>
    {
        /// <summary>
        ///    Multiplies the electric potential difference by electric current resulting in power
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Power operator *(ElectricPotentialDifference left, ElectricCurrent right)
        {
            return Power.Of(left.Value * right.Value, PowerUnit.CreateFrom(left.Unit, right.Unit).Simplify());
        }

        /// <summary>
        ///   Divides the electric potential difference by electric current resulting in electrical resistance
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricalResistance operator /(ElectricPotentialDifference left, ElectricCurrent right)
        {
            var baseLeft = left.ConvertToBaseUnit();
            var baseRight = right.ConvertToBaseUnit();

            return ElectricalResistance.Of(baseLeft.Value / baseRight.Value, ElectricalResistanceUnit.BaseUnit);
        }

        /// <summary>
        ///     Implicitly converts this quantity to the voltage type
        /// </summary>
        /// <param name="v"></param>
        public static implicit operator Voltage(ElectricPotentialDifference v)
        {
            return Voltage.Of(v.ConvertToBaseUnit().Value, VoltageUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric potential difference by a length resulting in electric field strength (E = V/d).
        /// </summary>
        public static ElectricFieldStrength operator /(ElectricPotentialDifference left, Length right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return ElectricFieldStrength.Of(left.Value / right.Value, ElectricFieldStrengthUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return ElectricFieldStrength.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricFieldStrengthUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric potential difference by an electric field strength resulting in length (d = V/E).
        /// </summary>
        public static Length operator /(ElectricPotentialDifference left, ElectricFieldStrength right)
        {
            return Length.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, LengthUnit.BaseUnit);
        }
    }

    /// <summary>
    ///     A difference in <see cref="ElectricPotential{TValue}" />>
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricPotentialDifference<TValue> : IQuantity<ElectricPotentialDifference<TValue>, TValue, ElectricPotentialDifferenceUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        ///    Multiplies the electric potential difference by electric current resulting in power
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Power<TValue> operator *(ElectricPotentialDifference<TValue> left, ElectricCurrent<TValue> right)
        {
            return Power<TValue>.Of(left.Value * right.Value, PowerUnit.CreateFrom(left.Unit, right.Unit).Simplify());
        }

        /// <summary>
        ///   Divides the electric potential difference by electric current resulting in electrical resistance
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricalResistance<TValue> operator /(ElectricPotentialDifference<TValue> left, ElectricCurrent<TValue> right)
        {
            var baseLeft = left.ConvertToBaseUnit();
            var baseRight = right.ConvertToBaseUnit();

            return ElectricalResistance<TValue>.Of(baseLeft.Value / baseRight.Value, ElectricalResistanceUnit.BaseUnit);
        }

        /// <summary>
        ///     Implicitly converts this quantity to the voltage type
        /// </summary>
        /// <param name="v"></param>
        public static implicit operator Voltage<TValue>(ElectricPotentialDifference<TValue> v)
        {
            return Voltage<TValue>.Of(v.ConvertToBaseUnit().Value, VoltageUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric potential difference by a length resulting in electric field strength (E = V/d).
        /// </summary>
        public static ElectricFieldStrength<TValue> operator /(ElectricPotentialDifference<TValue> left, Length<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return ElectricFieldStrength<TValue>.Of(left.Value / right.Value, ElectricFieldStrengthUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return ElectricFieldStrength<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricFieldStrengthUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric potential difference by an electric field strength resulting in length (d = V/E).
        /// </summary>
        public static Length<TValue> operator /(ElectricPotentialDifference<TValue> left, ElectricFieldStrength<TValue> right)
        {
            return Length<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, LengthUnit.BaseUnit);
        }
    }

    /// <summary>
    ///     Voltage is commonly used to describe an <see cref="ElectricPotentialDifference" />
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Voltage : IQuantity<Voltage, double, VoltageUnit>
    {
        /// <summary>
        ///     Implicitly converts this quantity to the electric potential difference type
        /// </summary>
        /// <param name="v"></param>
        public static implicit operator ElectricPotentialDifference(Voltage v)
        {
            return ElectricPotentialDifference.Of(v.ConvertToBaseUnit().Value, ElectricPotentialDifferenceUnit.BaseUnit);
        }
    }

    /// <summary>
    ///     Voltage is commonly used to describe an <see cref="ElectricPotentialDifference{TValue}" />
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Voltage<TValue> : IQuantity<Voltage<TValue>, TValue, VoltageUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        ///     Implicitly converts this quantity to the electric potential difference type
        /// </summary>
        /// <param name="v"></param>
        public static implicit operator ElectricPotentialDifference<TValue>(Voltage<TValue> v)
        {
            return ElectricPotentialDifference<TValue>.Of(v.ConvertToBaseUnit().Value, ElectricPotentialDifferenceUnit.BaseUnit);
        }
    }
}
