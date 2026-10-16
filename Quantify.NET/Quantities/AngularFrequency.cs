using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Angular frequency is the change of an angle per unit of time.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct AngularFrequency : IQuantity<AngularFrequency, double, AngularFrequencyUnit>,
        System.Numerics.IMultiplyOperators<AngularFrequency, Time, Angle>
    {
        /// <summary>
        /// Multiplies an angular frequency by a time to get the angle (θ = ω·t).
        /// </summary>
        public static Angle operator *(AngularFrequency left, Time right)
        {
            if (left.Unit.TryGetComponents(out AngleUnit? angle, out TimeUnit? time))
            {
                return Angle.Of(left.Value * right.ConvertTo(time).Value, angle);
            }

            return Angle.Of(
                left.ConvertTo(AngularFrequencyUnit.SIBaseUnit).Value * right.ConvertTo(TimeUnit.SIBaseUnit).Value,
                AngleUnit.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies a time by an angular frequency to get the angle (θ = ω·t).
        /// </summary>
        public static Angle operator *(Time left, AngularFrequency right) => right * left;

        /// <summary>
        /// Converts the angular frequency to ordinary frequency.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public Frequency ToFrequency()
        {
            if (Unit.TryGetComponents(out AngleUnit? angle, out TimeUnit? time))
            {
                return Frequency.Of((double)(Value / angle.FactorToBase), FrequencyUnit.CreateFrom(time).Simplify());
            }

            if (FrequencyUnit.TryParse(Unit.Abbreviation, null, out var frequencyUnit))
            {
                return Frequency.Of((double)(Value * frequencyUnit.FactorToBase / Unit.FactorToBase), frequencyUnit);
            }

            throw new InvalidOperationException($"Cannot convert {Unit} to Frequency");
        }
    }

    /// <summary>
    /// Angular frequency is the change of an angle per unit of time.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct AngularFrequency<TValue> : IQuantity<AngularFrequency<TValue>, TValue, AngularFrequencyUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Multiplies an angular frequency by a time to get the angle (θ = ω·t).
        /// </summary>
        public static Angle<TValue> operator *(AngularFrequency<TValue> left, Time<TValue> right)
        {
            if (left.Unit.TryGetComponents(out AngleUnit? angle, out TimeUnit? time))
            {
                return Angle<TValue>.Of(left.Value * right.ConvertTo(time).Value, angle);
            }

            return Angle<TValue>.Of(
                left.ConvertTo(AngularFrequencyUnit.SIBaseUnit).Value * right.ConvertTo(TimeUnit.SIBaseUnit).Value,
                AngleUnit.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies a time by an angular frequency to get the angle (θ = ω·t).
        /// </summary>
        public static Angle<TValue> operator *(Time<TValue> left, AngularFrequency<TValue> right) => right * left;

        /// <summary>
        /// Converts the angular frequency to ordinary frequency.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public Frequency<TValue> ToFrequency()
        {
            if (Unit.TryGetComponents(out AngleUnit? angle, out TimeUnit? time))
            {
                return Frequency<TValue>.Of(Value / TValue.CreateChecked(angle.FactorToBase), FrequencyUnit.CreateFrom(time).Simplify());
            }

            if (FrequencyUnit.TryParse(Unit.Abbreviation, null, out var frequencyUnit))
            {
                return Frequency<TValue>.Of(Value * TValue.CreateChecked(frequencyUnit.FactorToBase) / TValue.CreateChecked(Unit.FactorToBase), frequencyUnit);
            }

            throw new InvalidOperationException($"Cannot convert {Unit} to Frequency");
        }
    }
}
