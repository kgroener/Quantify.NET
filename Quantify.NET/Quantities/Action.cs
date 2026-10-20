using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    ///  Action is a scalar quantity that describes how the balance of kinetic versus potential energy of a physical system changes with trajectory
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Action : IQuantity<Action, double, ActionUnit>,
        IDivisionOperators<Action, Time, Energy>,
        IDivisionOperators<Action, Energy, Time>,
        IMultiplyOperators<Action, Frequency, Energy>
    {
        /// <summary>
        /// Divides an action by a time to get the energy (J·s / s = J).
        /// </summary>
        public static Energy operator /(Action left, Time right)
        {
            if (left.Unit.TryGetComponents(out EnergyUnit? energy, out TimeUnit? time))
            {
                return Energy.Of(left.Value / right.ConvertTo(time).Value, energy);
            }

            return Energy.Of(left.Unit.ToSI(left.Value) / right.Unit.ToSI(right.Value), EnergyUnit.Joule);
        }

        /// <summary>
        /// Divides an action by an energy to get the time (J·s / J = s).
        /// </summary>
        public static Time operator /(Action left, Energy right)
        {
            if (left.Unit.TryGetComponents(out EnergyUnit? energy, out TimeUnit? time))
            {
                return Time.Of(left.Value / right.ConvertTo(energy).Value, time);
            }

            return Time.Of(left.Unit.ToSI(left.Value) / right.Unit.ToSI(right.Value), TimeUnit.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies an action by a frequency to get the energy (E = h·f).
        /// </summary>
        public static Energy operator *(Action left, Frequency right)
        {
            if (((ICompositeUnit<EnergyUnit, FrequencyUnit>)left.Unit).TryGetComponents(out EnergyUnit? resultUnit, out FrequencyUnit? rightUnit))
            {
                return Energy.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Energy.Of(left.Unit.ToSI(left.Value) * right.Unit.ToSI(right.Value), EnergyUnit.Joule);
        }

        /// <summary>
        /// Multiplies a frequency by an action to get the energy (E = h·f).
        /// </summary>
        public static Energy operator *(Frequency left, Action right) => right * left;
    }

    /// <summary>
    ///  Action is a scalar quantity that describes how the balance of kinetic versus potential energy of a physical system changes with trajectory
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Action<TValue> : IQuantity<Action<TValue>, TValue, ActionUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Divides an action by a time to get the energy (J·s / s = J).
        /// </summary>
        public static Energy<TValue> operator /(Action<TValue> left, Time<TValue> right)
        {
            if (left.Unit.TryGetComponents(out EnergyUnit? energy, out TimeUnit? time))
            {
                return Energy<TValue>.Of(left.Value / right.ConvertTo(time).Value, energy);
            }

            return Energy<TValue>.Of(left.Unit.ToSI(left.Value) / right.Unit.ToSI(right.Value), EnergyUnit.Joule);
        }

        /// <summary>
        /// Divides an action by an energy to get the time (J·s / J = s).
        /// </summary>
        public static Time<TValue> operator /(Action<TValue> left, Energy<TValue> right)
        {
            if (left.Unit.TryGetComponents(out EnergyUnit? energy, out TimeUnit? time))
            {
                return Time<TValue>.Of(left.Value / right.ConvertTo(energy).Value, time);
            }

            return Time<TValue>.Of(left.Unit.ToSI(left.Value) / right.Unit.ToSI(right.Value), TimeUnit.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies an action by a frequency to get the energy (E = h·f).
        /// </summary>
        public static Energy<TValue> operator *(Action<TValue> left, Frequency<TValue> right)
        {
            if (((ICompositeUnit<EnergyUnit, FrequencyUnit>)left.Unit).TryGetComponents(out EnergyUnit? resultUnit, out FrequencyUnit? rightUnit))
            {
                return Energy<TValue>.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Energy<TValue>.Of(left.Unit.ToSI(left.Value) * right.Unit.ToSI(right.Value), EnergyUnit.Joule);
        }

        /// <summary>
        /// Multiplies a frequency by an action to get the energy (E = h·f).
        /// </summary>
        public static Energy<TValue> operator *(Frequency<TValue> left, Action<TValue> right) => right * left;
    }
}
