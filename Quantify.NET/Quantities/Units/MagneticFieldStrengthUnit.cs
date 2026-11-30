using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;
using CompositeMagneticFieldStrengthUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.ElectricCurrentUnit,
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.ElectricCurrentUnit,
        Quantify.NET.Quantities.Units.MagneticFieldStrengthUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Magnetic field strength is a measure of the intensity of a magnetic field, defined as the amount of magnetomotive force per unit length of a magnetic circuit.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record MagneticFieldStrengthUnit :
        ICompositeUnit<ElectricCurrentUnit, LengthUnit>,
        ElectricCurrentUnit.IStaticElectricCurrentUnits<CompositeMagneticFieldStrengthUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositeMagneticFieldStrengthUnitBuilder Ampere => ElectricCurrentUnit.Ampere;

        /// <inheritdoc/>
        public static MagneticFieldStrengthUnit SIBaseUnit { get; } = Ampere.Per.Meter;

        /// <inheritdoc/>
        public static MagneticFieldStrengthUnit BaseUnit { get; } = Ampere.Per.Meter;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(electricCurrent: 1, length: -1);

        /// <summary>
        /// Creates a custom magnetic field strength unit from the specified electric current and length units.
        /// </summary>
        /// <param name="unit1">The electric current unit to use as the numerator in the derived magnetic field strength unit.</param>
        /// <param name="unit2">The length unit to use as the denominator in the derived magnetic field strength unit.</param>
        /// <returns>A new or cached instance of <see cref="MagneticFieldStrengthUnit"/> representing the combination of the
        /// specified electric current and length units.</returns>
        public static MagneticFieldStrengthUnit CreateFrom(ElectricCurrentUnit unit1, LengthUnit unit2)
        {
            return GetOrAddComposite(unit1, unit2, static (u1, u2) =>
            {
                var abbreviation = $"{u1.Abbreviation}.{u2.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation, (abr) => UnitName.Of(u1).Per(u2).Build(unitName => new MagneticFieldStrengthUnit(
                    abr,
                    unitName,
                    u1.FactorToBase / u2.FactorToBase,
                    false)));
            });
        }

        static ICompositeUnit<ElectricCurrentUnit, LengthUnit> ICompositeUnit<ElectricCurrentUnit, LengthUnit>.CreateFrom(ElectricCurrentUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out ElectricCurrentUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<ElectricCurrentUnit, LengthUnit>(out unit1, out unit2);
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit>
           : ElectricCurrentUnit.IBaseElectricCurrentUnits<CompositeMagneticFieldStrengthUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositeMagneticFieldStrengthUnitBuilder Ampere => ElectricCurrentUnit.Ampere.GetPrefixedUnit(_prefix);
        }

        /// <inheritdoc/>
        public partial interface IPrefixableMagneticFieldStrengthUnits<out TCompositeUnit> :
            ElectricCurrentUnit.IPrefixableBaseElectricCurrentUnits<CompositeMagneticFieldStrengthUnitBuilder>
        {
        }
    }
}
