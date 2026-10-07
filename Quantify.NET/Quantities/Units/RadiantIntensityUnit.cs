using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Radiant intensity is the radiant flux emitted per unit of solid angle.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record RadiantIntensityUnit : ICompositeUnit<PowerUnit, SolidAngleUnit>
    {
        /// <inheritdoc />
        public static RadiantIntensityUnit SIBaseUnit { get; } = CreateFrom(PowerUnit.Watt, SolidAngleUnit.Steradian);

        /// <inheritdoc />
        public static RadiantIntensityUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 2, time: -3, other: -2);

        /// <summary>
        /// Creates a new radiant intensity unit from the given power and solid angle units.
        /// </summary>
        public static RadiantIntensityUnit CreateFrom(PowerUnit power, SolidAngleUnit solidAngle)
        {
            var abbreviation = $"{power.Abbreviation}.{solidAngle.Abbreviation}⁻¹";
            return GetOrAdd(
                abbreviation,
                abr => new RadiantIntensityUnit(
                    abr,
                    $"{power.Name} per {solidAngle.Name}",
                    power.FactorToBase / solidAngle.FactorToBase,
                    false));
        }

        static ICompositeUnit<PowerUnit, SolidAngleUnit> ICompositeUnit<PowerUnit, SolidAngleUnit>.CreateFrom(PowerUnit unit1, SolidAngleUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out PowerUnit? unit1, [NotNullWhen(true)] out SolidAngleUnit? unit2)
        {
            return TryGetComponents<PowerUnit, SolidAngleUnit>(out unit1, out unit2);
        }
    }
}
