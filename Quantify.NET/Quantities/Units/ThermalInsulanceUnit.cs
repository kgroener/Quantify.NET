using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Thermal insulance is the temperature difference required to drive one unit of heat flux.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record ThermalInsulanceUnit : ICompositeUnit<LengthUnit, TemperatureDifferenceUnit, PowerUnit>
    {
        /// <inheritdoc />
        public static ThermalInsulanceUnit SIBaseUnit { get; } = CreateFrom(LengthUnit.Meter, TemperatureDifferenceUnit.Kelvin, PowerUnit.Watt);

        /// <inheritdoc />
        public static ThermalInsulanceUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: -1, time: 3, temperature: 1);

        /// <summary>
        /// Creates a new thermal insulance unit from the given length (interpreted as length squared), temperature difference and power units.
        /// </summary>
        public static ThermalInsulanceUnit CreateFrom(LengthUnit length, TemperatureDifferenceUnit temperature, PowerUnit power)
        {
            var abbreviation = $"{length.Abbreviation}².{temperature.Abbreviation}.{power.Abbreviation}⁻¹";
            return GetOrAdd(
                abbreviation,
                abr => new ThermalInsulanceUnit(
                    abr,
                    $"{length.Name} squared {temperature.Name} per {power.Name}",
                    length.FactorToBase * length.FactorToBase * temperature.FactorToBase / power.FactorToBase,
                    false));
        }

        static ICompositeUnit<IntermediateComposedUnit<LengthUnit, TemperatureDifferenceUnit>, PowerUnit> ICompositeUnit<IntermediateComposedUnit<LengthUnit, TemperatureDifferenceUnit>, PowerUnit>.CreateFrom(
            IntermediateComposedUnit<LengthUnit, TemperatureDifferenceUnit> unit1,
            PowerUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        static ICompositeUnit<LengthUnit, TemperatureDifferenceUnit, PowerUnit> ICompositeUnit<LengthUnit, TemperatureDifferenceUnit, PowerUnit>.CreateFrom(LengthUnit unit1, TemperatureDifferenceUnit unit2, PowerUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out LengthUnit? unit1, [NotNullWhen(true)] out TemperatureDifferenceUnit? unit2, [NotNullWhen(true)] out PowerUnit? unit3)
        {
            return TryGetComponents<LengthUnit, TemperatureDifferenceUnit, PowerUnit>(out unit1, out unit2, out unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<LengthUnit, TemperatureDifferenceUnit>? unit1, [NotNullWhen(true)] out PowerUnit? unit2)
        {
            if (TryGetComponents<LengthUnit, TemperatureDifferenceUnit, PowerUnit>(out var unit11, out var unit12, out unit2))
            {
                unit1 = (IntermediateComposedUnit<LengthUnit, TemperatureDifferenceUnit>?)IntermediateComposedUnit<LengthUnit, TemperatureDifferenceUnit>.CreateFrom(unit11, unit12)!;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }
    }
}
