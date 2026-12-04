using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Attributes;
using CompositeLinearDensityUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.MassUnit,
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.LinearDensityUnit>>;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Quantities.Units.Base;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Represents a unit of linear density, defined as mass per unit length.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record LinearDensityUnit :
        ICompositeUnit<MassUnit, LengthUnit>,
        MassUnit.IStaticMassUnits<CompositeLinearDensityUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositeLinearDensityUnitBuilder Gram => MassUnit.Gram;

        /// <inheritdoc/>
        public static CompositeLinearDensityUnitBuilder Ton => MassUnit.Ton;

        /// <inheritdoc/>
        public static CompositeLinearDensityUnitBuilder Pound => MassUnit.Pound;

        /// <inheritdoc/>
        public static CompositeLinearDensityUnitBuilder Ounce => MassUnit.Ounce;

        /// <summary>
        /// Gets the unit of linear density represented in tex, where 1 tex equals 1 grams per 1000 meter.
        /// </summary>
        [Prefixable]
        public static LinearDensityUnit Tex { get; } = new("tex", "tex", new Rational128(1, 1000), true);

        /// <summary>
        /// Gets the unit of linear density representing denier, where 1 denier equals 1 grams per 9000 meter.
        /// </summary>
        public static LinearDensityUnit Denier { get; } = new("den", "denier", new Rational128(1, 9000), false);

        /// <inheritdoc/>
        public static LinearDensityUnit SIBaseUnit { get; } = Kilo.Gram.Per.Meter;

        /// <inheritdoc/>
        public static LinearDensityUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(mass: 1, length: -1);

        /// <summary>
        /// Creates a new <see cref="LinearDensityUnit"/> instance based on the specified mass and length units.
        /// </summary>
        /// <remarks>The resulting unit is represented as the mass unit divided by the length unit, with
        /// the abbreviation formatted as  "<paramref name="unit1"/>.<paramref name="unit2"/>⁻¹".</remarks>
        /// <param name="unit1">The mass unit to be used in the linear density calculation.</param>
        /// <param name="unit2">The length unit to be used in the linear density calculation.</param>
        /// <returns>A <see cref="LinearDensityUnit"/> representing the linear density as the ratio of the specified mass and
        /// length units.</returns>
        public static LinearDensityUnit CreateFrom(MassUnit unit1, LengthUnit unit2)
        {
            return GetOrAddComposite(unit1, unit2, static (u1, u2) =>
            {
                var abbreviation = $"{u1.Abbreviation}·{u2.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(u1).Per(u2).Build(unitName => new LinearDensityUnit(
                        abr,
                        unitName,
                        u1.FactorToBase / u2.FactorToBase,
                        false)));
            });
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
            : MassUnit.IBaseMassUnits<CompositeLinearDensityUnitBuilder>
        {
            /// <inheritdoc />
            public CompositeLinearDensityUnitBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeLinearDensityUnitBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeLinearDensityUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeLinearDensityUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableLinearDensityUnits<out TCompositeUnit> :
            MassUnit.IPrefixableBaseMassUnits<CompositeLinearDensityUnitBuilder>
        {
        }
    }
}
