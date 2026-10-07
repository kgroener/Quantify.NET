using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Thermal resistivity is the reciprocal of thermal conductivity.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record ThermalResistivityUnit : ICompositeUnit<TemperatureDifferenceUnit, LengthUnit, PowerUnit>
    {
        /// <inheritdoc />
        public static ThermalResistivityUnit SIBaseUnit { get; } = CreateFrom(TemperatureDifferenceUnit.Kelvin, LengthUnit.Meter, PowerUnit.Watt);

        /// <inheritdoc />
        public static ThermalResistivityUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: -1, length: -1, time: 3, temperature: 1);

        /// <summary>
        /// Creates a new thermal resistivity unit from the given temperature difference, length and power units.
        /// </summary>
        public static ThermalResistivityUnit CreateFrom(TemperatureDifferenceUnit temperature, LengthUnit length, PowerUnit power)
        {
            var abbreviation = $"{temperature.Abbreviation}.{length.Abbreviation}.{power.Abbreviation}⁻¹";
            return GetOrAdd(
                abbreviation,
                abr => new ThermalResistivityUnit(
                    abr,
                    $"{temperature.Name} {length.Name} per {power.Name}",
                    temperature.FactorToBase * length.FactorToBase / power.FactorToBase,
                    false));
        }

        static ICompositeUnit<IntermediateComposedUnit<TemperatureDifferenceUnit, LengthUnit>, PowerUnit> ICompositeUnit<IntermediateComposedUnit<TemperatureDifferenceUnit, LengthUnit>, PowerUnit>.CreateFrom(
            IntermediateComposedUnit<TemperatureDifferenceUnit, LengthUnit> unit1,
            PowerUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        static ICompositeUnit<TemperatureDifferenceUnit, LengthUnit, PowerUnit> ICompositeUnit<TemperatureDifferenceUnit, LengthUnit, PowerUnit>.CreateFrom(TemperatureDifferenceUnit unit1, LengthUnit unit2, PowerUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out TemperatureDifferenceUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out PowerUnit? unit3)
        {
            return TryGetComponents<TemperatureDifferenceUnit, LengthUnit, PowerUnit>(out unit1, out unit2, out unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<TemperatureDifferenceUnit, LengthUnit>? unit1, [NotNullWhen(true)] out PowerUnit? unit2)
        {
            if (TryGetComponents<TemperatureDifferenceUnit, LengthUnit, PowerUnit>(out var unit11, out var unit12, out unit2))
            {
                unit1 = (IntermediateComposedUnit<TemperatureDifferenceUnit, LengthUnit>?)IntermediateComposedUnit<TemperatureDifferenceUnit, LengthUnit>.CreateFrom(unit11, unit12)!;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }
    }
}
