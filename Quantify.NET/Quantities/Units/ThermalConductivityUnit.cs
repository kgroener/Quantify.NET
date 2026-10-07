using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Thermal conductivity is the ability of a material to conduct heat.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record ThermalConductivityUnit : ICompositeUnit<PowerUnit, LengthUnit, TemperatureDifferenceUnit>
    {
        /// <inheritdoc />
        public static ThermalConductivityUnit SIBaseUnit { get; } = CreateFrom(PowerUnit.Watt, LengthUnit.Meter, TemperatureDifferenceUnit.Kelvin);

        /// <inheritdoc />
        public static ThermalConductivityUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 1, time: -3, temperature: -1);

        /// <summary>
        /// Creates a new thermal conductivity unit from the given power, length and temperature difference units.
        /// </summary>
        public static ThermalConductivityUnit CreateFrom(PowerUnit power, LengthUnit length, TemperatureDifferenceUnit temperature)
        {
            var abbreviation = $"{power.Abbreviation}.{length.Abbreviation}⁻¹.{temperature.Abbreviation}⁻¹";
            return GetOrAdd(
                abbreviation,
                abr => new ThermalConductivityUnit(
                    abr,
                    $"{power.Name} per {length.Name} per {temperature.Name}",
                    power.FactorToBase / (length.FactorToBase * temperature.FactorToBase),
                    false));
        }

        static ICompositeUnit<IntermediateComposedUnit<PowerUnit, LengthUnit>, TemperatureDifferenceUnit> ICompositeUnit<IntermediateComposedUnit<PowerUnit, LengthUnit>, TemperatureDifferenceUnit>.CreateFrom(
            IntermediateComposedUnit<PowerUnit, LengthUnit> unit1,
            TemperatureDifferenceUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        static ICompositeUnit<PowerUnit, LengthUnit, TemperatureDifferenceUnit> ICompositeUnit<PowerUnit, LengthUnit, TemperatureDifferenceUnit>.CreateFrom(PowerUnit unit1, LengthUnit unit2, TemperatureDifferenceUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out PowerUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out TemperatureDifferenceUnit? unit3)
        {
            return TryGetComponents<PowerUnit, LengthUnit, TemperatureDifferenceUnit>(out unit1, out unit2, out unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<PowerUnit, LengthUnit>? unit1, [NotNullWhen(true)] out TemperatureDifferenceUnit? unit2)
        {
            if (TryGetComponents<PowerUnit, LengthUnit, TemperatureDifferenceUnit>(out var unit11, out var unit12, out unit2))
            {
                unit1 = (IntermediateComposedUnit<PowerUnit, LengthUnit>?)IntermediateComposedUnit<PowerUnit, LengthUnit>.CreateFrom(unit11, unit12)!;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }
    }
}
