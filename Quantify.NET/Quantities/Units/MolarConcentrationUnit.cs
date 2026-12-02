using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using CompositeMolarConcentrationUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.AmountOfSubstanceUnit,
    Quantify.NET.Quantities.Units.VolumeUnit,
    Quantify.NET.Quantities.Units.VolumeUnit.CompositeVolumeBuilder<
        Quantify.NET.Quantities.Units.AmountOfSubstanceUnit,
        Quantify.NET.Quantities.Units.MolarConcentrationUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Molar concentration is the amount of substance per unit volume.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record MolarConcentrationUnit :
        ICompositeUnit<AmountOfSubstanceUnit, VolumeUnit>,
        ICompositeUnit<AmountOfSubstanceUnit, LengthUnit>,
        AmountOfSubstanceUnit.IStaticAmountOfSubstanceUnits<CompositeMolarConcentrationUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositeMolarConcentrationUnitBuilder Mole { get; } = AmountOfSubstanceUnit.Mole;
        /// <inheritdoc/>
        public static CompositeMolarConcentrationUnitBuilder PoundMole { get; } = AmountOfSubstanceUnit.PoundMole;

        /// <inheritdoc/>
        public static MolarConcentrationUnit SIBaseUnit { get; } = Mole.Per.Meter.Cubed;

        /// <inheritdoc/>
        public static MolarConcentrationUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(amountOfSubstance: 1, length: -3);

        /// <summary>
        /// Create a new molar concentration unit from an amount of substance unit and a volume unit.
        /// </summary>
        public static MolarConcentrationUnit CreateFrom(AmountOfSubstanceUnit amount, VolumeUnit volume)
        {
            return GetOrAddComposite(amount, volume, static (amountUnit, volumeUnit) =>
            {
                var abbreviation = volumeUnit.TryGetLengthComponent(out var length)
                    ? $"{amountUnit.Abbreviation}.{length.Abbreviation}⁻³"
                    : $"{amountUnit.Abbreviation}.{volumeUnit.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation, abr => UnitName.Of(amountUnit).Per(volumeUnit).Build(unitName => new MolarConcentrationUnit(
                    abr,
                    unitName,
                    amountUnit.FactorToBase / volumeUnit.FactorToBase,
                    false)));
            });
        }

        /// <summary>
        /// Create a new molar concentration unit from an amount of substance unit and a length unit (interpreted as per length cubed).
        /// </summary>
        public static MolarConcentrationUnit CreateFrom(AmountOfSubstanceUnit amount, LengthUnit length)
        {
            return GetOrAddComposite(amount, length, static (amountUnit, lengthUnit) => CreateFrom(amountUnit, VolumeUnit.CreateFrom(lengthUnit)));
        }

        static ICompositeUnit<AmountOfSubstanceUnit, VolumeUnit> ICompositeUnit<AmountOfSubstanceUnit, VolumeUnit>.CreateFrom(AmountOfSubstanceUnit unit1, VolumeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static ICompositeUnit<AmountOfSubstanceUnit, LengthUnit> ICompositeUnit<AmountOfSubstanceUnit, LengthUnit>.CreateFrom(AmountOfSubstanceUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out AmountOfSubstanceUnit? unit1, [NotNullWhen(true)] out VolumeUnit? unit2)
        {
            return TryGetComponents<AmountOfSubstanceUnit, VolumeUnit>(out unit1, out unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out AmountOfSubstanceUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<AmountOfSubstanceUnit, LengthUnit>(out unit1, out unit2);
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> : AmountOfSubstanceUnit.IBaseAmountOfSubstanceUnits<CompositeMolarConcentrationUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositeMolarConcentrationUnitBuilder Mole => AmountOfSubstanceUnit.Mole.GetPrefixedUnit(_prefix);
            /// <inheritdoc/>
            public CompositeMolarConcentrationUnitBuilder PoundMole => AmountOfSubstanceUnit.PoundMole.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixableMolarConcentrationUnits<out TCompositeUnit> :
            AmountOfSubstanceUnit.IPrefixableBaseAmountOfSubstanceUnits<CompositeMolarConcentrationUnitBuilder>
        {
        }
    }
}