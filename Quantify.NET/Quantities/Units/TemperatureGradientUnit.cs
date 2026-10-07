using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Temperature gradient is the change of temperature per unit of length.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record TemperatureGradientUnit : ICompositeUnit<TemperatureDifferenceUnit, LengthUnit>
    {
        /// <inheritdoc />
        public static TemperatureGradientUnit SIBaseUnit { get; } = CreateFrom(TemperatureDifferenceUnit.Kelvin, LengthUnit.Meter);

        /// <inheritdoc />
        public static TemperatureGradientUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: -1, temperature: 1);

        /// <summary>
        /// Creates a new temperature gradient unit from the given temperature difference and length units.
        /// </summary>
        public static TemperatureGradientUnit CreateFrom(TemperatureDifferenceUnit temperature, LengthUnit length)
        {
            var abbreviation = $"{temperature.Abbreviation}.{length.Abbreviation}⁻¹";
            return GetOrAdd(
                abbreviation,
                abr => new TemperatureGradientUnit(
                    abr,
                    $"{temperature.Name} per {length.Name}",
                    temperature.FactorToBase / length.FactorToBase,
                    false));
        }

        static ICompositeUnit<TemperatureDifferenceUnit, LengthUnit> ICompositeUnit<TemperatureDifferenceUnit, LengthUnit>.CreateFrom(TemperatureDifferenceUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out TemperatureDifferenceUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<TemperatureDifferenceUnit, LengthUnit>(out unit1, out unit2);
        }
    }
}
