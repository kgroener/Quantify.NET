using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Thermal resistance is the temperature difference required to drive one unit of heat flow.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record ThermalResistanceUnit : ICompositeUnit<TemperatureDifferenceUnit, PowerUnit>
    {
        /// <inheritdoc />
        public static ThermalResistanceUnit SIBaseUnit { get; } = CreateFrom(TemperatureDifferenceUnit.Kelvin, PowerUnit.Watt);

        /// <inheritdoc />
        public static ThermalResistanceUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(time: 3, length: -2, mass: -1, temperature: 1);

        /// <summary>
        /// Creates a new thermal resistance unit from the given temperature difference and power units.
        /// </summary>
        public static ThermalResistanceUnit CreateFrom(TemperatureDifferenceUnit temperature, PowerUnit power)
        {
            var abbreviation = $"{temperature.Abbreviation}.{power.Abbreviation}⁻¹";
            return GetOrAdd(
                abbreviation,
                abr => new ThermalResistanceUnit(
                    abr,
                    $"{temperature.Name} per {power.Name}",
                    temperature.FactorToBase / power.FactorToBase,
                    false));
        }

        static ICompositeUnit<TemperatureDifferenceUnit, PowerUnit> ICompositeUnit<TemperatureDifferenceUnit, PowerUnit>.CreateFrom(TemperatureDifferenceUnit unit1, PowerUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out TemperatureDifferenceUnit? unit1, [NotNullWhen(true)] out PowerUnit? unit2)
        {
            return TryGetComponents<TemperatureDifferenceUnit, PowerUnit>(out unit1, out unit2);
        }
    }
}
