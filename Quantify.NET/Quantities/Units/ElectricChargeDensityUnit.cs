using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;
using CompositeElectricChargeDensityUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.ElectricChargeUnit,
    Quantify.NET.Quantities.Units.VolumeUnit,
    Quantify.NET.Quantities.Units.VolumeUnit.CompositeVolumeBuilder<
        Quantify.NET.Quantities.Units.ElectricChargeUnit,
        Quantify.NET.Quantities.Units.ElectricChargeDensityUnit>>;

using CompositeElectricChargeDensityUnitFromTimeBuilder = Quantify.NET.Quantities.Units.ElectricCurrentUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.TimeUnit,
        Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
                Quantify.NET.Quantities.Units.TimeUnit,
                Quantify.NET.Quantities.Units.ElectricCurrentUnit,
                Quantify.NET.Quantities.Units.LengthUnit,
                Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
                    Quantify.NET.Quantities.Units.TimeUnit,
                    Quantify.NET.Quantities.Units.ElectricCurrentUnit,
                    Quantify.NET.Quantities.Units.Base.Composition.CubedUnitBuilder<
                        Quantify.NET.Quantities.Units.TimeUnit,
                        Quantify.NET.Quantities.Units.ElectricCurrentUnit,
                        Quantify.NET.Quantities.Units.LengthUnit,
                        Quantify.NET.Quantities.Units.ElectricChargeDensityUnit>>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// The electric charge density is a measure of the electric charge per unit volume.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record ElectricChargeDensityUnit :
        ICompositeUnit<ElectricChargeUnit, VolumeUnit>, ElectricChargeUnit.IStaticElectricChargeUnits<CompositeElectricChargeDensityUnitBuilder>,
        ICompositeUnit<ElectricChargeUnit, LengthUnit>,
        ICompositeUnit<TimeUnit, ElectricCurrentUnit, LengthUnit>, TimeUnit.IStaticTimeUnits<CompositeElectricChargeDensityUnitFromTimeBuilder>
    {
        /// <inheritdoc />
        public static CompositeElectricChargeDensityUnitBuilder Coulomb { get; } = ElectricChargeUnit.Coulomb;

        /// <inheritdoc />
        public static CompositeElectricChargeDensityUnitBuilder Statcoulomb { get; } = ElectricChargeUnit.Statcoulomb;

        /// <inheritdoc />
        public static CompositeElectricChargeDensityUnitBuilder Franklin { get; } = ElectricChargeUnit.Franklin;

        /// <inheritdoc />
        public static CompositeElectricChargeDensityUnitBuilder ElementaryCharge { get; } = ElectricChargeUnit.ElementaryCharge;

        /// <inheritdoc />
        public static CompositeElectricChargeDensityUnitFromTimeBuilder Second { get; } = TimeUnit.Second;

        /// <inheritdoc />
        public static CompositeElectricChargeDensityUnitFromTimeBuilder Minute { get; } = TimeUnit.Minute;

        /// <inheritdoc />
        public static CompositeElectricChargeDensityUnitFromTimeBuilder Hour { get; } = TimeUnit.Hour;

        /// <inheritdoc />
        public static CompositeElectricChargeDensityUnitFromTimeBuilder Day { get; } = TimeUnit.Day;

        /// <inheritdoc />
        public static CompositeElectricChargeDensityUnitFromTimeBuilder Week { get; } = TimeUnit.Week;

        /// <inheritdoc />
        public static CompositeElectricChargeDensityUnitFromTimeBuilder Month { get; } = TimeUnit.Month;

        /// <inheritdoc />
        public static CompositeElectricChargeDensityUnitFromTimeBuilder Year { get; } = TimeUnit.Year;

        /// <inheritdoc />
        public static CompositeElectricChargeDensityUnitFromTimeBuilder Decade { get; } = TimeUnit.Decade;

        /// <inheritdoc />
        public static CompositeElectricChargeDensityUnitFromTimeBuilder Fortnight { get; } = TimeUnit.Fortnight;

        /// <inheritdoc />
        public static CompositeElectricChargeDensityUnitFromTimeBuilder Century { get; } = TimeUnit.Century;

        /// <inheritdoc />
        public static ElectricChargeDensityUnit SIBaseUnit { get; } = Second.Ampere.Per.Meter.Cubed;

        /// <inheritdoc />
        public static ElectricChargeDensityUnit BaseUnit { get; } = Coulomb.Per.Meter.Cubed;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: -3, time: 1, electricCurrent: 1);

        /// <summary>
        ///  Creates a new <see cref="ElectricChargeDensityUnit" /> from the given electric charge and length units.
        /// </summary>
        /// <param name="electricCharge"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static ElectricChargeDensityUnit CreateFrom(ElectricChargeUnit electricCharge, LengthUnit length)
        {
            return GetOrAddComposite(electricCharge, length, static (electricChargeUnit, lengthUnit) =>
            {
                var abbreviation = $"{electricChargeUnit.Abbreviation}·{lengthUnit.Abbreviation}⁻³";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(electricChargeUnit).Per(lengthUnit, 3).Build(unitName => new ElectricChargeDensityUnit(
                        abr,
                        unitName,
                        electricChargeUnit.FactorToBase / (lengthUnit.FactorToBase * lengthUnit.FactorToBase * lengthUnit.FactorToBase),
                        false)));
            });
        }

        /// <summary>
        ///  Creates a new <see cref="ElectricChargeDensityUnit" /> from the given electric charge and volume units.
        /// </summary>
        /// <param name="electricCharge"></param>
        /// <param name="volume"></param>
        /// <returns></returns>
        public static ElectricChargeDensityUnit CreateFrom(ElectricChargeUnit electricCharge, VolumeUnit volume)
        {
            return GetOrAddComposite(electricCharge, volume, static (electricChargeUnit, volumeUnit) =>
            {
                if (volumeUnit.TryGetLengthComponent(out var length))
                {
                    return CreateFrom(electricChargeUnit, length);
                }

                var abbreviation = $"{electricChargeUnit.Abbreviation}·{volumeUnit.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(electricChargeUnit).Per(volumeUnit).Build(unitName => new ElectricChargeDensityUnit(
                        abr,
                        unitName,
                        electricChargeUnit.FactorToBase / volumeUnit.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        ///   Creates a new <see cref="ElectricChargeDensityUnit" /> from the given time, electric current and length units.
        /// </summary>
        /// <param name="time"></param>
        /// <param name="electricCurrent"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static ElectricChargeDensityUnit CreateFrom(TimeUnit time, ElectricCurrentUnit electricCurrent, LengthUnit length)
        {
            return GetOrAddComposite(time, electricCurrent, length, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}·{component3.Abbreviation}⁻³";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).And(component2).Per(component3, 3).Build(unitName => new ElectricChargeDensityUnit(
                        abr,
                        unitName,
                        component1.FactorToBase * component2.FactorToBase / (component3.FactorToBase * component3.FactorToBase * component3.FactorToBase),
                        false)));
            });
        }

        /// <summary>
        ///    Creates a new <see cref="ElectricChargeDensityUnit" /> from the given time, electric current and volume units.
        /// </summary>
        /// <param name="time"></param>
        /// <param name="electricCurrent"></param>
        /// <param name="volume"></param>
        /// <returns></returns>
        public static ElectricChargeDensityUnit CreateFrom(TimeUnit time, ElectricCurrentUnit electricCurrent, VolumeUnit volume)
        {
            return GetOrAddComposite(time, electricCurrent, volume, static (component1, component2, component3) =>
            {
                if (component3.TryGetLengthComponent(out var length))
                {
                    return CreateFrom(component1, component2, length);
                }

                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}·{component3.Abbreviation}";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).And(component2).Per(component3).Build(unitName => new ElectricChargeDensityUnit(
                        abr,
                        unitName,
                        component1.FactorToBase * component2.FactorToBase / component3.FactorToBase,
                        false)));
            });
        }

        static ICompositeUnit<ElectricChargeUnit, LengthUnit> ICompositeUnit<ElectricChargeUnit, LengthUnit>.CreateFrom(ElectricChargeUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static ICompositeUnit<ElectricChargeUnit, VolumeUnit> ICompositeUnit<ElectricChargeUnit, VolumeUnit>.CreateFrom(ElectricChargeUnit unit1, VolumeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static ICompositeUnit<TimeUnit, ElectricCurrentUnit, LengthUnit> ICompositeUnit<TimeUnit, ElectricCurrentUnit, LengthUnit>.CreateFrom(TimeUnit unit1, ElectricCurrentUnit unit2, LengthUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        static ICompositeUnit<IntermediateComposedUnit<TimeUnit, ElectricCurrentUnit>, LengthUnit> ICompositeUnit<IntermediateComposedUnit<TimeUnit, ElectricCurrentUnit>, LengthUnit>.CreateFrom(IntermediateComposedUnit<TimeUnit, ElectricCurrentUnit> unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out ElectricChargeUnit? unit1, [NotNullWhen(true)] out VolumeUnit? unit2)
        {
            return TryGetComponents<ElectricChargeUnit, VolumeUnit>(out unit1, out unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out ElectricChargeUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<ElectricChargeUnit, LengthUnit>(out unit1, out unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out TimeUnit? unit1, [NotNullWhen(true)] out ElectricCurrentUnit? unit2, [NotNullWhen(true)] out LengthUnit? unit3)
        {
            return TryGetComponents<TimeUnit, ElectricCurrentUnit, LengthUnit>(out unit1, out unit2, out unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<TimeUnit, ElectricCurrentUnit>? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            if (TryGetComponents(out var time, out var current, out var length))
            {
                unit1 = new(time, current);
                unit2 = length;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            ElectricChargeUnit.IBaseElectricChargeUnits<CompositeElectricChargeDensityUnitBuilder>,
            TimeUnit.IBaseTimeUnits<CompositeElectricChargeDensityUnitFromTimeBuilder>
        {
            /// <inheritdoc />
            public CompositeElectricChargeDensityUnitFromTimeBuilder Minute => TimeUnit.Minute.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricChargeDensityUnitFromTimeBuilder Hour => TimeUnit.Hour.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricChargeDensityUnitFromTimeBuilder Day => TimeUnit.Day.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricChargeDensityUnitFromTimeBuilder Week => TimeUnit.Week.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricChargeDensityUnitFromTimeBuilder Month => TimeUnit.Month.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricChargeDensityUnitFromTimeBuilder Year => TimeUnit.Year.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricChargeDensityUnitFromTimeBuilder Decade => TimeUnit.Decade.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricChargeDensityUnitFromTimeBuilder Fortnight => TimeUnit.Fortnight.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricChargeDensityUnitFromTimeBuilder Century => TimeUnit.Century.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricChargeDensityUnitFromTimeBuilder Second => TimeUnit.Second.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricChargeDensityUnitBuilder Coulomb => ElectricChargeUnit.Coulomb.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricChargeDensityUnitBuilder Statcoulomb => ElectricChargeUnit.Statcoulomb.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricChargeDensityUnitBuilder Franklin => ElectricChargeUnit.Franklin.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricChargeDensityUnitBuilder ElementaryCharge => ElectricChargeUnit.ElementaryCharge.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixableElectricChargeDensityUnits<out TCompositeUnit> :
            ElectricChargeUnit.IPrefixableBaseElectricChargeUnits<CompositeElectricChargeDensityUnitBuilder>,
            TimeUnit.IPrefixableBaseTimeUnits<CompositeElectricChargeDensityUnitFromTimeBuilder>
        {

        }
    }
}
