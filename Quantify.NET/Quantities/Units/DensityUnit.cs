using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using static Quantify.NET.Quantities.Units.MassUnit;
using CompositeDensityUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.MassUnit,
    Quantify.NET.Quantities.Units.VolumeUnit,
    Quantify.NET.Quantities.Units.VolumeUnit.CompositeVolumeBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.DensityUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Density is a measure of the amount of mass in a given volume.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record DensityUnit :
        ICompositeUnit<MassUnit, LengthUnit>,
        ICompositeUnit<MassUnit, VolumeUnit>,
        IStaticMassUnits<CompositeDensityUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositeDensityUnitBuilder Gram { get; } = MassUnit.Gram;

        /// <inheritdoc/>
        public static CompositeDensityUnitBuilder Ton { get; } = MassUnit.Ton;

        /// <inheritdoc/>
        public static CompositeDensityUnitBuilder Pound { get; } = MassUnit.Pound;

        /// <inheritdoc/>
        public static CompositeDensityUnitBuilder Ounce { get; } = MassUnit.Ounce;

        /// <inheritdoc/>
        public static DensityUnit SIBaseUnit { get; } = Kilo.Gram.Per.Meter.Cubed;

        /// <inheritdoc/>
        public static DensityUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(mass: 1, length: -3);

        /// <summary>
        /// Creates a new density unit from the given mass and volume units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="volume"></param>
        /// <returns></returns>
        public static DensityUnit CreateFrom(MassUnit mass, VolumeUnit volume)
        {
            return GetOrAddComposite(mass, volume, static (massUnit, volumeUnit) =>
            {
                var abbreviation = volumeUnit.TryGetLengthComponent(out var length)
                    ? $"{massUnit.Abbreviation}.{length.Abbreviation}⁻³"
                    : $"{massUnit.Abbreviation}.{volumeUnit.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation, abr => UnitName.Of(massUnit).Per(volumeUnit).Build(unitName => new DensityUnit(
                    abr,
                    unitName,
                    massUnit.FactorToBase / volumeUnit.FactorToBase,
                    false)));
            });
        }

        /// <summary>
        /// Creates a new density unit from the given mass and length units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static DensityUnit CreateFrom(MassUnit mass, LengthUnit length)
        {
            return GetOrAddComposite(mass, length, static (massUnit, lengthUnit) => CreateFrom(massUnit, VolumeUnit.CreateFrom(lengthUnit)));
        }

        static ICompositeUnit<MassUnit, LengthUnit> ICompositeUnit<MassUnit, LengthUnit>.CreateFrom(MassUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, VolumeUnit.CreateFrom(unit2));
        }

        static ICompositeUnit<MassUnit, VolumeUnit> ICompositeUnit<MassUnit, VolumeUnit>.CreateFrom(MassUnit unit1, VolumeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<MassUnit, LengthUnit>(out unit1, out unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out VolumeUnit? unit2)
        {
            return TryGetComponents<MassUnit, VolumeUnit>(out unit1, out unit2);
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            IBaseMassUnits<CompositeDensityUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositeDensityUnitBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDensityUnitBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDensityUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDensityUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixableDensityUnits<out TCompositeUnit> :
            IPrefixableBaseMassUnits<CompositeDensityUnitBuilder>
        {
        }
    }
}
