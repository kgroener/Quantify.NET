using Quantify.NET.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Metrics;
using System.Text;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositeVolumeConcentrationUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.VolumeUnit,
    Quantify.NET.Quantities.Units.VolumeUnit, Quantify.NET.Quantities.Units.VolumeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.VolumeUnit,
        Quantify.NET.Quantities.Units.VolumeConcentrationUnit>>;

using CompositeVolumeConcentrationUnitFromBaseUnitsBuilder = Quantify.NET.Quantities.Units.Base.Composition.CubedUnitBuilder<
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.VolumeUnit,
        Quantify.NET.Quantities.Units.VolumeUnit.CompositeVolumeBuilder<
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.VolumeConcentrationUnit>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Volume concentration is a measure of the volume of a constituent (solute) divided by the total volume of the mixture (solution).
    /// </summary>
    [GeneratedUnit]
    public sealed partial record VolumeConcentrationUnit : ICompositeUnit<VolumeUnit, VolumeUnit>, VolumeUnit.IStaticVolumeUnits<CompositeVolumeConcentrationUnitBuilder>,
        ICompositeUnit<LengthUnit, LengthUnit>,
        ICompositeUnit<LengthUnit, VolumeUnit>, LengthUnit.IStaticLengthUnits<CompositeVolumeConcentrationUnitFromBaseUnitsBuilder>

    {
        /// <summary>
        /// Represents a percentage, which is a ratio expressed as a fraction of 100.
        /// </summary>
        public static VolumeConcentrationUnit Percentage { get; } = new ("%", "percentage", 0.01, false);

        /// <summary>
        /// Represents a permille, which is a ratio expressed as a fraction of 1,000.
        /// </summary>
        public static VolumeConcentrationUnit Permille  { get; } = new ("‰", "permille", 0.001, false);

        /// <summary>
        /// Represents a permyriad, which is a ratio expressed as a fraction of 10,000.
        /// </summary>
        public static VolumeConcentrationUnit Permyriad  { get; } = new ("‱", "permyriad", 0.0001, false);

        /// <summary>
        /// Represents parts per million (ppm), which is a ratio expressed as a fraction of 1,000,000.
        /// </summary>
        public static VolumeConcentrationUnit PartsPerMillion { get; } = new ("ppm", "parts per million", 1e-6, false);

        /// <summary>
        /// Represents parts per billion (ppb), which is a ratio expressed as a fraction of 1,000,000,000.
        /// </summary>
        public static VolumeConcentrationUnit PartsPerBillion { get; } = new ("ppb", "parts per billion", 1e-9, false);

        /// <summary>
        /// Represents parts per trillion (ppt), which is a ratio expressed as a fraction of 1,000,000,000,000.
        /// </summary>
        public static VolumeConcentrationUnit PartsPerTrillion { get; } = new ("ppt", "parts per trillion", 1e-12, false);

        /// <inheritdoc />
        public static CompositeVolumeConcentrationUnitBuilder Liter { get; } = VolumeUnit.Liter;
        /// <inheritdoc />
        public static CompositeVolumeConcentrationUnitBuilder CubicCentimeter { get; } = VolumeUnit.CubicCentimeter;
        /// <inheritdoc />
        public static CompositeVolumeConcentrationUnitBuilder Cup { get; } = VolumeUnit.Cup;
        /// <inheritdoc />
        public static CompositeVolumeConcentrationUnitBuilder Tablespoon { get; } = VolumeUnit.Tablespoon;
        /// <inheritdoc />
        public static CompositeVolumeConcentrationUnitBuilder Teaspoon { get; } = VolumeUnit.Teaspoon;

        /// <inheritdoc />
        public static CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Meter { get; } = LengthUnit.Meter;
        /// <inheritdoc />
        public static CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Parsec { get; } = LengthUnit.Parsec;
        /// <inheritdoc />
        public static CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Angstrom { get; } = LengthUnit.Angstrom;
        /// <inheritdoc />
        public static CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Mile { get; } = LengthUnit.Mile;
        /// <inheritdoc />
        public static CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Furlong { get; } = LengthUnit.Furlong;
        /// <inheritdoc />
        public static CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Chain { get; } = LengthUnit.Chain;
        /// <inheritdoc />
        public static CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Rod { get; } = LengthUnit.Rod;
        /// <inheritdoc />
        public static CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Pole { get; } = LengthUnit.Pole;
        /// <inheritdoc />
        public static CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Perch { get; } = LengthUnit.Perch;
        /// <inheritdoc />
        public static CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Fathom { get; } = LengthUnit.Fathom;
        /// <inheritdoc />
        public static CompositeVolumeConcentrationUnitFromBaseUnitsBuilder League { get; } = LengthUnit.League;
        /// <inheritdoc />
        public static CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Yard { get; } = LengthUnit.Yard;
        /// <inheritdoc />
        public static CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Foot { get; } = LengthUnit.Foot;
        /// <inheritdoc />
        public static CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Hand { get; } = LengthUnit.Hand;
        /// <inheritdoc />
        public static CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Inch { get; } = LengthUnit.Inch;
        /// <inheritdoc />
        public static CompositeVolumeConcentrationUnitFromBaseUnitsBuilder NauticalMile { get; } = LengthUnit.NauticalMile;
        /// <inheritdoc />
        public static CompositeVolumeConcentrationUnitFromBaseUnitsBuilder LightYear { get; } = LengthUnit.LightYear;
        /// <inheritdoc />
        public static CompositeVolumeConcentrationUnitFromBaseUnitsBuilder AstronomicalUnit { get; } = LengthUnit.AstronomicalUnit;

        /// <inheritdoc />
        public static VolumeConcentrationUnit SIBaseUnit { get; } = Meter.Cubed.Per.Meter.Cubed;
        /// <inheritdoc />
        public static VolumeConcentrationUnit BaseUnit { get; } = SIBaseUnit;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: 0);

        /// <summary>
        /// Creates a new volume concentration unit from the given volume units.
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <returns></returns>
        public static VolumeConcentrationUnit CreateFrom(VolumeUnit unit1, VolumeUnit unit2)
        {
            return GetOrAddComposite(unit1, unit2, static (u1, u2) =>
            {
                if (u2.TryGetLengthComponent(out var length))
                {
                    return CreateFrom(u1, length);
                }

                var abbreviation = $"{u1.Abbreviation}.{u2.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation, abr => UnitName.Of(u1).Per(u2).Build(unitName => new VolumeConcentrationUnit(
                    abr,
                    unitName,
                    u1.FactorToBase / u2.FactorToBase,
                    false)));
            });
        }

        /// <summary>
        /// Creates a new volume concentration unit based on the specified volume and length units.
        /// </summary>
        /// <remarks>The resulting unit represents a concentration expressed as volume per cubic length
        /// (e.g., liters per cubic meter). The abbreviation and conversion factor are derived from the provided
        /// units.</remarks>
        /// <param name="unit1">The volume unit to use as the numerator in the concentration unit.</param>
        /// <param name="unit2">The length unit to use as the denominator, cubed, in the concentration unit.</param>
        /// <returns>A VolumeConcentrationUnit representing the concentration of the specified volume unit per cubic length unit.</returns>
        public static VolumeConcentrationUnit CreateFrom(VolumeUnit unit1, LengthUnit unit2)
        {
            return GetOrAddComposite(unit1, unit2, static (u1, u2) =>
            {
                var abbreviation = $"{u1.Abbreviation}.{u2.Abbreviation}⁻³";
                return GetOrAdd(abbreviation, abr => UnitName.Of(u1).PerCubic(u2).Build(unitName => new VolumeConcentrationUnit(
                    abr,
                    unitName,
                    u1.FactorToBase / (u2.FactorToBase * u2.FactorToBase * u2.FactorToBase),
                    false)));
            });
        }

        /// <summary>
        /// Creates a new volume concentration unit based on the specified volume and length units.
        /// </summary>
        /// <remarks>The resulting unit represents a concentration expressed as volume per cubic length
        /// (e.g., liters per cubic meter). The abbreviation and conversion factor are derived from the provided
        /// units.</remarks>
        /// <param name="unit1">The volume unit to use as the numerator in the concentration unit.</param>
        /// <param name="unit2">The length unit to use as the denominator, cubed, in the concentration unit.</param>
        /// <returns>A VolumeConcentrationUnit representing the concentration of the specified volume unit per cubic length unit.</returns>
        public static VolumeConcentrationUnit CreateFrom(LengthUnit unit1, VolumeUnit unit2)
        {
            return GetOrAddComposite(unit1, unit2, static (u1, u2) =>
            {
                if (u2.TryGetLengthComponent(out var length2))
                {
                    return CreateFrom(u1, length2);
                }

                var abbreviation = $"{u1.Abbreviation}³.{u2.Abbreviation}";
                return GetOrAdd(abbreviation, abr => UnitName.Cubic(u1).Per(u2).Build(unitName => new VolumeConcentrationUnit(
                    abr,
                    unitName,
                    (u1.FactorToBase * u1.FactorToBase * u1.FactorToBase) / u2.FactorToBase,
                    false)));
            });
        }

        /// <summary>
        /// Creates a new volume concentration unit from the given length units.
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <returns></returns>
        public static VolumeConcentrationUnit CreateFrom(LengthUnit unit1, LengthUnit unit2)
        {
            return GetOrAddComposite(unit1, unit2, static (u1, u2) =>
            {
                var abbreviation = $"{u1.Abbreviation}³.{u2.Abbreviation}⁻³";
                return GetOrAdd(abbreviation, abr => UnitName.Cubic(u1).PerCubic(u2).Build(unitName => new VolumeConcentrationUnit(
                    abr,
                    unitName,
                    (u1.FactorToBase * u1.FactorToBase * u1.FactorToBase) / (u2.FactorToBase * u2.FactorToBase * u2.FactorToBase),
                    false)));
            });
        }

        static ICompositeUnit<VolumeUnit, VolumeUnit> ICompositeUnit<VolumeUnit, VolumeUnit>.CreateFrom(VolumeUnit unit1, VolumeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out VolumeUnit? unit1, [NotNullWhen(true)] out VolumeUnit? unit2)
        {
            return TryGetComponents<VolumeUnit, VolumeUnit>(out unit1, out unit2);
        }

        static ICompositeUnit<LengthUnit, LengthUnit> ICompositeUnit<LengthUnit, LengthUnit>.CreateFrom(LengthUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out LengthUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<LengthUnit, LengthUnit>(out unit1, out unit2);
        }

        static ICompositeUnit<LengthUnit, VolumeUnit> ICompositeUnit<LengthUnit, VolumeUnit>.CreateFrom(LengthUnit unit1, VolumeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out LengthUnit? unit1, [NotNullWhen(true)] out VolumeUnit? unit2)
        {
            return TryGetComponents<LengthUnit, VolumeUnit>(out unit1, out unit2);
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            VolumeUnit.IBaseVolumeUnits<CompositeVolumeConcentrationUnitBuilder>,
            LengthUnit.IBaseLengthUnits<CompositeVolumeConcentrationUnitFromBaseUnitsBuilder>
        {
            /// <inheritdoc />
            public CompositeVolumeConcentrationUnitBuilder Liter => VolumeUnit.Liter.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeConcentrationUnitBuilder CubicCentimeter => VolumeUnit.CubicCentimeter.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeConcentrationUnitBuilder Cup => VolumeUnit.Cup.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeConcentrationUnitBuilder Tablespoon => VolumeUnit.Tablespoon.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeConcentrationUnitBuilder Teaspoon => VolumeUnit.Teaspoon.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Meter => LengthUnit.Meter.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Parsec => LengthUnit.Parsec.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Angstrom => LengthUnit.Angstrom.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Mile => LengthUnit.Mile.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Furlong => LengthUnit.Furlong.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Chain => LengthUnit.Chain.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Rod => LengthUnit.Rod.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Pole => LengthUnit.Pole.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Perch => LengthUnit.Perch.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Fathom => LengthUnit.Fathom.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeConcentrationUnitFromBaseUnitsBuilder League => LengthUnit.League.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Yard => LengthUnit.Yard.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Foot => LengthUnit.Foot.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Hand => LengthUnit.Hand.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeConcentrationUnitFromBaseUnitsBuilder Inch => LengthUnit.Inch.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeConcentrationUnitFromBaseUnitsBuilder NauticalMile => LengthUnit.NauticalMile.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeConcentrationUnitFromBaseUnitsBuilder LightYear => LengthUnit.LightYear.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeConcentrationUnitFromBaseUnitsBuilder AstronomicalUnit => LengthUnit.AstronomicalUnit.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableVolumeConcentrationUnits<out TCompositeUnit> :
            VolumeUnit.IPrefixableBaseVolumeUnits<CompositeVolumeConcentrationUnitBuilder>,
            LengthUnit.IPrefixableBaseLengthUnits<CompositeVolumeConcentrationUnitFromBaseUnitsBuilder>
        {
        }
    }
}
