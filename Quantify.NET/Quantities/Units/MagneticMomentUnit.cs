using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositeMagneticMomentUnitBuilder = 
    Quantify.NET.Quantities.Units.AreaUnit.CompositeAreaBuilder<
        Quantify.NET.Quantities.Units.ElectricCurrentUnit,
        Quantify.NET.Quantities.Units.MagneticMomentUnit>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Magnetic moment is a measure of the strength and orientation of a magnetic source.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record MagneticMomentUnit :
        ICompositeUnit<ElectricCurrentUnit, AreaUnit>,
        ICompositeUnit<ElectricCurrentUnit, LengthUnit>,
        ElectricCurrentUnit.IStaticElectricCurrentUnits<CompositeMagneticMomentUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositeMagneticMomentUnitBuilder Ampere { get; } = ElectricCurrentUnit.Ampere;

        /// <inheritdoc/>
        public static MagneticMomentUnit SIBaseUnit { get; } = Ampere.Meter.Squared;

        /// <inheritdoc/>
        public static MagneticMomentUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(length: 2, electricCurrent: 1);

        /// <summary>
        /// Creates a MagneticMomentUnit from an electric current unit and an area unit.
        /// </summary>
        /// <param name="electricCurrent"></param>
        /// <param name="area"></param>
        /// <returns></returns>
        public static MagneticMomentUnit CreateFrom(ElectricCurrentUnit electricCurrent, AreaUnit area)
        {
            return GetOrAddComposite(electricCurrent, area, static (electricCurrentUnit, areaUnit) =>
            {
                var abbreviation = $"{electricCurrentUnit.Abbreviation}·{areaUnit.Abbreviation}";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(electricCurrentUnit).And(areaUnit).Build(unitName => new MagneticMomentUnit(
                        abr,
                        unitName,
                        electricCurrentUnit.FactorToBase * areaUnit.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        /// Creates a new instance of <see cref="MagneticMomentUnit"/> based on the specified electric current and
        /// length units.
        /// </summary>
        /// <param name="electricCurrent">The electric current unit to use as a component of the magnetic moment unit. Cannot be null.</param>
        /// <param name="length">The length unit to use as a component of the magnetic moment unit. Cannot be null.</param>
        /// <returns>A <see cref="MagneticMomentUnit"/> representing the combination of the specified electric current and the
        /// square of the specified length unit.</returns>
        public static MagneticMomentUnit CreateFrom(ElectricCurrentUnit electricCurrent, LengthUnit length)
        {
            return GetOrAddComposite(electricCurrent, length, static (electricCurrentUnit, lengthUnit) =>
            {
                var abbreviation = $"{electricCurrentUnit.Abbreviation}·{lengthUnit.Abbreviation}²";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(electricCurrentUnit).And(lengthUnit, 2).Build(unitName => new MagneticMomentUnit(
                        abr,
                        unitName,
                        electricCurrentUnit.FactorToBase * (lengthUnit.FactorToBase * lengthUnit.FactorToBase),
                        false)));
            });
        }

        static ICompositeUnit<ElectricCurrentUnit, AreaUnit> ICompositeUnit<ElectricCurrentUnit, AreaUnit>.CreateFrom(ElectricCurrentUnit unit1, AreaUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out ElectricCurrentUnit? unit1, [NotNullWhen(true)] out AreaUnit? unit2)
        {
            return TryGetComponents<ElectricCurrentUnit, AreaUnit>(out unit1, out unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out ElectricCurrentUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
          return TryGetComponents<ElectricCurrentUnit, LengthUnit>(out unit1, out unit2);
        }

        static ICompositeUnit<ElectricCurrentUnit, LengthUnit> ICompositeUnit<ElectricCurrentUnit, LengthUnit>.CreateFrom(ElectricCurrentUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            ElectricCurrentUnit.IBaseElectricCurrentUnits<CompositeMagneticMomentUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositeMagneticMomentUnitBuilder Ampere => ElectricCurrentUnit.Ampere.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableMagneticMomentUnits<out TCompositeUnit> :
            ElectricCurrentUnit.IPrefixableBaseElectricCurrentUnits<CompositeMagneticMomentUnitBuilder>
        {
        }
    }
}