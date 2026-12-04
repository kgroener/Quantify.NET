using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents the quantity of amount of substance, the number of particles in a sample. The SI unit is the mole (mol).
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct AmountOfSubstance : IQuantity<AmountOfSubstance, double, AmountOfSubstanceUnit>,
        IDivisionOperators<AmountOfSubstance, Volume, MolarConcentration>,
        IDivisionOperators<AmountOfSubstance, MolarConcentration, Volume>,
        IMultiplyOperators<AmountOfSubstance, MolarEnergy, Energy>
    {
        /// <summary>
        /// Divides an amount of substance by a volume to get the molar concentration (c = n / V).
        /// </summary>
        public static MolarConcentration operator /(AmountOfSubstance left, Volume right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return MolarConcentration.Of(left.Value / right.Value, MolarConcentrationUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return MolarConcentration.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MolarConcentrationUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an amount of substance by a molar concentration to get the volume (V = n / c).
        /// </summary>
        public static Volume operator /(AmountOfSubstance left, MolarConcentration right)
        {
            if (right.Unit.TryGetComponents(out AmountOfSubstanceUnit? amount, out VolumeUnit? volume))
            {
                return Volume.Of(left.ConvertTo(amount).Value / right.Value, volume);
            }

            return Volume.Of(left.Unit.ToSI(left.Value) / right.Unit.ToSI(right.Value), VolumeUnit.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies an amount of substance by a molar energy to get the energy (E = n·Eₘ).
        /// </summary>
        public static Energy operator *(AmountOfSubstance left, MolarEnergy right)
        {
            if (right.Unit.TryGetComponents(out EnergyUnit? energy, out AmountOfSubstanceUnit? amount))
            {
                return Energy.Of(left.ConvertTo(amount).Value * right.Value, energy);
            }

            return Energy.Of(left.Unit.ToSI(left.Value) * right.Unit.ToSI(right.Value), EnergyUnit.Joule);
        }

        /// <summary>
        /// Multiplies a molar energy by an amount of substance to get the energy (E = n·Eₘ).
        /// </summary>
        public static Energy operator *(MolarEnergy left, AmountOfSubstance right) => right * left;
    }

    /// <summary>
    /// Represents the quantity of amount of substance, the number of particles in a sample. The SI unit is the mole (mol).
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct AmountOfSubstance<TValue> : IQuantity<AmountOfSubstance<TValue>, TValue, AmountOfSubstanceUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Divides an amount of substance by a volume to get the molar concentration (c = n / V).
        /// </summary>
        public static MolarConcentration<TValue> operator /(AmountOfSubstance<TValue> left, Volume<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return MolarConcentration<TValue>.Of(left.Value / right.Value, MolarConcentrationUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return MolarConcentration<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MolarConcentrationUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an amount of substance by a molar concentration to get the volume (V = n / c).
        /// </summary>
        public static Volume<TValue> operator /(AmountOfSubstance<TValue> left, MolarConcentration<TValue> right)
        {
            if (right.Unit.TryGetComponents(out AmountOfSubstanceUnit? amount, out VolumeUnit? volume))
            {
                return Volume<TValue>.Of(left.ConvertTo(amount).Value / right.Value, volume);
            }

            return Volume<TValue>.Of(left.Unit.ToSI(left.Value) / right.Unit.ToSI(right.Value), VolumeUnit.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies an amount of substance by a molar energy to get the energy (E = n·Eₘ).
        /// </summary>
        public static Energy<TValue> operator *(AmountOfSubstance<TValue> left, MolarEnergy<TValue> right)
        {
            if (right.Unit.TryGetComponents(out EnergyUnit? energy, out AmountOfSubstanceUnit? amount))
            {
                return Energy<TValue>.Of(left.ConvertTo(amount).Value * right.Value, energy);
            }

            return Energy<TValue>.Of(left.Unit.ToSI(left.Value) * right.Unit.ToSI(right.Value), EnergyUnit.Joule);
        }

        /// <summary>
        /// Multiplies a molar energy by an amount of substance to get the energy (E = n·Eₘ).
        /// </summary>
        public static Energy<TValue> operator *(MolarEnergy<TValue> left, AmountOfSubstance<TValue> right) => right * left;
    }
}
