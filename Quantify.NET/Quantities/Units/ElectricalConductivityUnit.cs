using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;

using CompositeElectricalConductivityUnitFromTimeUnitBuilder =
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
                        Quantify.NET.Quantities.Units.Base.Composition.CubedUnitBuilder<
                            Quantify.NET.Quantities.Units.TimeUnit,
                            Quantify.NET.Quantities.Units.ElectricCurrentUnit,
                            Quantify.NET.Quantities.Units.MassUnit,
                            Quantify.NET.Quantities.Units.LengthUnit,
                            Quantify.NET.Quantities.Units.ElectricalConductivityUnit>>>>>>>;

using CompositeElectricalConductivityUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.ElectricalConductanceUnit,
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.ElectricalConductanceUnit,
        Quantify.NET.Quantities.Units.ElectricalConductivityUnit>>;


namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// The electrical conductivity of a material is a measure of its ability to conduct an electric current per unit of length.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record ElectricalConductivityUnit :
       ICompositeUnit<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit>,
       ICompositeUnit<TimeUnit, ElectricCurrentUnit, MassUnit, LengthUnit>, TimeUnit.IStaticTimeUnits<CompositeElectricalConductivityUnitFromTimeUnitBuilder>,
         ICompositeUnit<ElectricalConductanceUnit, LengthUnit>, ElectricalConductanceUnit.IStaticElectricalConductanceUnits<CompositeElectricalConductivityUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositeElectricalConductivityUnitFromTimeUnitBuilder Second { get; } = TimeUnit.Second;

        /// <inheritdoc/>
        public static CompositeElectricalConductivityUnitFromTimeUnitBuilder Minute { get; } = TimeUnit.Minute;

        /// <inheritdoc/>
        public static CompositeElectricalConductivityUnitFromTimeUnitBuilder Hour { get; } = TimeUnit.Hour;

        /// <inheritdoc/>
        public static CompositeElectricalConductivityUnitFromTimeUnitBuilder Day { get; } = TimeUnit.Day;

        /// <inheritdoc/>
        public static CompositeElectricalConductivityUnitFromTimeUnitBuilder Week { get; } = TimeUnit.Week;

        /// <inheritdoc/>
        public static CompositeElectricalConductivityUnitFromTimeUnitBuilder Month { get; } = TimeUnit.Month;

        /// <inheritdoc/>
        public static CompositeElectricalConductivityUnitFromTimeUnitBuilder Year { get; } = TimeUnit.Year;

        /// <inheritdoc/>
        public static CompositeElectricalConductivityUnitFromTimeUnitBuilder Decade { get; } = TimeUnit.Decade;

        /// <inheritdoc/>
        public static CompositeElectricalConductivityUnitFromTimeUnitBuilder Fortnight { get; } = TimeUnit.Fortnight;

        /// <inheritdoc/>
        public static CompositeElectricalConductivityUnitFromTimeUnitBuilder Century { get; } = TimeUnit.Century;

        /// <inheritdoc/>
        public static CompositeElectricalConductivityUnitBuilder Mho { get; } = ElectricalConductanceUnit.Mho;

        /// <inheritdoc/>
        public static CompositeElectricalConductivityUnitBuilder Siemens { get; } = ElectricalConductanceUnit.Siemens;

        /// <inheritdoc />
        public static ElectricalConductivityUnit SIBaseUnit { get; } = Second.Cubed.Ampere.Squared.Per.Kilo.Gram.Meter.Cubed;

        /// <inheritdoc />
        public static ElectricalConductivityUnit BaseUnit { get; } = Siemens.Per.Meter;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: -1, length: -3, time: 3, electricCurrent: 2);


        /// <summary>
        /// Creates a new <see cref="ElectricalConductivityUnit" /> from the given mass, length, time, and electric current units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <param name="electricCurrent"></param>
        /// <returns></returns>
        public static ElectricalConductivityUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time, ElectricCurrentUnit electricCurrent)
        {
            return GetOrAddComposite(mass, length, time, electricCurrent, static (component1, component2, component3, component4) =>
            {
                var abbreviation = $"{component3.Abbreviation}³.{component4.Abbreviation}².{component1.Abbreviation}⁻¹.{component2.Abbreviation}⁻³";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component3, 3).And(component4, 2).Per(component1).And(component2, 3).Build(unitName => new ElectricalConductivityUnit(
                        abr,
                        unitName,
                        component3.FactorToBase * component3.FactorToBase * component3.FactorToBase * component4.FactorToBase * component4.FactorToBase / (component1.FactorToBase * component2.FactorToBase * component2.FactorToBase * component2.FactorToBase),
                        false)));
            });
        }

        /// <summary>
        /// Creates a conductivity unit using the time, electric current, mass, and length argument order.
        /// </summary>
        /// <param name="time"></param>
        /// <param name="electricCurrent"></param>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static ElectricalConductivityUnit CreateFrom(TimeUnit time, ElectricCurrentUnit electricCurrent, MassUnit mass, LengthUnit length)
        {
            return CreateFrom(mass, length, time, electricCurrent);
        }

        /// <summary>
        ///    Creates a new <see cref="ElectricalConductivityUnit" /> from the given electrical conductance and length units
        /// </summary>
        /// <param name="electricalConductance"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static ElectricalConductivityUnit CreateFrom(ElectricalConductanceUnit electricalConductance, LengthUnit length)
        {
            return GetOrAddComposite(electricalConductance, length, static (electricalConductanceUnit, lengthUnit) =>
            {
                var abbreviation = $"{electricalConductanceUnit.Abbreviation}.{lengthUnit.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(electricalConductanceUnit).Per(lengthUnit).Build(unitName => new ElectricalConductivityUnit(
                        abr,
                        unitName,
                        electricalConductanceUnit.FactorToBase / lengthUnit.FactorToBase,
                        false)));
            });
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

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out ElectricalConductanceUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<ElectricalConductanceUnit, LengthUnit>(out unit1, out unit2);
        }

        static ICompositeUnit<ElectricalConductanceUnit, LengthUnit> ICompositeUnit<ElectricalConductanceUnit, LengthUnit>.CreateFrom(ElectricalConductanceUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            TimeUnit.IBaseTimeUnits<CompositeElectricalConductivityUnitFromTimeUnitBuilder>,
            ElectricalConductanceUnit.IBaseElectricalConductanceUnits<CompositeElectricalConductivityUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositeElectricalConductivityUnitFromTimeUnitBuilder Minute => TimeUnit.Minute.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricalConductivityUnitFromTimeUnitBuilder Hour => TimeUnit.Hour.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricalConductivityUnitFromTimeUnitBuilder Day => TimeUnit.Day.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricalConductivityUnitFromTimeUnitBuilder Week => TimeUnit.Week.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricalConductivityUnitFromTimeUnitBuilder Month => TimeUnit.Month.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricalConductivityUnitFromTimeUnitBuilder Year => TimeUnit.Year.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricalConductivityUnitFromTimeUnitBuilder Decade => TimeUnit.Decade.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricalConductivityUnitFromTimeUnitBuilder Fortnight => TimeUnit.Fortnight.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricalConductivityUnitFromTimeUnitBuilder Century => TimeUnit.Century.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricalConductivityUnitFromTimeUnitBuilder Second => TimeUnit.Second.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricalConductivityUnitBuilder Mho => ElectricalConductanceUnit.Mho.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricalConductivityUnitBuilder Siemens => ElectricalConductanceUnit.Siemens.GetPrefixedUnit(_prefix);
        }


        partial interface IPrefixableElectricalConductivityUnits<out TCompositeUnit> :
            TimeUnit.IPrefixableBaseTimeUnits<CompositeElectricalConductivityUnitFromTimeUnitBuilder>,
            ElectricalConductanceUnit.IPrefixableBaseElectricalConductanceUnits<CompositeElectricalConductivityUnitBuilder>
        {
        }

    }
}
