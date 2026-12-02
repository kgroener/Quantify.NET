using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositeLuminousFluxUnitBuilder = Quantify.NET.Quantities.Units.SolidAngleUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.LuminousIntensityUnit,
    Quantify.NET.Quantities.Units.LuminousFluxUnit>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Represents a unit of luminous flux, such as lumen, used to quantify the perceived power of light.
    /// </summary>
    /// <remarks>Luminous flux units are typically derived from the combination of luminous intensity and
    /// solid angle units. This type provides access to standard units, including the SI unit lumen, and supports
    /// decomposition into component units where applicable.</remarks>
    [GeneratedUnit]
    public sealed partial record LuminousFluxUnit :
        ICompositeUnit<LuminousIntensityUnit, SolidAngleUnit>,
        LuminousIntensityUnit.IStaticLuminousIntensityUnits<
            CompositeLuminousFluxUnitBuilder>
    {

        /// <inheritdoc/>
        public static CompositeLuminousFluxUnitBuilder Candela => LuminousIntensityUnit.Candela;

        /// <inheritdoc/>
        public static CompositeLuminousFluxUnitBuilder Candlepower => LuminousIntensityUnit.Candlepower;

        /// <inheritdoc/>
        public static CompositeLuminousFluxUnitBuilder Hefnerkerze => LuminousIntensityUnit.Hefnerkerze;

        /// <summary>
        /// Gets the SI unit of luminous flux, lumen.
        /// </summary>
        public static LuminousFluxUnit Lumen { get; } = new("lm", "lumen", 1, true);

        /// <inheritdoc/>
        public static LuminousFluxUnit SIBaseUnit { get; } = Candela.Steradian;
        /// <inheritdoc/>
        public static LuminousFluxUnit BaseUnit { get; } = Lumen;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(luminousIntensity: 1, other: 1);

        /// <summary>
        /// Creates a new luminous flux unit by combining the specified luminous intensity unit and solid angle unit.
        /// </summary>
        /// <remarks>The resulting unit's abbreviation and name are derived from the provided units. This
        /// method is useful for defining custom luminous flux units based on existing units of luminous intensity and
        /// solid angle.</remarks>
        /// <param name="unit1">The luminous intensity unit to use as the first component of the new luminous flux unit. Cannot be null.</param>
        /// <param name="unit2">The solid angle unit to use as the second component of the new luminous flux unit. Cannot be null.</param>
        /// <returns>A LuminousFluxUnit instance representing the combination of the specified luminous intensity and solid angle
        /// units.</returns>
        public static LuminousFluxUnit CreateFrom(LuminousIntensityUnit unit1, SolidAngleUnit unit2)
        {
            return GetOrAddComposite(unit1, unit2, static (u1, u2) =>
            {
                string abbreviation = $"{u1.Abbreviation}.{u2.Abbreviation}";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(u1).And(u2).Build(unitName => new LuminousFluxUnit(
                        abr,
                        unitName,
                        u1.FactorToBase * u2.FactorToBase,
                        false)));
            });
        }

        static ICompositeUnit<LuminousIntensityUnit, SolidAngleUnit> ICompositeUnit<LuminousIntensityUnit, SolidAngleUnit>.CreateFrom(LuminousIntensityUnit unit1, SolidAngleUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <summary>
        /// Attempts to retrieve the component units for luminous intensity and solid angle from the current unit, if
        /// applicable.
        /// </summary>
        /// <param name="unit1">When this method returns <see langword="true"/>, contains the luminous intensity unit component; otherwise,
        /// <see langword="null"/>.</param>
        /// <param name="unit2">When this method returns <see langword="true"/>, contains the solid angle unit component; otherwise, <see
        /// langword="null"/>.</param>
        /// <returns>true if the current unit can be decomposed into luminous intensity and solid angle components; otherwise,
        /// false.</returns>
        public bool TryGetComponents([NotNullWhen(true)] out LuminousIntensityUnit? unit1, [NotNullWhen(true)] out SolidAngleUnit? unit2)
        {
            return TryGetComponents<LuminousIntensityUnit, SolidAngleUnit>(out unit1, out unit2);
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            LuminousIntensityUnit.IPrefixableBaseLuminousIntensityUnits<CompositeLuminousFluxUnitBuilder>
        {
            /// <inheritdoc />
            public CompositeLuminousFluxUnitBuilder Candela => LuminousIntensityUnit.Candela.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeLuminousFluxUnitBuilder Candlepower => LuminousIntensityUnit.Candlepower.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeLuminousFluxUnitBuilder Hefnerkerze => LuminousIntensityUnit.Hefnerkerze.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableLuminousFluxUnits<out TCompositeUnit>
            : LuminousIntensityUnit.IPrefixableBaseLuminousIntensityUnits<CompositeLuminousFluxUnitBuilder>
        {
        }
    }
}
