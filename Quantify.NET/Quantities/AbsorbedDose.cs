using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    ///    The absorbed dose is the amount of energy absorbed per unit mass.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct AbsorbedDose : IQuantity<AbsorbedDose, double, AbsorbedDoseUnit>,
        IDivisionOperators<AbsorbedDose, Time, AbsorbedDoseRate>,
        IDivisionOperators<AbsorbedDose, AbsorbedDoseRate, Time>,
        IMultiplyOperators<AbsorbedDose, Mass, Energy>
    {
        /// <summary>
        /// Multiplies the <see cref="AbsorbedDose"/> by the <see cref="Mass"/> to get the absorbed <see cref="Energy"/>.
        /// </summary>
        public static Energy operator *(AbsorbedDose left, Mass right)
        {
            if (left.Unit.TryGetComponents(out EnergyUnit? energy, out MassUnit? mass))
            {
                return Energy.Of(left.Value * right.ConvertTo(mass).Value, energy);
            }

            return Energy.Of(left.Unit.ToSI(left.Value) * right.Unit.ToSI(right.Value), EnergyUnit.SIBaseUnit).ConvertTo(EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Divides the <see cref="AbsorbedDose"/> by the <see cref="AbsorbedDoseRate"/> to get the <see cref="Time"/>.
        /// </summary>
        public static Time operator /(AbsorbedDose left, AbsorbedDoseRate right)
        {
            if (right.Unit.TryGetComponents(out AbsorbedDoseUnit? dose, out TimeUnit? time))
            {
                return Time.Of(left.ConvertTo(dose).Value / right.Value, time);
            }

            return Time.Of(left.Unit.ToSI(left.Value) / right.Unit.ToSI(right.Value), TimeUnit.SIBaseUnit);
        }

        /// <summary>
        /// Devides the <see cref="AbsorbedDose"/> by the <see cref="Time"/> to get the <see cref="AbsorbedDoseRate"/>.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static AbsorbedDoseRate operator /(AbsorbedDose left, Time right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return AbsorbedDoseRate.Of(left.Value / right.Value, AbsorbedDoseRateUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return AbsorbedDoseRate.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AbsorbedDoseRateUnit.BaseUnit);
        }
    }

    /// <summary>
    ///    The absorbed dose is the amount of energy absorbed per unit mass.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct AbsorbedDose<TValue> : IQuantity<AbsorbedDose<TValue>, TValue, AbsorbedDoseUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Multiplies the <see cref="AbsorbedDose{TValue}"/> by the <see cref="Mass{TValue}"/> to get the absorbed <see cref="Energy{TValue}"/>.
        /// </summary>
        public static Energy<TValue> operator *(AbsorbedDose<TValue> left, Mass<TValue> right)
        {
            if (left.Unit.TryGetComponents(out EnergyUnit? energy, out MassUnit? mass))
            {
                return Energy<TValue>.Of(left.Value * right.ConvertTo(mass).Value, energy);
            }

            return Energy<TValue>.Of(left.Unit.ToSI(left.Value) * right.Unit.ToSI(right.Value), EnergyUnit.SIBaseUnit).ConvertTo(EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Divides the <see cref="AbsorbedDose{TValue}"/> by the <see cref="AbsorbedDoseRate{TValue}"/> to get the <see cref="Time{TValue}"/>.
        /// </summary>
        public static Time<TValue> operator /(AbsorbedDose<TValue> left, AbsorbedDoseRate<TValue> right)
        {
            if (right.Unit.TryGetComponents(out AbsorbedDoseUnit? dose, out TimeUnit? time))
            {
                return Time<TValue>.Of(left.ConvertTo(dose).Value / right.Value, time);
            }

            return Time<TValue>.Of(left.Unit.ToSI(left.Value) / right.Unit.ToSI(right.Value), TimeUnit.SIBaseUnit);
        }

        /// <summary>
        /// Devides the <see cref="AbsorbedDose{TValue}"/> by the <see cref="Time{TValue}"/> to get the <see cref="AbsorbedDoseRate{TValue}"/>.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static AbsorbedDoseRate<TValue> operator /(AbsorbedDose<TValue> left, Time<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return AbsorbedDoseRate<TValue>.Of(left.Value / right.Value, AbsorbedDoseRateUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return AbsorbedDoseRate<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AbsorbedDoseRateUnit.BaseUnit);
        }
    }
}
