using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Optical power is the degree to which a lens, mirror, or other optical system converges or diverges light.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record OpticalPowerUnit :
        ICompositeUnit<None, LengthUnit>
    {
        /// <inheritdoc/>
        public static LengthUnit.CompositeUnitBuilder<None, OpticalPowerUnit> Per { get; } = LengthUnit.CompositeUnitBuilder<None, OpticalPowerUnit>.Create(None.Unit);

        /// <summary>
        /// Diopter (dpt) — reciprocal metre, commonly used for lens power.
        /// </summary>
        [Prefixable]
        public static OpticalPowerUnit Diopter { get; } = new("dpt", "diopter", 1, true);

        /// <inheritdoc/>
        public static OpticalPowerUnit SIBaseUnit { get; } = Per.Meter;

        /// <inheritdoc/>
        public static OpticalPowerUnit BaseUnit { get; } = Diopter;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(length: -1);

        /// <summary>
        /// Create optical power from a length unit (reciprocal metre).
        /// </summary>
        public static OpticalPowerUnit CreateFrom(LengthUnit length)
        {
            var abbreviation = $"{length.Abbreviation}⁻¹";
            return GetOrAdd(
                abbreviation,
                abr => UnitName.Per(length).Build(unitName => new OpticalPowerUnit(
                    abr,
                    unitName,
                    1.0 / length.FactorToBase,
                    false)));
        }

        static ICompositeUnit<None, LengthUnit> ICompositeUnit<None, LengthUnit>.CreateFrom(None unit1, LengthUnit unit2)
        {
            return CreateFrom(unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out None? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<None, LengthUnit>(out unit1, out unit2);
        }
    }
}