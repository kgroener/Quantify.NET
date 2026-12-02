
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;
using CompositeElectricDisplacementFieldUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.ElectricChargeUnit,
    Quantify.NET.Quantities.Units.AreaUnit,
    Quantify.NET.Quantities.Units.AreaUnit.CompositeAreaBuilder<
        Quantify.NET.Quantities.Units.ElectricChargeUnit,
        Quantify.NET.Quantities.Units.ElectricDisplacementFieldUnit>>;

using CompositeElectricDisplacementFieldUnitFromElectricCurrentBuilder = Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.ElectricCurrentUnit,
    Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
        Quantify.NET.Quantities.Units.ElectricCurrentUnit,
        Quantify.NET.Quantities.Units.TimeUnit,
        Quantify.NET.Quantities.Units.AreaUnit,
        Quantify.NET.Quantities.Units.AreaUnit.CompositeAreaBuilder<
            Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
            Quantify.NET.Quantities.Units.ElectricCurrentUnit,
            Quantify.NET.Quantities.Units.TimeUnit>,
            Quantify.NET.Quantities.Units.ElectricDisplacementFieldUnit>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    ///     The electric displacement field, also called electric flux density, is a vector field that appears in Maxwell's equations. It accounts for the electromagnetic effects of polarization and that of an electric field, combining the two in an auxiliary field.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record ElectricDisplacementFieldUnit :
        ICompositeUnit<ElectricChargeUnit, AreaUnit>, ElectricChargeUnit.IStaticElectricChargeUnits<CompositeElectricDisplacementFieldUnitBuilder>,
        ICompositeUnit<ElectricChargeUnit, LengthUnit>,
        ICompositeUnit<ElectricCurrentUnit, TimeUnit, AreaUnit>, ElectricCurrentUnit.IStaticElectricCurrentUnits<CompositeElectricDisplacementFieldUnitFromElectricCurrentBuilder>,
        ICompositeUnit<ElectricCurrentUnit, TimeUnit, LengthUnit>

    {
        /// <inheritdoc/>
        public static CompositeElectricDisplacementFieldUnitFromElectricCurrentBuilder Ampere { get; } = ElectricCurrentUnit.Ampere;

        /// <inheritdoc/>
        public static CompositeElectricDisplacementFieldUnitBuilder Coulomb { get; } = ElectricChargeUnit.Coulomb;

        /// <inheritdoc/>
        public static CompositeElectricDisplacementFieldUnitBuilder Statcoulomb { get; } = ElectricChargeUnit.Statcoulomb;

        /// <inheritdoc/>
        public static CompositeElectricDisplacementFieldUnitBuilder Franklin { get; } = ElectricChargeUnit.Franklin;

        /// <inheritdoc/>
        public static CompositeElectricDisplacementFieldUnitBuilder ElementaryCharge { get; } = ElectricChargeUnit.ElementaryCharge;

        /// <inheritdoc />
        public static ElectricDisplacementFieldUnit SIBaseUnit { get; } = Ampere.Second.Per.Meter.Squared;

        /// <inheritdoc />
        public static ElectricDisplacementFieldUnit BaseUnit { get; } = Coulomb.Per.Meter.Squared;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: -2, time: 1, electricCurrent: 1);

        /// <summary>
        ///    Creates a new <see cref="ElectricDisplacementFieldUnit" /> from the given electric charge and length units.
        /// </summary>
        /// <param name="electricCharge"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static ElectricDisplacementFieldUnit CreateFrom(ElectricChargeUnit electricCharge, LengthUnit length)
        {
            return GetOrAddComposite(electricCharge, length, static (electricChargeUnit, lengthUnit) =>
            {
                var abbreviation = $"{electricChargeUnit.Abbreviation}.{lengthUnit.Abbreviation}⁻²";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(electricChargeUnit).Per(lengthUnit, 2).Build(unitName => new ElectricDisplacementFieldUnit(
                        abr,
                        unitName,
                        electricChargeUnit.FactorToBase / (lengthUnit.FactorToBase * lengthUnit.FactorToBase),
                        false)));
            });
        }

        /// <summary>
        ///   Creates a new <see cref="ElectricDisplacementFieldUnit" /> from the given electric charge and area units.
        /// </summary>
        /// <param name="electricCharge"></param>
        /// <param name="area"></param>
        /// <returns></returns>
        public static ElectricDisplacementFieldUnit CreateFrom(ElectricChargeUnit electricCharge, AreaUnit area)
        {
            return GetOrAddComposite(electricCharge, area, static (electricChargeUnit, areaUnit) =>
            {
                if (areaUnit.TryGetLengthComponent(out var length))
                {
                    return CreateFrom(electricChargeUnit, length);
                }

                var abbreviation = $"{electricChargeUnit.Abbreviation}.{areaUnit.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(electricChargeUnit).Per(areaUnit).Build(unitName => new ElectricDisplacementFieldUnit(
                        abr,
                        unitName,
                        electricChargeUnit.FactorToBase / areaUnit.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        ///   Creates a new <see cref="ElectricDisplacementFieldUnit" /> from the given electric current, time, and length units.
        /// </summary>
        /// <param name="electricCurrent"></param>
        /// <param name="time"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static ElectricDisplacementFieldUnit CreateFrom(ElectricCurrentUnit electricCurrent, TimeUnit time, LengthUnit length)
        {
            return GetOrAddComposite(electricCurrent, time, length, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}.{component2.Abbreviation}.{component3.Abbreviation}⁻²";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).And(component2).Per(component3, 2).Build(unitName => new ElectricDisplacementFieldUnit(
                        abr,
                        unitName,
                        component1.FactorToBase * component2.FactorToBase / (component3.FactorToBase * component3.FactorToBase),
                        false)));
            });
        }

        /// <summary>
        ///  Creates a new <see cref="ElectricDisplacementFieldUnit" /> from the given electric current, time, and area units.
        /// </summary>
        /// <param name="electricCurrent"></param>
        /// <param name="time"></param>
        /// <param name="area"></param>
        /// <returns></returns>
        public static ElectricDisplacementFieldUnit CreateFrom(ElectricCurrentUnit electricCurrent, TimeUnit time, AreaUnit area)
        {
            return GetOrAddComposite(electricCurrent, time, area, static (component1, component2, component3) =>
            {
                if (component3.TryGetLengthComponent(out var length))
                {
                    return CreateFrom(component1, component2, length);
                }

                var abbreviation = $"{component1.Abbreviation}.{component2.Abbreviation}.{component3.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).And(component2).Per(component3).Build(unitName => new ElectricDisplacementFieldUnit(
                        abr,
                        unitName,
                        component1.FactorToBase * component2.FactorToBase / component3.FactorToBase,
                        false)));
            });
        }

        static ICompositeUnit<ElectricChargeUnit, AreaUnit> ICompositeUnit<ElectricChargeUnit, AreaUnit>.CreateFrom(ElectricChargeUnit unit1, AreaUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static ICompositeUnit<ElectricChargeUnit, LengthUnit> ICompositeUnit<ElectricChargeUnit, LengthUnit>.CreateFrom(ElectricChargeUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static ICompositeUnit<ElectricCurrentUnit, TimeUnit, AreaUnit> ICompositeUnit<ElectricCurrentUnit, TimeUnit, AreaUnit>.CreateFrom(ElectricCurrentUnit unit1, TimeUnit unit2, AreaUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        static ICompositeUnit<IntermediateComposedUnit<ElectricCurrentUnit, TimeUnit>, AreaUnit> ICompositeUnit<IntermediateComposedUnit<ElectricCurrentUnit, TimeUnit>, AreaUnit>.CreateFrom(IntermediateComposedUnit<ElectricCurrentUnit, TimeUnit> unit1, AreaUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        static ICompositeUnit<ElectricCurrentUnit, TimeUnit, LengthUnit> ICompositeUnit<ElectricCurrentUnit, TimeUnit, LengthUnit>.CreateFrom(ElectricCurrentUnit unit1, TimeUnit unit2, LengthUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        static ICompositeUnit<IntermediateComposedUnit<ElectricCurrentUnit, TimeUnit>, LengthUnit> ICompositeUnit<IntermediateComposedUnit<ElectricCurrentUnit, TimeUnit>, LengthUnit>.CreateFrom(IntermediateComposedUnit<ElectricCurrentUnit, TimeUnit> unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out ElectricChargeUnit? unit1, [NotNullWhen(true)] out AreaUnit? unit2)
        {
            return TryGetComponents<ElectricChargeUnit, AreaUnit>(out unit1, out unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out ElectricChargeUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<ElectricChargeUnit, LengthUnit>(out unit1, out unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out ElectricCurrentUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2, [NotNullWhen(true)] out AreaUnit? unit3)
        {
            return TryGetComponents<ElectricCurrentUnit, TimeUnit, AreaUnit>(out unit1, out unit2, out unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<ElectricCurrentUnit, TimeUnit>? unit1, [NotNullWhen(true)] out AreaUnit? unit2)
        {
            if (TryGetComponents<ElectricCurrentUnit, TimeUnit, AreaUnit>(out var electricCurrent, out var time, out var area))
            {
                unit1 = new IntermediateComposedUnit<ElectricCurrentUnit, TimeUnit>(electricCurrent, time);
                unit2 = area;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out ElectricCurrentUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2, [NotNullWhen(true)] out LengthUnit? unit3)
        {
            return TryGetComponents<ElectricCurrentUnit, TimeUnit, LengthUnit>(out unit1, out unit2, out unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<ElectricCurrentUnit, TimeUnit>? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            if (TryGetComponents<ElectricCurrentUnit, TimeUnit, LengthUnit>(out var electricCurrent, out var time, out var length))
            {
                unit1 = new IntermediateComposedUnit<ElectricCurrentUnit, TimeUnit>(electricCurrent, time);
                unit2 = length;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            ElectricChargeUnit.IBaseElectricChargeUnits<CompositeElectricDisplacementFieldUnitBuilder>,
            ElectricCurrentUnit.IBaseElectricCurrentUnits<CompositeElectricDisplacementFieldUnitFromElectricCurrentBuilder>
        {
            /// <inheritdoc/>
            public CompositeElectricDisplacementFieldUnitFromElectricCurrentBuilder Ampere => ElectricCurrentUnit.Ampere.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricDisplacementFieldUnitBuilder Coulomb => ElectricChargeUnit.Coulomb.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricDisplacementFieldUnitBuilder Statcoulomb => ElectricChargeUnit.Statcoulomb.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricDisplacementFieldUnitBuilder Franklin => ElectricChargeUnit.Franklin.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricDisplacementFieldUnitBuilder ElementaryCharge => ElectricChargeUnit.ElementaryCharge.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixableElectricDisplacementFieldUnits<out TCompositeUnit> :
            ElectricChargeUnit.IPrefixableBaseElectricChargeUnits<CompositeElectricDisplacementFieldUnitBuilder>,
            ElectricCurrentUnit.IPrefixableBaseElectricCurrentUnits<CompositeElectricDisplacementFieldUnitFromElectricCurrentBuilder>
        {

        }
    }
}
