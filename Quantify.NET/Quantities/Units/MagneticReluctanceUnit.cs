using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositeMagneticReluctanceUnitFromTimeUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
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
                            Quantify.NET.Quantities.Units.MagneticReluctanceUnit>>>>>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Magnetic reluctance is a measure of the opposition that a magnetic circuit presents to the passage of magnetic flux.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record MagneticReluctanceUnit :
        ICompositeUnit<None, InductanceUnit>,
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit>,
        ICompositeUnit<TimeUnit, ElectricCurrentUnit, MassUnit, LengthUnit>,
        TimeUnit.IStaticTimeUnits<CompositeMagneticReluctanceUnitFromTimeUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositeMagneticReluctanceUnitFromTimeUnitBuilder Second { get; } = TimeUnit.Second;
        /// <inheritdoc/>
        public static CompositeMagneticReluctanceUnitFromTimeUnitBuilder Minute { get; } = TimeUnit.Minute;
        /// <inheritdoc/>
        public static CompositeMagneticReluctanceUnitFromTimeUnitBuilder Hour { get; } = TimeUnit.Hour;
        /// <inheritdoc/>
        public static CompositeMagneticReluctanceUnitFromTimeUnitBuilder Day { get; } = TimeUnit.Day;
        /// <inheritdoc/>
        public static CompositeMagneticReluctanceUnitFromTimeUnitBuilder Week { get; } = TimeUnit.Week;
        /// <inheritdoc/>
        public static CompositeMagneticReluctanceUnitFromTimeUnitBuilder Month { get; } = TimeUnit.Month;
        /// <inheritdoc/>
        public static CompositeMagneticReluctanceUnitFromTimeUnitBuilder Year { get; } = TimeUnit.Year;
        /// <inheritdoc/>
        public static CompositeMagneticReluctanceUnitFromTimeUnitBuilder Decade { get; } = TimeUnit.Decade;
        /// <inheritdoc/>
        public static CompositeMagneticReluctanceUnitFromTimeUnitBuilder Fortnight { get; } = TimeUnit.Fortnight;
        /// <inheritdoc/>
        public static CompositeMagneticReluctanceUnitFromTimeUnitBuilder Century { get; } = TimeUnit.Century;

        /// <summary>
        /// Gets a builder for creating composite inductance units expressed per magnetic reluctance unit.
        /// </summary>
        public static InductanceUnit.CompositeUnitBuilder<None, MagneticReluctanceUnit> Per { get; } = InductanceUnit.CompositeUnitBuilder<None, MagneticReluctanceUnit>.Create(None.SIBaseUnit);

        /// <inheritdoc/>
        public static MagneticReluctanceUnit SIBaseUnit { get; } = Second.Squared.Ampere.Squared.Per.Kilo.Gram.Meter.Squared;

        /// <inheritdoc/>
        public static MagneticReluctanceUnit BaseUnit { get; } = Per.Henry;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(mass: -1, length: -2, time: 2, electricCurrent: 2);

        /// <summary>
        /// Creates a new instance of <see cref="MagneticReluctanceUnit"/> that represents the reciprocal of the
        /// specified inductance unit.
        /// </summary>
        /// <remarks>This method is useful for converting between inductance and magnetic reluctance
        /// units, as they are mathematical reciprocals. The resulting unit will have an abbreviation and name derived
        /// from the provided inductance unit.</remarks>
        /// <param name="inductance">The inductance unit from which to derive the magnetic reluctance unit. Cannot be null.</param>
        /// <returns>A <see cref="MagneticReluctanceUnit"/> corresponding to the reciprocal of the given inductance unit.</returns>
        public static MagneticReluctanceUnit CreateFrom(InductanceUnit inductance)
        {
            if (inductance.TryGetComponents(out var mass, out var length, out var time, out var electricCurrent))
            {
                return CreateFrom(mass, length, time, electricCurrent);
            }

            var abbreviation = $"{inductance.Abbreviation}⁻¹";
            return GetOrAdd(abbreviation, 
                abr => UnitName.Per(inductance).Build(unitName => new MagneticReluctanceUnit(
                    abr, 
                    unitName, 
                    1 / inductance.FactorToBase,
                    false)));
        }

        /// <summary>
        /// Creates a new instance of <see cref="MagneticReluctanceUnit"/> from the given mass, length, time, and electric current units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <param name="electricCurrent"></param>
        /// <returns></returns>
        public static MagneticReluctanceUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time, ElectricCurrentUnit electricCurrent)
        {
            return GetOrAddComposite(mass, length, time, electricCurrent, static (component1, component2, component3, component4) =>
            {
                var abbreviation = $"{component3.Abbreviation}².{component4.Abbreviation}².{component1.Abbreviation}⁻¹.{component2.Abbreviation}⁻²";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component3, 2).And(component4, 2).Per(component1).And(component2, 2).Build(unitName => new MagneticReluctanceUnit(
                        abr,
                        unitName,
                        (component3.FactorToBase * component3.FactorToBase * component4.FactorToBase * component4.FactorToBase) / (component1.FactorToBase * component2.FactorToBase * component2.FactorToBase),
                        false)));
            });
        }

        /// <summary>
        /// Creates a magnetic reluctance unit using the time, electric current, mass, and length argument order.
        /// </summary>
        /// <param name="time"></param>
        /// <param name="electricCurrent"></param>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static MagneticReluctanceUnit CreateFrom(TimeUnit time, ElectricCurrentUnit electricCurrent, MassUnit mass, LengthUnit length)
        {
            return CreateFrom(mass, length, time, electricCurrent);
        }

        static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>, ElectricCurrentUnit> ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>, ElectricCurrentUnit>.CreateFrom(IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit> unit1, ElectricCurrentUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit1.Unit3, unit2);
        }

        /// <inheritdoc/>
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

        static ICompositeUnit<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit> ICompositeUnit<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit>.CreateFrom(MassUnit unit1, LengthUnit unit2, TimeUnit unit3, ElectricCurrentUnit unit4)
        {
            return CreateFrom(unit1, unit2, unit3, unit4);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3, [NotNullWhen(true)] out ElectricCurrentUnit? unit4)
        {
            return TryGetComponents<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit>(out unit1, out unit2, out unit3, out unit4);
        }

        static ICompositeUnit<IntermediateComposedUnit<TimeUnit, ElectricCurrentUnit, MassUnit>, LengthUnit> ICompositeUnit<IntermediateComposedUnit<TimeUnit, ElectricCurrentUnit, MassUnit>, LengthUnit>.CreateFrom(IntermediateComposedUnit<TimeUnit, ElectricCurrentUnit, MassUnit> unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1.Unit3, unit2, unit1.Unit1, unit1.Unit2);
        }

        /// <inheritdoc/>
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

        static ICompositeUnit<TimeUnit, ElectricCurrentUnit, MassUnit, LengthUnit> ICompositeUnit<TimeUnit, ElectricCurrentUnit, MassUnit, LengthUnit>.CreateFrom(TimeUnit unit1, ElectricCurrentUnit unit2, MassUnit unit3, LengthUnit unit4)
        {
            return CreateFrom(unit3, unit4, unit1, unit2);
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


        static ICompositeUnit<None, InductanceUnit> ICompositeUnit<None, InductanceUnit>.CreateFrom(None unit1, InductanceUnit unit2)
        {
            return CreateFrom(unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out None? unit1, [NotNullWhen(true)] out InductanceUnit? unit2)
        {
            return TryGetComponents<None, InductanceUnit>(out unit1, out unit2);
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            TimeUnit.IBaseTimeUnits<CompositeMagneticReluctanceUnitFromTimeUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositeMagneticReluctanceUnitFromTimeUnitBuilder Second => TimeUnit.Second.GetPrefixedUnit(_prefix);
            /// <inheritdoc/>
            public CompositeMagneticReluctanceUnitFromTimeUnitBuilder Minute => TimeUnit.Minute.GetPrefixedUnit(_prefix);
            /// <inheritdoc/>
            public CompositeMagneticReluctanceUnitFromTimeUnitBuilder Hour => TimeUnit.Hour.GetPrefixedUnit(_prefix);
            /// <inheritdoc/>
            public CompositeMagneticReluctanceUnitFromTimeUnitBuilder Day => TimeUnit.Day.GetPrefixedUnit(_prefix);
            /// <inheritdoc/>
            public CompositeMagneticReluctanceUnitFromTimeUnitBuilder Week => TimeUnit.Week.GetPrefixedUnit(_prefix);
            /// <inheritdoc/>
            public CompositeMagneticReluctanceUnitFromTimeUnitBuilder Month => TimeUnit.Month.GetPrefixedUnit(_prefix);
            /// <inheritdoc/>
            public CompositeMagneticReluctanceUnitFromTimeUnitBuilder Year => TimeUnit.Year.GetPrefixedUnit(_prefix);
            /// <inheritdoc/>
            public CompositeMagneticReluctanceUnitFromTimeUnitBuilder Decade => TimeUnit.Decade.GetPrefixedUnit(_prefix);
            /// <inheritdoc/>
            public CompositeMagneticReluctanceUnitFromTimeUnitBuilder Fortnight => TimeUnit.Fortnight.GetPrefixedUnit(_prefix);
            /// <inheritdoc/>
            public CompositeMagneticReluctanceUnitFromTimeUnitBuilder Century => TimeUnit.Century.GetPrefixedUnit(_prefix);
        }


        partial interface IPrefixableMagneticReluctanceUnits<out TCompositeUnit> :
            TimeUnit.IPrefixableBaseTimeUnits<CompositeMagneticReluctanceUnitFromTimeUnitBuilder>
        {
        }
    }
}