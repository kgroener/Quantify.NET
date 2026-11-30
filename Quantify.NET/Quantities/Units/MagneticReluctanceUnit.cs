using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositeMagneticReluctanceUnitFromMassUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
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
        ICompositeUnit<TimeUnit, ElectricCurrentUnit, MassUnit, LengthUnit>,
        TimeUnit.IStaticTimeUnits<CompositeMagneticReluctanceUnitFromMassUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositeMagneticReluctanceUnitFromMassUnitBuilder Second { get; } = TimeUnit.Second;
        /// <inheritdoc/>
        public static CompositeMagneticReluctanceUnitFromMassUnitBuilder Minute { get; } = TimeUnit.Minute;
        /// <inheritdoc/>
        public static CompositeMagneticReluctanceUnitFromMassUnitBuilder Hour { get; } = TimeUnit.Hour;
        /// <inheritdoc/>
        public static CompositeMagneticReluctanceUnitFromMassUnitBuilder Day { get; } = TimeUnit.Day;
        /// <inheritdoc/>
        public static CompositeMagneticReluctanceUnitFromMassUnitBuilder Week { get; } = TimeUnit.Week;
        /// <inheritdoc/>
        public static CompositeMagneticReluctanceUnitFromMassUnitBuilder Month { get; } = TimeUnit.Month;
        /// <inheritdoc/>
        public static CompositeMagneticReluctanceUnitFromMassUnitBuilder Year { get; } = TimeUnit.Year;
        /// <inheritdoc/>
        public static CompositeMagneticReluctanceUnitFromMassUnitBuilder Decade { get; } = TimeUnit.Decade;
        /// <inheritdoc/>
        public static CompositeMagneticReluctanceUnitFromMassUnitBuilder Fortnight { get; } = TimeUnit.Fortnight;
        /// <inheritdoc/>
        public static CompositeMagneticReluctanceUnitFromMassUnitBuilder Century { get; } = TimeUnit.Century;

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
                return CreateFrom(time, electricCurrent, mass, length);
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
        /// Creates a new instance of <see cref="MagneticReluctanceUnit"/> from the given mass, length, time and electric current units
        /// </summary>
        /// <param name="time"></param>
        /// <param name="electricCurrent"></param>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static MagneticReluctanceUnit CreateFrom(TimeUnit time, ElectricCurrentUnit electricCurrent, MassUnit mass, LengthUnit length)
        {
            return GetOrAddComposite(time, electricCurrent, mass, length, static (component1, component2, component3, component4) =>
            {
                var abbreviation = $"{component3.Abbreviation}⁻¹.{component4.Abbreviation}⁻².{component1.Abbreviation}².{component2.Abbreviation}²";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1, 2).And(component2, 2).Per(component3).And(component4, 2).Build(unitName => new MagneticReluctanceUnit(
                        abr,
                        unitName,
                        (component1.FactorToBase * component1.FactorToBase * component2.FactorToBase * component2.FactorToBase) / (component3.FactorToBase * component4.FactorToBase * component4.FactorToBase),
                        false)));
            });
        }

        static ICompositeUnit<IntermediateComposedUnit<TimeUnit, ElectricCurrentUnit, MassUnit>, LengthUnit> ICompositeUnit<IntermediateComposedUnit<TimeUnit, ElectricCurrentUnit, MassUnit>, LengthUnit>.CreateFrom(IntermediateComposedUnit<TimeUnit, ElectricCurrentUnit, MassUnit> unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit1.Unit3, unit2);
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
            return CreateFrom(unit1, unit2, unit3, unit4);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out TimeUnit? unit1, [NotNullWhen(true)] out ElectricCurrentUnit? unit2, [NotNullWhen(true)] out MassUnit? unit3, [NotNullWhen(true)] out LengthUnit? unit4)
        {
            return TryGetComponents<TimeUnit, ElectricCurrentUnit, MassUnit, LengthUnit>(out unit1, out unit2, out unit3, out unit4);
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
            TimeUnit.IBaseTimeUnits<CompositeMagneticReluctanceUnitFromMassUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositeMagneticReluctanceUnitFromMassUnitBuilder Second => TimeUnit.Second.GetPrefixedUnit(_prefix);
            /// <inheritdoc/>
            public CompositeMagneticReluctanceUnitFromMassUnitBuilder Minute => TimeUnit.Minute.GetPrefixedUnit(_prefix);
            /// <inheritdoc/>
            public CompositeMagneticReluctanceUnitFromMassUnitBuilder Hour => TimeUnit.Hour.GetPrefixedUnit(_prefix);
            /// <inheritdoc/>
            public CompositeMagneticReluctanceUnitFromMassUnitBuilder Day => TimeUnit.Day.GetPrefixedUnit(_prefix);
            /// <inheritdoc/>
            public CompositeMagneticReluctanceUnitFromMassUnitBuilder Week => TimeUnit.Week.GetPrefixedUnit(_prefix);
            /// <inheritdoc/>
            public CompositeMagneticReluctanceUnitFromMassUnitBuilder Month => TimeUnit.Month.GetPrefixedUnit(_prefix);
            /// <inheritdoc/>
            public CompositeMagneticReluctanceUnitFromMassUnitBuilder Year => TimeUnit.Year.GetPrefixedUnit(_prefix);
            /// <inheritdoc/>
            public CompositeMagneticReluctanceUnitFromMassUnitBuilder Decade => TimeUnit.Decade.GetPrefixedUnit(_prefix);
            /// <inheritdoc/>
            public CompositeMagneticReluctanceUnitFromMassUnitBuilder Fortnight => TimeUnit.Fortnight.GetPrefixedUnit(_prefix);
            /// <inheritdoc/>
            public CompositeMagneticReluctanceUnitFromMassUnitBuilder Century => TimeUnit.Century.GetPrefixedUnit(_prefix);
        }


        partial interface IPrefixableMagneticReluctanceUnits<out TCompositeUnit> :
            TimeUnit.IPrefixableBaseTimeUnits<CompositeMagneticReluctanceUnitFromMassUnitBuilder>
        {
        }
    }
}