using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base;
using System.Diagnostics.CodeAnalysis;
using CompositeElectricalConductanceUnitFromTimeUnitBuilder =
    Quantify.NET.Quantities.Units.Base.Composition.CubedUnitBuilder<
        Quantify.NET.Quantities.Units.TimeUnit,
        Quantify.NET.Quantities.Units.ElectricCurrentUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.TimeUnit,
        Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
            Quantify.NET.Quantities.Units.TimeUnit,
            Quantify.NET.Quantities.Units.ElectricCurrentUnit,
            Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
                Quantify.NET.Quantities.Units.TimeUnit,
                Quantify.NET.Quantities.Units.ElectricCurrentUnit,
                Quantify.NET.Quantities.Units.MassUnit,
                Quantify.NET.Quantities.Units.MassUnit.CompositeUnitBuilder<
                    Quantify.NET.Quantities.Units.TimeUnit,
                    Quantify.NET.Quantities.Units.ElectricCurrentUnit,
                    Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
                        Quantify.NET.Quantities.Units.TimeUnit,
                        Quantify.NET.Quantities.Units.ElectricCurrentUnit,
                        Quantify.NET.Quantities.Units.MassUnit,
                        Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
                            Quantify.NET.Quantities.Units.TimeUnit,
                            Quantify.NET.Quantities.Units.ElectricCurrentUnit,
                            Quantify.NET.Quantities.Units.MassUnit,
                            Quantify.NET.Quantities.Units.LengthUnit,
                            Quantify.NET.Quantities.Units.ElectricalConductanceUnit>>>>>>>;
using Quantify.NET.Attributes;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// The electrical conductance of an object is a measure of its ability to conduct an electric current.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record ElectricalConductanceUnit :
       ICompositeUnit<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit>,
       ICompositeUnit<TimeUnit, ElectricCurrentUnit, MassUnit, LengthUnit>, TimeUnit.IStaticTimeUnits<CompositeElectricalConductanceUnitFromTimeUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositeElectricalConductanceUnitFromTimeUnitBuilder Second { get; } = TimeUnit.Second;

        /// <inheritdoc/>
        public static CompositeElectricalConductanceUnitFromTimeUnitBuilder Minute { get; } = TimeUnit.Minute;

        /// <inheritdoc/>
        public static CompositeElectricalConductanceUnitFromTimeUnitBuilder Hour { get; } = TimeUnit.Hour;

        /// <inheritdoc/>
        public static CompositeElectricalConductanceUnitFromTimeUnitBuilder Day { get; } = TimeUnit.Day;

        /// <inheritdoc/>
        public static CompositeElectricalConductanceUnitFromTimeUnitBuilder Week { get; } = TimeUnit.Week;

        /// <inheritdoc/>
        public static CompositeElectricalConductanceUnitFromTimeUnitBuilder Month { get; } = TimeUnit.Month;

        /// <inheritdoc/>
        public static CompositeElectricalConductanceUnitFromTimeUnitBuilder Year { get; } = TimeUnit.Year;

        /// <inheritdoc/>
        public static CompositeElectricalConductanceUnitFromTimeUnitBuilder Decade { get; } = TimeUnit.Decade;

        /// <inheritdoc/>
        public static CompositeElectricalConductanceUnitFromTimeUnitBuilder Fortnight { get; } = TimeUnit.Fortnight;

        /// <inheritdoc/>
        public static CompositeElectricalConductanceUnitFromTimeUnitBuilder Century { get; } = TimeUnit.Century;

        /// <summary>
        /// Mho is the reciprocal form of Ohm
        /// </summary>
        [Prefixable]
        public static ElectricalConductanceUnit Mho { get; } = new("℧", "mho", 1, true);

        /// <summary>
        /// Siemens is the SI derived unit of electrical conductance
        /// </summary>
        [Prefixable]
        public static ElectricalConductanceUnit Siemens { get; } = new("S", "siemens", 1, true);

        /// <inheritdoc />
        public static ElectricalConductanceUnit SIBaseUnit { get; } = Second.Cubed.Ampere.Squared.Per.Kilo.Gram.Meter.Squared;

        /// <inheritdoc />
        public static ElectricalConductanceUnit BaseUnit { get; } = Siemens;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: -1, length: -2, time: 3, electricCurrent: 2);

        /// <summary>
        /// Creates a new <see cref="ElectricalConductanceUnit" /> from the given mass, length, time, and electric current units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <param name="electricCurrent"></param>
        /// <returns></returns>
        public static ElectricalConductanceUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time, ElectricCurrentUnit electricCurrent)
        {
            return GetOrAddComposite(mass, length, time, electricCurrent, static (component1, component2, component3, component4) =>
            {
                var abbreviation = $"{component3.Abbreviation}³.{component4.Abbreviation}².{component1.Abbreviation}⁻¹.{component2.Abbreviation}⁻²";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component3, 3).And(component4, 2).Per(component1).And(component2, 2).Build(unitName => new ElectricalConductanceUnit(
                        abr,
                        unitName,
                        component3.FactorToBase * component3.FactorToBase * component3.FactorToBase * component4.FactorToBase * component4.FactorToBase / (component1.FactorToBase * component2.FactorToBase * component2.FactorToBase),
                        false)));
            });
        }

        /// <summary>
        /// Creates a conductance unit using the time, electric current, mass, and length argument order.
        /// </summary>
        /// <param name="time"></param>
        /// <param name="electricCurrent"></param>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static ElectricalConductanceUnit CreateFrom(TimeUnit time, ElectricCurrentUnit electricCurrent, MassUnit mass, LengthUnit length)
        {
            return CreateFrom(mass, length, time, electricCurrent);
        }

        static ICompositeUnit<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit> ICompositeUnit<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit>.CreateFrom(MassUnit unit1, LengthUnit unit2, TimeUnit unit3, ElectricCurrentUnit unit4)
        {
            return CreateFrom(unit1, unit2, unit3, unit4);
        }

        static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>, ElectricCurrentUnit> ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>, ElectricCurrentUnit>.CreateFrom(IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit> unit1, ElectricCurrentUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit1.Unit3, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3, [NotNullWhen(true)] out ElectricCurrentUnit? unit4)
        {
            return TryGetComponents<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit>(out unit1, out unit2, out unit3, out unit4);
        }

        bool ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>, ElectricCurrentUnit>.TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>? unit1, [NotNullWhen(true)] out ElectricCurrentUnit? unit2)
        {
            if (TryGetComponents(out var mass, out var length, out var time, out var electricCurrent))
            {
                unit1 = new IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>(mass, length, time);
                unit2 = electricCurrent;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        static ICompositeUnit<TimeUnit, ElectricCurrentUnit, MassUnit, LengthUnit> ICompositeUnit<TimeUnit, ElectricCurrentUnit, MassUnit, LengthUnit>.CreateFrom(TimeUnit unit1, ElectricCurrentUnit unit2, MassUnit unit3, LengthUnit unit4)
        {
            return CreateFrom(unit3, unit4, unit1, unit2);
        }

        static ICompositeUnit<IntermediateComposedUnit<TimeUnit, ElectricCurrentUnit, MassUnit>, LengthUnit> ICompositeUnit<IntermediateComposedUnit<TimeUnit, ElectricCurrentUnit, MassUnit>, LengthUnit>.CreateFrom(IntermediateComposedUnit<TimeUnit, ElectricCurrentUnit, MassUnit> unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1.Unit3, unit2, unit1.Unit1, unit1.Unit2);
        }

        /// <inheritdoc/>
        bool ICompositeUnit<TimeUnit, ElectricCurrentUnit, MassUnit, LengthUnit>.TryGetComponents([NotNullWhen(true)] out TimeUnit? unit1, [NotNullWhen(true)] out ElectricCurrentUnit? unit2, [NotNullWhen(true)] out MassUnit? unit3, [NotNullWhen(true)] out LengthUnit? unit4)
        {
            if (TryGetComponents(out var mass, out var length, out var time, out var electricCurrent))
            {
                unit1 = time;
                unit2 = electricCurrent;
                unit3 = mass;
                unit4 = length;
                return true;
            }

            unit1 = null;
            unit2 = null;
            unit3 = null;
            unit4 = null;
            return false;
        }

        bool ICompositeUnit<IntermediateComposedUnit<TimeUnit, ElectricCurrentUnit, MassUnit>, LengthUnit>.TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<TimeUnit, ElectricCurrentUnit, MassUnit>? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            if (TryGetComponents<TimeUnit, ElectricCurrentUnit, MassUnit, LengthUnit>(out var time, out var electricCurrent, out var mass, out var length))
            {
                unit1 = new IntermediateComposedUnit<TimeUnit, ElectricCurrentUnit, MassUnit>(time, electricCurrent, mass);
                unit2 = length;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            TimeUnit.IBaseTimeUnits<CompositeElectricalConductanceUnitFromTimeUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositeElectricalConductanceUnitFromTimeUnitBuilder Minute => TimeUnit.Minute.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricalConductanceUnitFromTimeUnitBuilder Hour => TimeUnit.Hour.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricalConductanceUnitFromTimeUnitBuilder Day => TimeUnit.Day.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricalConductanceUnitFromTimeUnitBuilder Week => TimeUnit.Week.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricalConductanceUnitFromTimeUnitBuilder Month => TimeUnit.Month.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricalConductanceUnitFromTimeUnitBuilder Year => TimeUnit.Year.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricalConductanceUnitFromTimeUnitBuilder Decade => TimeUnit.Decade.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricalConductanceUnitFromTimeUnitBuilder Fortnight => TimeUnit.Fortnight.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricalConductanceUnitFromTimeUnitBuilder Century => TimeUnit.Century.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricalConductanceUnitFromTimeUnitBuilder Second => TimeUnit.Second.GetPrefixedUnit(_prefix);
        }


        partial interface IPrefixableElectricalConductanceUnits<out TCompositeUnit> :
            TimeUnit.IPrefixableBaseTimeUnits<CompositeElectricalConductanceUnitFromTimeUnitBuilder>
        {
        }

    }
}
