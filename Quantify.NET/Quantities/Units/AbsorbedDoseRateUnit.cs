using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using CompositeAbsorbedDoseRateUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.AbsorbedDoseUnit,
    Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.AbsorbedDoseUnit,
        Quantify.NET.Quantities.Units.AbsorbedDoseRateUnit>>;
using CompositeAbsorbedDoseRateFromEnergyUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.EnergyUnit,
    Quantify.NET.Quantities.Units.MassUnit, Quantify.NET.Quantities.Units.MassUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.EnergyUnit, Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
            Quantify.NET.Quantities.Units.EnergyUnit,
            Quantify.NET.Quantities.Units.MassUnit,
            Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
                    Quantify.NET.Quantities.Units.EnergyUnit,
                    Quantify.NET.Quantities.Units.MassUnit>,
                Quantify.NET.Quantities.Units.AbsorbedDoseRateUnit>>>>;

using CompositeAbsorbedDoseRateFromBaseUnitsBuilder = Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.TimeUnit,
        Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.Base.Composition.CubedUnitBuilder<
                Quantify.NET.Quantities.Units.LengthUnit,
                Quantify.NET.Quantities.Units.TimeUnit,
                Quantify.NET.Quantities.Units.AbsorbedDoseRateUnit>>>>;

using Quantify.NET.Attributes;
using static Quantify.NET.Quantities.Units.EnergyUnit;
using static Quantify.NET.Quantities.Units.AbsorbedDoseUnit;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    ///    The absorbed dose rate is the amount of energy absorbed per unit mass per unit time.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record AbsorbedDoseRateUnit :
                                                ICompositeUnit<AbsorbedDoseUnit, TimeUnit>, IStaticAbsorbedDoseUnits<CompositeAbsorbedDoseRateUnitBuilder>,
                                                ICompositeUnit<EnergyUnit, MassUnit, TimeUnit>, IStaticEnergyUnits<CompositeAbsorbedDoseRateFromEnergyUnitBuilder>,
                                                ICompositeUnit<LengthUnit, TimeUnit>, LengthUnit.IStaticLengthUnits<CompositeAbsorbedDoseRateFromBaseUnitsBuilder>

    {
        
        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromEnergyUnitBuilder Btu { get; } = EnergyUnit.Btu;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromEnergyUnitBuilder Calorie { get; } = EnergyUnit.Calorie;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromEnergyUnitBuilder WattHour { get; } = EnergyUnit.WattHour;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromEnergyUnitBuilder ElectronVolt { get; } = EnergyUnit.ElectronVolt;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromEnergyUnitBuilder Erg { get; } = EnergyUnit.Erg;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromEnergyUnitBuilder Foe { get; } = EnergyUnit.Foe;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromEnergyUnitBuilder FootPound { get; } = EnergyUnit.FootPound;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromEnergyUnitBuilder Joule { get; } = EnergyUnit.Joule;

        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateUnitBuilder Gray { get; } = AbsorbedDoseUnit.Gray;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateUnitBuilder Rad { get; } = AbsorbedDoseUnit.Rad;

        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromBaseUnitsBuilder Meter { get; } = LengthUnit.Meter;

        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromBaseUnitsBuilder Parsec { get; } = LengthUnit.Parsec;

        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromBaseUnitsBuilder Angstrom { get; } = LengthUnit.Angstrom;

        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromBaseUnitsBuilder Mile { get; } = LengthUnit.Mile;

        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromBaseUnitsBuilder Furlong { get; } = LengthUnit.Furlong;

        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromBaseUnitsBuilder Chain { get; } = LengthUnit.Chain;

        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromBaseUnitsBuilder Rod { get; } = LengthUnit.Rod;

        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromBaseUnitsBuilder Pole { get; } = LengthUnit.Pole;

        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromBaseUnitsBuilder Perch { get; } = LengthUnit.Perch;

        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromBaseUnitsBuilder Fathom { get; } = LengthUnit.Fathom;

        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromBaseUnitsBuilder League { get; } = LengthUnit.League;

        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromBaseUnitsBuilder Yard { get; } = LengthUnit.Yard;

        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromBaseUnitsBuilder Foot { get; } = LengthUnit.Foot;

        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromBaseUnitsBuilder Hand { get; } = LengthUnit.Hand;

        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromBaseUnitsBuilder Inch { get; } = LengthUnit.Inch;

        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromBaseUnitsBuilder NauticalMile { get; } = LengthUnit.NauticalMile;

        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromBaseUnitsBuilder LightYear { get; } = LengthUnit.LightYear;

        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromBaseUnitsBuilder AstronomicalUnit { get; } = LengthUnit.AstronomicalUnit;

        /// <inheritdoc />
        public static AbsorbedDoseRateUnit SIBaseUnit { get; } = Meter.Squared.Per.Second.Cubed;

        /// <inheritdoc/>
        public static AbsorbedDoseRateUnit BaseUnit { get; } = Gray.Per.Second;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: 2, time: -3);

        static ICompositeUnit<AbsorbedDoseUnit, TimeUnit> ICompositeUnit<AbsorbedDoseUnit, TimeUnit>.CreateFrom(AbsorbedDoseUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out AbsorbedDoseUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<AbsorbedDoseUnit, TimeUnit>(out unit1, out unit2);
        }

        static ICompositeUnit<EnergyUnit, MassUnit, TimeUnit> ICompositeUnit<EnergyUnit, MassUnit, TimeUnit>.CreateFrom(EnergyUnit unit1, MassUnit unit2, TimeUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out EnergyUnit? unit1, [NotNullWhen(true)] out MassUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3)
        {
            return TryGetComponents<EnergyUnit, MassUnit, TimeUnit>(out unit1, out unit2, out unit3);
        }

        static ICompositeUnit<IntermediateComposedUnit<EnergyUnit, MassUnit>, TimeUnit> ICompositeUnit<IntermediateComposedUnit<EnergyUnit, MassUnit>, TimeUnit>.CreateFrom(
            IntermediateComposedUnit<EnergyUnit, MassUnit> unit1,
            TimeUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<EnergyUnit, MassUnit>? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            if (TryGetComponents<EnergyUnit, MassUnit, TimeUnit>(out var unit11, out var unit12, out unit2))
            {
                unit1 = (IntermediateComposedUnit<EnergyUnit, MassUnit>?)IntermediateComposedUnit<EnergyUnit, MassUnit>.CreateFrom(unit11, unit12)!;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        /// <summary>
        /// Creates a new instance of <see cref="AbsorbedDoseRateUnit"/> using the given absorbed dose and time.
        /// </summary>
        /// <param name="absorbedDose"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static AbsorbedDoseRateUnit CreateFrom(AbsorbedDoseUnit absorbedDose, TimeUnit time)
        {
            return GetOrAddComposite(absorbedDose, time, static (absorbedDoseUnit, timeUnit) =>
            {
                var abbreviation = $"{absorbedDoseUnit.Abbreviation}·{timeUnit.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(absorbedDoseUnit).Per(timeUnit).Build(unitName => new AbsorbedDoseRateUnit(
                        abr,
                        unitName,
                        absorbedDoseUnit.FactorToBase / timeUnit.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        /// Creates a new instance of <see cref="AbsorbedDoseRateUnit"/> using the given energy, mass, and time.
        /// </summary>
        /// <param name="energy"></param>
        /// <param name="mass"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static AbsorbedDoseRateUnit CreateFrom(EnergyUnit energy, MassUnit mass, TimeUnit time)
        {
            return GetOrAddComposite(energy, mass, time, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}⁻¹·{component3.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).Per(component2).And(component3).Build(unitName => new AbsorbedDoseRateUnit(
                        abr,
                        unitName,
                        component1.FactorToBase / (component2.FactorToBase * component3.FactorToBase),
                        false)));
            });
        }

        /// <summary>
        /// Creates a new instance of <see cref="AbsorbedDoseRateUnit"/> using the given length and time.
        /// </summary>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static AbsorbedDoseRateUnit CreateFrom(LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(length, time, static (lengthUnit, timeUnit) =>
            {
                var abbreviation = $"{lengthUnit.Abbreviation}²·{timeUnit.Abbreviation}⁻³";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(lengthUnit, 2).Per(timeUnit, 3).Build(unitName => new AbsorbedDoseRateUnit(
                        abr,
                        unitName,
                        lengthUnit.FactorToBase * lengthUnit.FactorToBase / (timeUnit.FactorToBase * timeUnit.FactorToBase * timeUnit.FactorToBase),
                        false)));
            });
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out LengthUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<LengthUnit, TimeUnit>(out unit1, out unit2);
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            IBaseEnergyUnits<CompositeAbsorbedDoseRateFromEnergyUnitBuilder>,
            IBaseAbsorbedDoseUnits<CompositeAbsorbedDoseRateUnitBuilder>,
            LengthUnit.IBaseLengthUnits<CompositeAbsorbedDoseRateFromBaseUnitsBuilder>
        {
            /// <inheritdoc />
            public CompositeAbsorbedDoseRateFromEnergyUnitBuilder Erg => EnergyUnit.Erg.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAbsorbedDoseRateFromEnergyUnitBuilder Foe => EnergyUnit.Foe.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAbsorbedDoseRateFromEnergyUnitBuilder FootPound => EnergyUnit.FootPound.GetPrefixedUnit(_prefix);


            /// <inheritdoc />
            public CompositeAbsorbedDoseRateFromEnergyUnitBuilder Btu => EnergyUnit.Btu.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAbsorbedDoseRateFromEnergyUnitBuilder Calorie => EnergyUnit.Calorie.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeAbsorbedDoseRateFromEnergyUnitBuilder WattHour => EnergyUnit.WattHour.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAbsorbedDoseRateFromEnergyUnitBuilder ElectronVolt => EnergyUnit.ElectronVolt.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAbsorbedDoseRateFromEnergyUnitBuilder Joule => EnergyUnit.Joule.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAbsorbedDoseRateUnitBuilder Gray => AbsorbedDoseUnit.Gray.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAbsorbedDoseRateUnitBuilder Rad => AbsorbedDoseUnit.Rad.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAbsorbedDoseRateFromBaseUnitsBuilder Angstrom => LengthUnit.Angstrom.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAbsorbedDoseRateFromBaseUnitsBuilder Mile => LengthUnit.Mile.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseRateFromBaseUnitsBuilder Furlong => LengthUnit.Furlong.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseRateFromBaseUnitsBuilder Chain => LengthUnit.Chain.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseRateFromBaseUnitsBuilder Rod => LengthUnit.Rod.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseRateFromBaseUnitsBuilder Pole => LengthUnit.Pole.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseRateFromBaseUnitsBuilder Perch => LengthUnit.Perch.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseRateFromBaseUnitsBuilder Fathom => LengthUnit.Fathom.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseRateFromBaseUnitsBuilder League => LengthUnit.League.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseRateFromBaseUnitsBuilder Yard => LengthUnit.Yard.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseRateFromBaseUnitsBuilder Foot => LengthUnit.Foot.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseRateFromBaseUnitsBuilder Hand => LengthUnit.Hand.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseRateFromBaseUnitsBuilder Inch => LengthUnit.Inch.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseRateFromBaseUnitsBuilder NauticalMile => LengthUnit.NauticalMile.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseRateFromBaseUnitsBuilder LightYear => LengthUnit.LightYear.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseRateFromBaseUnitsBuilder AstronomicalUnit => LengthUnit.AstronomicalUnit.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseRateFromBaseUnitsBuilder Meter => LengthUnit.Meter.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseRateFromBaseUnitsBuilder Parsec => LengthUnit.Parsec.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableAbsorbedDoseRateUnits<out TCompositeUnit> :
            IPrefixableBaseEnergyUnits<CompositeAbsorbedDoseRateFromEnergyUnitBuilder>,
            IPrefixableBaseAbsorbedDoseUnits<CompositeAbsorbedDoseRateUnitBuilder>,
            LengthUnit.IPrefixableBaseLengthUnits<CompositeAbsorbedDoseRateFromBaseUnitsBuilder>
        {

        }
    }
}