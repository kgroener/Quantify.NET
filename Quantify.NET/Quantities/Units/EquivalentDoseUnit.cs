using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;
using CompositeEquivalentDoseUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.EnergyUnit,
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.MassUnit.CompositeUnitBuilder<
            Quantify.NET.Quantities.Units.EnergyUnit,
            Quantify.NET.Quantities.Units.EquivalentDoseUnit>>;

using CompositeEquivalentDoseFromBaseUnitsBuilder = Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.TimeUnit,
        Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
                Quantify.NET.Quantities.Units.LengthUnit,
                Quantify.NET.Quantities.Units.TimeUnit,
                Quantify.NET.Quantities.Units.EquivalentDoseUnit>>>>;
using Quantify.NET.Quantities.Units.Base;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// The equivalent dose is a measure of the biological effect of ionizing radiation on human tissue. It is defined as the absorbed dose multiplied by a quality factor that accounts for the type of radiation and its energy.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record EquivalentDoseUnit :
        ICompositeUnit<EnergyUnit, MassUnit>, EnergyUnit.IStaticEnergyUnits<CompositeEquivalentDoseUnitBuilder>,
        ICompositeUnit<LengthUnit, TimeUnit>, LengthUnit.IStaticLengthUnits<CompositeEquivalentDoseFromBaseUnitsBuilder>
    {
        /// <inheritdoc/>
        public static CompositeEquivalentDoseUnitBuilder Btu { get; } = EnergyUnit.Btu;

        /// <inheritdoc/>
        public static CompositeEquivalentDoseUnitBuilder Calorie { get; } = EnergyUnit.Calorie;
        /// <inheritdoc/>
        public static CompositeEquivalentDoseUnitBuilder WattHour { get; } = EnergyUnit.WattHour;

        /// <inheritdoc/>
        public static CompositeEquivalentDoseUnitBuilder ElectronVolt { get; } = EnergyUnit.ElectronVolt;

        /// <inheritdoc/>
        public static CompositeEquivalentDoseUnitBuilder Joule { get; } = EnergyUnit.Joule;

        /// <inheritdoc/>
        public static CompositeEquivalentDoseUnitBuilder Erg { get; } = EnergyUnit.Erg;

        /// <inheritdoc/>
        public static CompositeEquivalentDoseUnitBuilder Foe { get; } = EnergyUnit.Foe;

        /// <inheritdoc/>
        public static CompositeEquivalentDoseUnitBuilder FootPound { get; } = EnergyUnit.FootPound;

        /// <inheritdoc/>
        public static CompositeEquivalentDoseFromBaseUnitsBuilder Meter { get; } = LengthUnit.Meter;

        /// <inheritdoc/>
        public static CompositeEquivalentDoseFromBaseUnitsBuilder Parsec { get; } = LengthUnit.Parsec;

        /// <inheritdoc/>
        public static CompositeEquivalentDoseFromBaseUnitsBuilder Angstrom { get; } = LengthUnit.Angstrom;

        /// <inheritdoc/>
        public static CompositeEquivalentDoseFromBaseUnitsBuilder Mile { get; } = LengthUnit.Mile;

        /// <inheritdoc/>
        public static CompositeEquivalentDoseFromBaseUnitsBuilder Furlong { get; } = LengthUnit.Furlong;

        /// <inheritdoc/>
        public static CompositeEquivalentDoseFromBaseUnitsBuilder Chain { get; } = LengthUnit.Chain;

        /// <inheritdoc/>
        public static CompositeEquivalentDoseFromBaseUnitsBuilder Rod { get; } = LengthUnit.Rod;

        /// <inheritdoc/>
        public static CompositeEquivalentDoseFromBaseUnitsBuilder Pole { get; } = LengthUnit.Pole;

        /// <inheritdoc/>
        public static CompositeEquivalentDoseFromBaseUnitsBuilder Perch { get; } = LengthUnit.Perch;

        /// <inheritdoc/>
        public static CompositeEquivalentDoseFromBaseUnitsBuilder Fathom { get; } = LengthUnit.Fathom;

        /// <inheritdoc/>
        public static CompositeEquivalentDoseFromBaseUnitsBuilder League { get; } = LengthUnit.League;

        /// <inheritdoc/>
        public static CompositeEquivalentDoseFromBaseUnitsBuilder Yard { get; } = LengthUnit.Yard;

        /// <inheritdoc/>
        public static CompositeEquivalentDoseFromBaseUnitsBuilder Foot { get; } = LengthUnit.Foot;

        /// <inheritdoc/>
        public static CompositeEquivalentDoseFromBaseUnitsBuilder Hand { get; } = LengthUnit.Hand;

        /// <inheritdoc/>
        public static CompositeEquivalentDoseFromBaseUnitsBuilder Inch { get; } = LengthUnit.Inch;

        /// <inheritdoc/>
        public static CompositeEquivalentDoseFromBaseUnitsBuilder NauticalMile { get; } = LengthUnit.NauticalMile;

        /// <inheritdoc/>
        public static CompositeEquivalentDoseFromBaseUnitsBuilder LightYear { get; } = LengthUnit.LightYear;

        /// <inheritdoc/>
        public static CompositeEquivalentDoseFromBaseUnitsBuilder AstronomicalUnit { get; } = LengthUnit.AstronomicalUnit;

        /// <summary>
        /// The sievert (Sv) is the SI unit of equivalent dose in the International System of Units (SI). It is defined as the amount of radiation that produces the same biological effect as one gray (Gy) of X-rays or gamma rays.
        /// </summary>
        [Prefixable]
        public static EquivalentDoseUnit Sievert { get; } = new("Sv", "sievert", 1, true);

        /// <summary>
        /// The rem is a unit of equivalent dose in the International System of Units (SI) that is equal to 0.01 sieverts (Sv).
        /// </summary>
        [Prefixable]
        public static EquivalentDoseUnit RöntgenEquivalentMan { get; } = new("rem", "röntgen equivalent man", new Rational128(1, 100), true);
        
        /// <inheritdoc/>
        public static EquivalentDoseUnit SIBaseUnit { get; } = Meter.Squared.Per.Second.Squared;

        /// <summary>
        /// The base unit of equivalent dose is the sievert (Sv), which is defined as the amount of radiation that produces the same biological effect as one gray (Gy) of X-rays or gamma rays.
        /// </summary>
        public static EquivalentDoseUnit BaseUnit { get; } = Sievert;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(length: 2, time: -2);

        /// <summary>
        /// Creates an equivalent dose unit from an energy unit and a mass unit.
        /// </summary>
        /// <param name="energy"></param>
        /// <param name="mass"></param>
        /// <returns></returns>
        public static EquivalentDoseUnit CreateFrom(EnergyUnit energy, MassUnit mass)
        {
            return GetOrAddComposite(energy, mass, static (energyUnit, massUnit) =>
            {
                var abbreviation = $"{energyUnit.Abbreviation}·{massUnit.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation,
                    (abr) => UnitName.Of(energyUnit).Per(massUnit).Build(unitName => new EquivalentDoseUnit(
                        abr,
                        unitName,
                        energyUnit.FactorToBase / massUnit.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        /// Creates an equivalent dose unit from a length unit and a time unit.
        /// </summary>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static EquivalentDoseUnit CreateFrom(LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(length, time, static (lengthUnit, timeUnit) =>
            {
                var abbreviation = $"{lengthUnit.Abbreviation}²·{timeUnit.Abbreviation}⁻²";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(lengthUnit, 2).Per(timeUnit, 2).Build(unitName => new EquivalentDoseUnit(
                        abr,
                        unitName,
                        lengthUnit.FactorToBase * lengthUnit.FactorToBase / (timeUnit.FactorToBase * timeUnit.FactorToBase),
                        false)));
            });
        }

        static ICompositeUnit<EnergyUnit, MassUnit> ICompositeUnit<EnergyUnit, MassUnit>.CreateFrom(EnergyUnit unit1, MassUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out EnergyUnit? unit1, [NotNullWhen(true)] out MassUnit? unit2)
        {
            return TryGetComponents<EnergyUnit, MassUnit>(out unit1, out unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out LengthUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<LengthUnit, TimeUnit>(out unit1, out unit2);
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            EnergyUnit.IBaseEnergyUnits<CompositeEquivalentDoseUnitBuilder>,
            LengthUnit.IBaseLengthUnits<CompositeEquivalentDoseFromBaseUnitsBuilder>
        {
            /// <inheritdoc/>
            public CompositeEquivalentDoseUnitBuilder Erg => EnergyUnit.Erg.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEquivalentDoseUnitBuilder Foe => EnergyUnit.Foe.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEquivalentDoseUnitBuilder FootPound => EnergyUnit.FootPound.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEquivalentDoseUnitBuilder Btu => EnergyUnit.Btu.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEquivalentDoseUnitBuilder Calorie => EnergyUnit.Calorie.GetPrefixedUnit(_prefix);
            /// <inheritdoc/>
            public CompositeEquivalentDoseUnitBuilder WattHour => EnergyUnit.WattHour.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEquivalentDoseUnitBuilder ElectronVolt => EnergyUnit.ElectronVolt.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEquivalentDoseUnitBuilder Joule => EnergyUnit.Joule.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEquivalentDoseFromBaseUnitsBuilder Angstrom => LengthUnit.Angstrom.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEquivalentDoseFromBaseUnitsBuilder Mile => LengthUnit.Mile.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEquivalentDoseFromBaseUnitsBuilder Furlong => LengthUnit.Furlong.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEquivalentDoseFromBaseUnitsBuilder Chain => LengthUnit.Chain.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEquivalentDoseFromBaseUnitsBuilder Rod => LengthUnit.Rod.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEquivalentDoseFromBaseUnitsBuilder Pole => LengthUnit.Pole.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEquivalentDoseFromBaseUnitsBuilder Perch => LengthUnit.Perch.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEquivalentDoseFromBaseUnitsBuilder Fathom => LengthUnit.Fathom.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEquivalentDoseFromBaseUnitsBuilder League => LengthUnit.League.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEquivalentDoseFromBaseUnitsBuilder Yard => LengthUnit.Yard.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEquivalentDoseFromBaseUnitsBuilder Foot => LengthUnit.Foot.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEquivalentDoseFromBaseUnitsBuilder Hand => LengthUnit.Hand.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEquivalentDoseFromBaseUnitsBuilder Inch => LengthUnit.Inch.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEquivalentDoseFromBaseUnitsBuilder NauticalMile => LengthUnit.NauticalMile.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEquivalentDoseFromBaseUnitsBuilder LightYear => LengthUnit.LightYear.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEquivalentDoseFromBaseUnitsBuilder AstronomicalUnit => LengthUnit.AstronomicalUnit.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEquivalentDoseFromBaseUnitsBuilder Meter => LengthUnit.Meter.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEquivalentDoseFromBaseUnitsBuilder Parsec => LengthUnit.Parsec.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixableEquivalentDoseUnits<out TCompositeUnit> :
            EnergyUnit.IPrefixableBaseEnergyUnits<CompositeEquivalentDoseUnitBuilder>,
            LengthUnit.IPrefixableBaseLengthUnits<CompositeEquivalentDoseFromBaseUnitsBuilder>
        {

        }
    }
}
