using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using CompositeVolumeFlowUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.VolumeUnit,
    Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.VolumeUnit,
        Quantify.NET.Quantities.Units.VolumeFlowUnit>>;

using CompositeVolumeFlowUnitFromBaseUnitsBuilder = Quantify.NET.Quantities.Units.Base.Composition.CubedUnitBuilder<
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.TimeUnit,
        Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
            Quantify.NET.Quantities.Units.LengthUnit,
                        Quantify.NET.Quantities.Units.VolumeFlowUnit>>>;
namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Volume flow is the movement of a volume per unit of time.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record VolumeFlowUnit : ICompositeUnit<VolumeUnit, TimeUnit>, VolumeUnit.IStaticVolumeUnits<CompositeVolumeFlowUnitBuilder>,
        ICompositeUnit<LengthUnit, TimeUnit>, LengthUnit.IStaticLengthUnits<CompositeVolumeFlowUnitFromBaseUnitsBuilder>

    {
        /// <inheritdoc />
        public static CompositeVolumeFlowUnitBuilder Liter { get; } = VolumeUnit.Liter;
        /// <inheritdoc />
        public static CompositeVolumeFlowUnitBuilder CubicCentimeter { get; } = VolumeUnit.CubicCentimeter;
        /// <inheritdoc />
        public static CompositeVolumeFlowUnitBuilder Cup { get; } = VolumeUnit.Cup;
        /// <inheritdoc />
        public static CompositeVolumeFlowUnitBuilder Tablespoon { get; } = VolumeUnit.Tablespoon;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitBuilder Teaspoon { get; } = VolumeUnit.Teaspoon;

        
        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Meter { get; } = LengthUnit.Meter;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Parsec { get; } = LengthUnit.Parsec;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Angstrom { get; } = LengthUnit.Angstrom;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Mile { get; } = LengthUnit.Mile;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Furlong { get; } = LengthUnit.Furlong;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Chain { get; } = LengthUnit.Chain;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Rod { get; } = LengthUnit.Rod;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Pole { get; } = LengthUnit.Pole;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Perch { get; } = LengthUnit.Perch;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Fathom { get; } = LengthUnit.Fathom;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder League { get; } = LengthUnit.League;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Yard { get; } = LengthUnit.Yard;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Foot { get; } = LengthUnit.Foot;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Hand { get; } = LengthUnit.Hand;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder Inch { get; } = LengthUnit.Inch;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder NauticalMile { get; } = LengthUnit.NauticalMile;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder LightYear { get; } = LengthUnit.LightYear;

        /// <inheritdoc />
        public static CompositeVolumeFlowUnitFromBaseUnitsBuilder AstronomicalUnit { get; } = LengthUnit.AstronomicalUnit;

        static ICompositeUnit<VolumeUnit, TimeUnit> ICompositeUnit<VolumeUnit, TimeUnit>.CreateFrom(VolumeUnit unit1, TimeUnit unit2)
        {
            if (unit1.TryGetLengthComponent(out var length))
            {
                return CreateFrom(length, unit2);
            }

            return CreateFrom(unit1, unit2);
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out LengthUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<LengthUnit, TimeUnit>(out unit1, out unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out VolumeUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<VolumeUnit, TimeUnit>(out unit1, out unit2);
        }

        /// <inheritdoc />
        public static VolumeFlowUnit SIBaseUnit { get; } = Meter.Cubed.Per.Second;
        /// <inheritdoc />
        public static VolumeFlowUnit BaseUnit { get; } = Liter.Per.Second;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: 3, time: -1);

        /// <summary>
        /// Creates a new instance of <see cref="VolumeFlowUnit"/> from the given mass and time units.
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <returns></returns>
        public static VolumeFlowUnit CreateFrom(VolumeUnit unit1, TimeUnit unit2)
        {
            return GetOrAddComposite(unit1, unit2, static (u1, u2) =>
            {
                var abbreviation = $"{u1.Abbreviation}.{u2.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation, abr => UnitName.Of(u1).Per(u2).Build(unitName => new VolumeFlowUnit(abr, unitName, u1.FactorToBase / u2.FactorToBase, false)));
            });
        }

        /// <summary>
        /// Creates a new <see cref="VolumeFlowUnit"/> composed from a <see cref="LengthUnit"/> (cubed) and a <see cref="TimeUnit"/>.
        /// </summary>
        /// <param name="unit1">The length unit whose cubic form defines the volume component (e.g. meter).</param>
        /// <param name="unit2">The time unit that forms the per-time denominator (e.g. second).</param>
        /// <returns>A cached or newly created <see cref="VolumeFlowUnit"/> representing cubic <paramref name="unit1"/> per <paramref name="unit2"/>.</returns>
        public static VolumeFlowUnit CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return GetOrAddComposite(unit1, unit2, static (u1, u2) =>
            {
                var abbreviation = $"{u1.Abbreviation}³.{u2.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation, abr => UnitName.Cubic(u1).Per(u2).Build(unitName => new VolumeFlowUnit(
                    abr,
                    unitName,
                    u1.FactorToBase * u1.FactorToBase * u1.FactorToBase / u2.FactorToBase,
                    false)));
            });
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            VolumeUnit.IBaseVolumeUnits<CompositeVolumeFlowUnitBuilder>,
            LengthUnit.IBaseLengthUnits<CompositeVolumeFlowUnitFromBaseUnitsBuilder>
        {
            /// <inheritdoc />
            public CompositeVolumeFlowUnitBuilder CubicCentimeter => VolumeUnit.CubicCentimeter.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitBuilder Cup => VolumeUnit.Cup.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitBuilder Tablespoon => VolumeUnit.Tablespoon.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitBuilder Teaspoon => VolumeUnit.Teaspoon.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitBuilder Liter => VolumeUnit.Liter.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Meter => LengthUnit.Meter.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Parsec => LengthUnit.Parsec.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Angstrom => LengthUnit.Angstrom.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Mile => LengthUnit.Mile.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Furlong => LengthUnit.Furlong.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Chain => LengthUnit.Chain.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Rod => LengthUnit.Rod.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Pole => LengthUnit.Pole.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Perch => LengthUnit.Perch.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Fathom => LengthUnit.Fathom.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder League => LengthUnit.League.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Yard => LengthUnit.Yard.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Foot => LengthUnit.Foot.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Hand => LengthUnit.Hand.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder Inch => LengthUnit.Inch.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder NauticalMile => LengthUnit.NauticalMile.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder LightYear => LengthUnit.LightYear.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeVolumeFlowUnitFromBaseUnitsBuilder AstronomicalUnit => LengthUnit.AstronomicalUnit.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableVolumeFlowUnits<out TCompositeUnit> : 
            VolumeUnit.IPrefixableBaseVolumeUnits<CompositeVolumeFlowUnitBuilder>,
            LengthUnit.IPrefixableBaseLengthUnits<CompositeVolumeFlowUnitFromBaseUnitsBuilder>
        {

        }


       

    }
}