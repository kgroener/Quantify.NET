using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    ///    Energy is the capacity to do work, where work is the action of a force through a distance.
    /// </summary>
    [GeneratedQuantity(ParsePriority = 1)]
    public readonly partial struct Energy : IQuantity<Energy, double, EnergyUnit>,
        IDivisionOperators<Energy, Action, Frequency>,
        IDivisionOperators<Energy, Frequency, Action>,
        IMultiplyOperators<Energy, Time, Action>,
        IDivisionOperators<Energy, MolarEnergy, AmountOfSubstance>,
        IDivisionOperators<Energy, AmountOfSubstance, MolarEnergy>,
        IDivisionOperators<Energy, Entropy, Temperature>,
        IDivisionOperators<Energy, Temperature, Entropy>,
        IDivisionOperators<Energy, EnergyDensity, Volume>,
        IDivisionOperators<Energy, Volume, EnergyDensity>,
        IDivisionOperators<Energy, AbsorbedDose, Mass>,
        IDivisionOperators<Energy, Mass, AbsorbedDose>,
        IDivisionOperators<Energy, Force, Length>,
        IDivisionOperators<Energy, Length, Force>,
        IDivisionOperators<Energy, Power, Time>,
        IDivisionOperators<Energy, Time, Power>
    {
        /// <summary>
        /// Explicitly converts <see cref="Energy"/> to <see cref="Heat"/>.
        /// </summary>
        /// <param name="energy"></param>
        public static explicit operator Heat(Energy energy)
        {
            if (HeatUnit.TryParse(energy.Unit, null, out var heatUnit))
            {
                return new Heat(energy.Value, heatUnit);
            }

            var baseEnergy = energy.ConvertToBaseUnit();

            return new Heat(baseEnergy.Value, HeatUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by a time resulting in power (P = W/t).
        /// </summary>
        public static Power operator /(Energy left, Time right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return Power.Of(left.Value / right.Value, PowerUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return Power.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, PowerUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by a power resulting in time (t = W/P).
        /// </summary>
        public static Time operator /(Energy left, Power right)
        {
            return Time.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, TimeUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by a length resulting in force (F = W/s).
        /// </summary>
        public static Force operator /(Energy left, Length right)
        {
            if (((ICompositeUnit<ForceUnit, LengthUnit>)left.Unit).TryGetComponents(out ForceUnit? resultUnit, out LengthUnit? rightUnit))
            {
                return Force.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Force.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ForceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by a force resulting in length (s = W/F).
        /// </summary>
        public static Length operator /(Energy left, Force right)
        {
            if (((ICompositeUnit<ForceUnit, LengthUnit>)left.Unit).TryGetComponents(out ForceUnit? rightUnit, out LengthUnit? resultUnit))
            {
                return Length.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Length.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, LengthUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by a mass resulting in absorbed dose (Gy = J/kg).
        /// </summary>
        public static AbsorbedDose operator /(Energy left, Mass right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return AbsorbedDose.Of(left.Value / right.Value, AbsorbedDoseUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return AbsorbedDose.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AbsorbedDoseUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by an absorbed dose resulting in mass (kg = J/Gy).
        /// </summary>
        public static Mass operator /(Energy left, AbsorbedDose right)
        {
            return Mass.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MassUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by a volume resulting in energy density (J/m^3).
        /// </summary>
        public static EnergyDensity operator /(Energy left, Volume right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return EnergyDensity.Of(left.Value / right.Value, EnergyDensityUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return EnergyDensity.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, EnergyDensityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by an energy density resulting in volume (m^3).
        /// </summary>
        public static Volume operator /(Energy left, EnergyDensity right)
        {
            return Volume.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, VolumeUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by a thermodynamic temperature resulting in entropy (S = Q/T).
        /// </summary>
        public static Entropy operator /(Energy left, Temperature right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return Entropy.Of(left.Value / right.Value, EntropyUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return Entropy.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, EntropyUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by an entropy resulting in thermodynamic temperature (T = Q/S).
        /// </summary>
        public static Temperature operator /(Energy left, Entropy right)
        {
            return Temperature.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, TemperatureUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by an amount of substance resulting in molar energy (J/mol).
        /// </summary>
        public static MolarEnergy operator /(Energy left, AmountOfSubstance right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return MolarEnergy.Of(left.Value / right.Value, MolarEnergyUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return MolarEnergy.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MolarEnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by a molar energy resulting in amount of substance (mol).
        /// </summary>
        public static AmountOfSubstance operator /(Energy left, MolarEnergy right)
        {
            return AmountOfSubstance.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AmountOfSubstanceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an energy by a time resulting in action (J*s).
        /// </summary>
        public static Action operator *(Energy left, Time right)
        {
            return Action.Of(left.Value * right.Value, ActionUnit.CreateFrom(left.Unit, right.Unit).Simplify());
        }

        /// <summary>
        /// Multiplies a time by an energy resulting in action (J*s).
        /// </summary>
        public static Action operator *(Time left, Energy right)
        {
            return Action.Of(left.Value * right.Value, ActionUnit.CreateFrom(right.Unit, left.Unit).Simplify());
        }

        /// <summary>
        /// Divides an energy by a frequency resulting in action (h = E/f).
        /// </summary>
        public static Action operator /(Energy left, Frequency right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return Action.Of(left.Value / right.Value, ActionUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return Action.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ActionUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by an action resulting in frequency (f = E/h).
        /// </summary>
        public static Frequency operator /(Energy left, Action right)
        {
            return Frequency.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, FrequencyUnit.BaseUnit);
        }
    }

    /// <summary>
    ///    Energy is the capacity to do work, where work is the action of a force through a distance.
    /// </summary>
    [GeneratedQuantity(ParsePriority = 1)]
    public readonly partial struct Energy<TValue> : IQuantity<Energy<TValue>, TValue, EnergyUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Explicitly converts <see cref="Energy{TValue}"/> to <see cref="Heat{TValue}"/>.
        /// </summary>
        /// <param name="energy"></param>
        public static explicit operator Heat<TValue>(Energy<TValue> energy)
        {
            if (HeatUnit.TryParse(energy.Unit, null, out var heatUnit))
            {
                return new Heat<TValue>(energy.Value, heatUnit);
            }

            var baseEnergy = energy.ConvertToBaseUnit();

            return new Heat<TValue>(baseEnergy.Value, HeatUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by a time resulting in power (P = W/t).
        /// </summary>
        public static Power<TValue> operator /(Energy<TValue> left, Time<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return Power<TValue>.Of(left.Value / right.Value, PowerUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return Power<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, PowerUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by a power resulting in time (t = W/P).
        /// </summary>
        public static Time<TValue> operator /(Energy<TValue> left, Power<TValue> right)
        {
            return Time<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, TimeUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by a length resulting in force (F = W/s).
        /// </summary>
        public static Force<TValue> operator /(Energy<TValue> left, Length<TValue> right)
        {
            if (((ICompositeUnit<ForceUnit, LengthUnit>)left.Unit).TryGetComponents(out ForceUnit? resultUnit, out LengthUnit? rightUnit))
            {
                return Force<TValue>.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Force<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ForceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by a force resulting in length (s = W/F).
        /// </summary>
        public static Length<TValue> operator /(Energy<TValue> left, Force<TValue> right)
        {
            if (((ICompositeUnit<ForceUnit, LengthUnit>)left.Unit).TryGetComponents(out ForceUnit? rightUnit, out LengthUnit? resultUnit))
            {
                return Length<TValue>.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Length<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, LengthUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by a mass resulting in absorbed dose (Gy = J/kg).
        /// </summary>
        public static AbsorbedDose<TValue> operator /(Energy<TValue> left, Mass<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return AbsorbedDose<TValue>.Of(left.Value / right.Value, AbsorbedDoseUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return AbsorbedDose<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AbsorbedDoseUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by an absorbed dose resulting in mass (kg = J/Gy).
        /// </summary>
        public static Mass<TValue> operator /(Energy<TValue> left, AbsorbedDose<TValue> right)
        {
            return Mass<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MassUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by a volume resulting in energy density (J/m^3).
        /// </summary>
        public static EnergyDensity<TValue> operator /(Energy<TValue> left, Volume<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return EnergyDensity<TValue>.Of(left.Value / right.Value, EnergyDensityUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return EnergyDensity<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, EnergyDensityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by an energy density resulting in volume (m^3).
        /// </summary>
        public static Volume<TValue> operator /(Energy<TValue> left, EnergyDensity<TValue> right)
        {
            return Volume<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, VolumeUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by a thermodynamic temperature resulting in entropy (S = Q/T).
        /// </summary>
        public static Entropy<TValue> operator /(Energy<TValue> left, Temperature<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return Entropy<TValue>.Of(left.Value / right.Value, EntropyUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return Entropy<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, EntropyUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by an entropy resulting in thermodynamic temperature (T = Q/S).
        /// </summary>
        public static Temperature<TValue> operator /(Energy<TValue> left, Entropy<TValue> right)
        {
            return Temperature<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, TemperatureUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by an amount of substance resulting in molar energy (J/mol).
        /// </summary>
        public static MolarEnergy<TValue> operator /(Energy<TValue> left, AmountOfSubstance<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return MolarEnergy<TValue>.Of(left.Value / right.Value, MolarEnergyUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return MolarEnergy<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MolarEnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by a molar energy resulting in amount of substance (mol).
        /// </summary>
        public static AmountOfSubstance<TValue> operator /(Energy<TValue> left, MolarEnergy<TValue> right)
        {
            return AmountOfSubstance<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AmountOfSubstanceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an energy by a time resulting in action (J*s).
        /// </summary>
        public static Action<TValue> operator *(Energy<TValue> left, Time<TValue> right)
        {
            return Action<TValue>.Of(left.Value * right.Value, ActionUnit.CreateFrom(left.Unit, right.Unit).Simplify());
        }

        /// <summary>
        /// Multiplies a time by an energy resulting in action (J*s).
        /// </summary>
        public static Action<TValue> operator *(Time<TValue> left, Energy<TValue> right)
        {
            return Action<TValue>.Of(left.Value * right.Value, ActionUnit.CreateFrom(right.Unit, left.Unit).Simplify());
        }

        /// <summary>
        /// Divides an energy by a frequency resulting in action (h = E/f).
        /// </summary>
        public static Action<TValue> operator /(Energy<TValue> left, Frequency<TValue> right)
        {
            if (right.Unit.TryGetTimeComponent(out var time))
            {
                return Action<TValue>.Of(left.Value / right.Value, ActionUnit.CreateFrom(left.Unit, time).Simplify());
            }

            return Action<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToSIUnit().Value, ActionUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an energy by an action resulting in frequency (f = E/h).
        /// </summary>
        public static Frequency<TValue> operator /(Energy<TValue> left, Action<TValue> right)
        {
            return Frequency<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, FrequencyUnit.BaseUnit);
        }
    }
}
