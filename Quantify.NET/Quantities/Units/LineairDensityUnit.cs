using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Attributes;
using CompositeLineairDensityUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.MassUnit,
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.LineairDensityUnit>>;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Quantities.Units.Base;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Represents a unit of linear density, defined as mass per unit length.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record LineairDensityUnit :
        ICompositeUnit<MassUnit, LengthUnit>,
        MassUnit.IStaticMassUnits<CompositeLineairDensityUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositeLineairDensityUnitBuilder Gram => MassUnit.Gram;

        /// <inheritdoc/>
        public static CompositeLineairDensityUnitBuilder Ton => MassUnit.Ton;

        /// <inheritdoc/>
        public static CompositeLineairDensityUnitBuilder Pound => MassUnit.Pound;

        /// <inheritdoc/>
        public static CompositeLineairDensityUnitBuilder Ounce => MassUnit.Ounce;

        /// <summary>
        /// Gets the unit of linear density represented in tex, where 1 tex equals 1 grams per 1000 meter.
        /// </summary>
        [Prefixable]
        public static LineairDensityUnit Tex { get; } = new("tex", "tex", 0.001, true);

        /// <summary>
        /// Gets the unit of linear density representing denier, where 1 denier equals 1 grams per 9000 meter.
        /// </summary>
        public static LineairDensityUnit Denier { get; } = new("den", "denier", 1/9000d, false);

        /// <inheritdoc/>
        public static LineairDensityUnit SIBaseUnit { get; } = Kilo.Gram.Per.Meter;

        /// <inheritdoc/>
        public static LineairDensityUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(mass: 1, length: -1);

        /// <summary>
        /// Creates a new <see cref="LineairDensityUnit"/> instance based on the specified mass and length units.
        /// </summary>
        /// <remarks>The resulting unit is represented as the mass unit divided by the length unit, with
        /// the abbreviation formatted as  "<paramref name="unit1"/>.<paramref name="unit2"/>⁻¹".</remarks>
        /// <param name="unit1">The mass unit to be used in the linear density calculation.</param>
        /// <param name="unit2">The length unit to be used in the linear density calculation.</param>
        /// <returns>A <see cref="LineairDensityUnit"/> representing the linear density as the ratio of the specified mass and
        /// length units.</returns>
        public static LineairDensityUnit CreateFrom(MassUnit unit1, LengthUnit unit2)
        {
            var abbreviation = $"{unit1.Abbreviation}.{unit2.Abbreviation}⁻¹";
            return GetOrAdd(
                abbreviation,
                abr => new LineairDensityUnit(
                    abr,
                    $"{unit1.Name} per {unit2.Name}",
                    unit1.FactorToBase / unit2.FactorToBase,
                    false));
        }

        static ICompositeUnit<MassUnit, LengthUnit> ICompositeUnit<MassUnit, LengthUnit>.CreateFrom(MassUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<MassUnit, LengthUnit>(out unit1, out unit2);
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit>
            : MassUnit.IBaseMassUnits<CompositeLineairDensityUnitBuilder>
        {
            /// <inheritdoc />
            public CompositeLineairDensityUnitBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeLineairDensityUnitBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeLineairDensityUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeLineairDensityUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableLineairDensityUnits<out TCompositeUnit> :
            MassUnit.IPrefixableBaseMassUnits<CompositeLineairDensityUnitBuilder>
        {
        }
    }
}
