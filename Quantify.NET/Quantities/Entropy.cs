using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Entropy is a scientific concept, most commonly associated with states of disorder, randomness, or uncertainty. It is a measure of the amount of energy in a physical system that is not available to do work.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Entropy : IQuantity<Entropy, double, EntropyUnit>,
        IDivisionOperators<Entropy, Mass, SpecificHeatCapacity>,
        IMultiplyOperators<Entropy, Temperature, Energy>
    {

        /// <summary>
        /// Multiplies an entropy by a thermodynamic temperature resulting in energy (Q = S*T).
        /// </summary>
        public static Energy operator *(Entropy left, Temperature right)
        {
            if (((ICompositeUnit<EnergyUnit, TemperatureUnit>)left.Unit).TryGetComponents(out EnergyUnit? resultUnit, out TemperatureUnit? rightUnit))
            {
                return Energy.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Energy.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a thermodynamic temperature by an entropy resulting in energy (Q = T*S).
        /// </summary>
        public static Energy operator *(Temperature left, Entropy right)
        {
            if (((ICompositeUnit<EnergyUnit, TemperatureUnit>)right.Unit).TryGetComponents(out EnergyUnit? resultUnit, out TemperatureUnit? leftUnit))
            {
                return Energy.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Energy.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an entropy (heat capacity) by a mass resulting in specific heat capacity (J/(kg*K)).
        /// </summary>
        public static SpecificHeatCapacity operator /(Entropy left, Mass right)
        {
            return SpecificHeatCapacity.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, SpecificHeatCapacityUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Entropy is a scientific concept, most commonly associated with states of disorder, randomness, or uncertainty. It is a measure of the amount of energy in a physical system that is not available to do work.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Entropy<TValue> : IQuantity<Entropy<TValue>, TValue, EntropyUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies an entropy by a thermodynamic temperature resulting in energy (Q = S*T).
        /// </summary>
        public static Energy<TValue> operator *(Entropy<TValue> left, Temperature<TValue> right)
        {
            if (((ICompositeUnit<EnergyUnit, TemperatureUnit>)left.Unit).TryGetComponents(out EnergyUnit? resultUnit, out TemperatureUnit? rightUnit))
            {
                return Energy<TValue>.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Energy<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a thermodynamic temperature by an entropy resulting in energy (Q = T*S).
        /// </summary>
        public static Energy<TValue> operator *(Temperature<TValue> left, Entropy<TValue> right)
        {
            if (((ICompositeUnit<EnergyUnit, TemperatureUnit>)right.Unit).TryGetComponents(out EnergyUnit? resultUnit, out TemperatureUnit? leftUnit))
            {
                return Energy<TValue>.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Energy<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an entropy (heat capacity) by a mass resulting in specific heat capacity (J/(kg*K)).
        /// </summary>
        public static SpecificHeatCapacity<TValue> operator /(Entropy<TValue> left, Mass<TValue> right)
        {
            return SpecificHeatCapacity<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, SpecificHeatCapacityUnit.BaseUnit);
        }
    }
}
