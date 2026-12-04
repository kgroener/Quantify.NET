using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;

using CompositeElectricCurrentDensityUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.ElectricCurrentUnit,
    Quantify.NET.Quantities.Units.AreaUnit,
    Quantify.NET.Quantities.Units.AreaUnit.CompositeAreaBuilder<
        Quantify.NET.Quantities.Units.ElectricCurrentUnit,
            Quantify.NET.Quantities.Units.ElectricCurrentDensityUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Electric current density is the electric current per unit area.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record ElectricCurrentDensityUnit :
        ICompositeUnit<ElectricCurrentUnit, AreaUnit>, ElectricCurrentUnit.IStaticElectricCurrentUnits<CompositeElectricCurrentDensityUnitBuilder>,
        ICompositeUnit<ElectricCurrentUnit, LengthUnit>
    {
        /// <inheritdoc />
        public static CompositeElectricCurrentDensityUnitBuilder Ampere { get; } = ElectricCurrentUnit.Ampere;

        /// <inheritdoc />
        public static ElectricCurrentDensityUnit SIBaseUnit { get; } = Ampere.Per.Meter.Squared;

        /// <inheritdoc/>
        public static ElectricCurrentDensityUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(electricCurrent: 1, length: -2);

        /// <summary>
        /// Create a new ElectricCurrentDensityUnit from an ElectricCurrentUnit and an AreaUnit.
        /// </summary>
        /// <param name="electricCurrent"></param>
        /// <param name="area"></param>
        /// <returns></returns>
        public static ElectricCurrentDensityUnit CreateFrom(ElectricCurrentUnit electricCurrent, AreaUnit area)
        {
            return GetOrAddComposite(electricCurrent, area, static (electricCurrentUnit, areaUnit) =>
            {
                if (areaUnit.TryGetLengthComponent(out var length))
                {
                    return CreateFrom(electricCurrentUnit, length);
                }

                var abbreviation = $"{electricCurrentUnit.Abbreviation}·{areaUnit.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation, abr => UnitName.Of(electricCurrentUnit).Per(areaUnit).Build(unitName => new ElectricCurrentDensityUnit(
                    abr,
                    unitName,
                    electricCurrentUnit.FactorToBase / areaUnit.FactorToBase,
                    false)));
            });
        }

        /// <summary>
        /// Create a new ElectricCurrentDensityUnit from an ElectricCurrentUnit and a LengthUnit.
        /// </summary>
        /// <param name="electricCurrent"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static ElectricCurrentDensityUnit CreateFrom(ElectricCurrentUnit electricCurrent, LengthUnit length)
        {
            return GetOrAddComposite(electricCurrent, length, static (electricCurrentUnit, lengthUnit) =>
            {
                var abbreviation = $"{electricCurrentUnit.Abbreviation}·{lengthUnit.Abbreviation}⁻²";
                return GetOrAdd(abbreviation, abr => UnitName.Of(electricCurrentUnit).Per(lengthUnit, 2).Build(unitName => new ElectricCurrentDensityUnit(
                    abr,
                    unitName,
                    electricCurrentUnit.FactorToBase / (lengthUnit.FactorToBase * lengthUnit.FactorToBase),
                    false)));
            });
        }

        static ICompositeUnit<ElectricCurrentUnit, AreaUnit> ICompositeUnit<ElectricCurrentUnit, AreaUnit>.CreateFrom(ElectricCurrentUnit unit1, AreaUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static ICompositeUnit<ElectricCurrentUnit, LengthUnit> ICompositeUnit<ElectricCurrentUnit, LengthUnit>.CreateFrom(ElectricCurrentUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out ElectricCurrentUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<ElectricCurrentUnit, LengthUnit>(out unit1, out unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out ElectricCurrentUnit? unit1, [NotNullWhen(true)] out AreaUnit? unit2)
        {
            return TryGetComponents<ElectricCurrentUnit, AreaUnit>(out unit1, out unit2);
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            ElectricCurrentUnit.IBaseElectricCurrentUnits<CompositeElectricCurrentDensityUnitBuilder>
        {
            /// <inheritdoc />
            public CompositeElectricCurrentDensityUnitBuilder Ampere => ElectricCurrentUnit.Ampere.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixableElectricCurrentDensityUnits<out TCompositeUnit> :
            ElectricCurrentUnit.IPrefixableBaseElectricCurrentUnits<CompositeElectricCurrentDensityUnitBuilder>
        { }

    }
}
