using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Pressure gradient is the change of pressure per unit of length.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record PressureGradientUnit : ICompositeUnit<PressureUnit, LengthUnit>
    {
        /// <inheritdoc />
        public static PressureGradientUnit SIBaseUnit { get; } = CreateFrom(PressureUnit.Pascal, LengthUnit.Meter);

        /// <inheritdoc />
        public static PressureGradientUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, length: -2, time: -2);

        /// <summary>
        /// Creates a new pressure gradient unit from the given pressure and length units.
        /// </summary>
        public static PressureGradientUnit CreateFrom(PressureUnit pressure, LengthUnit length)
        {
            var abbreviation = $"{pressure.Abbreviation}.{length.Abbreviation}⁻¹";
            return GetOrAdd(
                abbreviation,
                abr => new PressureGradientUnit(
                    abr,
                    $"{pressure.Name} per {length.Name}",
                    pressure.FactorToBase / length.FactorToBase,
                    false));
        }

        static ICompositeUnit<PressureUnit, LengthUnit> ICompositeUnit<PressureUnit, LengthUnit>.CreateFrom(PressureUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out PressureUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<PressureUnit, LengthUnit>(out unit1, out unit2);
        }
    }
}
