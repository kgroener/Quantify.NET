using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using static Quantify.NET.Quantities.Units.EnergyUnit;
using CompositeAbsorbedDoseUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.EnergyUnit,
    Quantify.NET.Quantities.Units.MassUnit, Quantify.NET.Quantities.Units.MassUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.EnergyUnit,
        Quantify.NET.Quantities.Units.AbsorbedDoseUnit>>;

using CompositeAbsorbedDoseFromBaseUnitsBuilder = Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.TimeUnit,
        Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
                Quantify.NET.Quantities.Units.LengthUnit,
                Quantify.NET.Quantities.Units.TimeUnit,
                Quantify.NET.Quantities.Units.AbsorbedDoseUnit>>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    ///    The absorbed dose is the amount of energy absorbed per unit mass.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record AbsorbedDoseUnit : ICompositeUnit<EnergyUnit, MassUnit>, IStaticEnergyUnits<CompositeAbsorbedDoseUnitBuilder>,
        ICompositeUnit<LengthUnit, TimeUnit>, LengthUnit.IStaticLengthUnits<CompositeAbsorbedDoseFromBaseUnitsBuilder>
    {
        /// <summary>
        ///    Gray is the SI unit of absorbed dose, where 1 Gray is equal to 1 joule of energy absorbed per kilogram of mass.
        /// </summary>
        [Prefixable]
        public static AbsorbedDoseUnit Gray { get; } = new AbsorbedDoseUnit("Gy", "Gray", 1, true);

        /// <summary>
        ///   Rad is the unit of absorbed dose, where 1 Rad is equal to 0.01 joules of energy absorbed per kilogram of mass.
        /// </summary>
        [Prefixable]
        public static AbsorbedDoseUnit Rad { get; } = new AbsorbedDoseUnit("rad", "rad", new Rational128(1, 100), true);

        /// <inheritdoc />
        public static CompositeAbsorbedDoseUnitBuilder Joule { get; } = EnergyUnit.Joule;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseUnitBuilder Btu { get; } = EnergyUnit.Btu;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseUnitBuilder Calorie { get; } = EnergyUnit.Calorie;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseUnitBuilder WattHour { get; } = EnergyUnit.WattHour;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseUnitBuilder ElectronVolt { get; } =  EnergyUnit.ElectronVolt;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseUnitBuilder Erg { get; } = EnergyUnit.Erg;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseUnitBuilder Foe { get; } = EnergyUnit.Foe;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseUnitBuilder FootPound { get; } = EnergyUnit.FootPound;

        /// <inheritdoc/>
        public static CompositeAbsorbedDoseFromBaseUnitsBuilder Meter { get; } = LengthUnit.Meter;

        /// <inheritdoc/>
        public static CompositeAbsorbedDoseFromBaseUnitsBuilder Parsec { get; } = LengthUnit.Parsec;

        /// <inheritdoc/>
        public static CompositeAbsorbedDoseFromBaseUnitsBuilder Angstrom { get; } = LengthUnit.Angstrom;

        /// <inheritdoc/>
        public static CompositeAbsorbedDoseFromBaseUnitsBuilder Mile { get; } = LengthUnit.Mile;

        /// <inheritdoc/>
        public static CompositeAbsorbedDoseFromBaseUnitsBuilder Furlong { get; } = LengthUnit.Furlong;

        /// <inheritdoc/>
        public static CompositeAbsorbedDoseFromBaseUnitsBuilder Chain { get; } = LengthUnit.Chain;

        /// <inheritdoc/>
        public static CompositeAbsorbedDoseFromBaseUnitsBuilder Rod { get; } = LengthUnit.Rod;

        /// <inheritdoc/>
        public static CompositeAbsorbedDoseFromBaseUnitsBuilder Pole { get; } = LengthUnit.Pole;

        /// <inheritdoc/>
        public static CompositeAbsorbedDoseFromBaseUnitsBuilder Perch { get; } = LengthUnit.Perch;

        /// <inheritdoc/>
        public static CompositeAbsorbedDoseFromBaseUnitsBuilder Fathom { get; } = LengthUnit.Fathom;

        /// <inheritdoc/>
        public static CompositeAbsorbedDoseFromBaseUnitsBuilder League { get; } = LengthUnit.League;

        /// <inheritdoc/>
        public static CompositeAbsorbedDoseFromBaseUnitsBuilder Yard { get; } = LengthUnit.Yard;

        /// <inheritdoc/>
        public static CompositeAbsorbedDoseFromBaseUnitsBuilder Foot { get; } = LengthUnit.Foot;

        /// <inheritdoc/>
        public static CompositeAbsorbedDoseFromBaseUnitsBuilder Hand { get; } = LengthUnit.Hand;

        /// <inheritdoc/>
        public static CompositeAbsorbedDoseFromBaseUnitsBuilder Inch { get; } = LengthUnit.Inch;

        /// <inheritdoc/>
        public static CompositeAbsorbedDoseFromBaseUnitsBuilder NauticalMile { get; } = LengthUnit.NauticalMile;

        /// <inheritdoc/>
        public static CompositeAbsorbedDoseFromBaseUnitsBuilder LightYear { get; } = LengthUnit.LightYear;

        /// <inheritdoc/>
        public static CompositeAbsorbedDoseFromBaseUnitsBuilder AstronomicalUnit { get; } = LengthUnit.AstronomicalUnit;

        /// <inheritdoc />
        public static AbsorbedDoseUnit SIBaseUnit { get; } = Meter.Squared.Per.Second.Squared;

        /// <summary>
        ///   The base unit of absorbed dose in the International System of Units is the Gray.
        /// </summary>
        public static AbsorbedDoseUnit BaseUnit { get; } = Gray;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: 2, time: -2);

        static ICompositeUnit<EnergyUnit, MassUnit> ICompositeUnit<EnergyUnit, MassUnit>.CreateFrom(EnergyUnit unit1, MassUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <summary>
        ///       Creates a new instance of <see cref="AbsorbedDoseUnit"/> from the given energy and mass units.
        /// </summary>
        /// <param name="energy"></param>
        /// <param name="mass"></param>
        /// <returns></returns>
        public static AbsorbedDoseUnit CreateFrom(EnergyUnit energy, MassUnit mass)
        {
            return GetOrAddComposite(energy, mass, static (energyUnit, massUnit) =>
            {
                var abbreviation = $"{energyUnit.Abbreviation}·{massUnit.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(energyUnit).Per(massUnit).Build(unitName => new AbsorbedDoseUnit(
                        abr,
                        unitName,
                        energyUnit.FactorToBase / massUnit.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        ///       Creates a new instance of <see cref="AbsorbedDoseUnit"/> from the given length and time units.
        /// </summary>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static AbsorbedDoseUnit CreateFrom(LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(length, time, static (lengthUnit, timeUnit) =>
            {
                var abbreviation = $"{lengthUnit.Abbreviation}²·{timeUnit.Abbreviation}⁻²";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(lengthUnit, 2).Per(timeUnit, 2).Build(unitName => new AbsorbedDoseUnit(
                        abr,
                        unitName,
                        lengthUnit.FactorToBase * lengthUnit.FactorToBase / (timeUnit.FactorToBase * timeUnit.FactorToBase),
                        false)));
            });
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out EnergyUnit? unit1, [NotNullWhen(true)] out MassUnit? unit2)
        {
            return TryGetComponents<EnergyUnit, MassUnit>(out unit1, out unit2);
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
            IBaseEnergyUnits<CompositeAbsorbedDoseUnitBuilder>,
            LengthUnit.IBaseLengthUnits<CompositeAbsorbedDoseFromBaseUnitsBuilder>
        {
            /// <inheritdoc />
            public CompositeAbsorbedDoseUnitBuilder Erg => EnergyUnit.Erg.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAbsorbedDoseUnitBuilder Foe => EnergyUnit.Foe.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAbsorbedDoseUnitBuilder FootPound => EnergyUnit.FootPound.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAbsorbedDoseUnitBuilder Btu => EnergyUnit.Btu.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAbsorbedDoseUnitBuilder Calorie => EnergyUnit.Calorie.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeAbsorbedDoseUnitBuilder WattHour => EnergyUnit.WattHour.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAbsorbedDoseUnitBuilder ElectronVolt => EnergyUnit.ElectronVolt.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAbsorbedDoseUnitBuilder Joule => EnergyUnit.Joule.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseFromBaseUnitsBuilder Angstrom => LengthUnit.Angstrom.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseFromBaseUnitsBuilder Mile => LengthUnit.Mile.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseFromBaseUnitsBuilder Furlong => LengthUnit.Furlong.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseFromBaseUnitsBuilder Chain => LengthUnit.Chain.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseFromBaseUnitsBuilder Rod => LengthUnit.Rod.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseFromBaseUnitsBuilder Pole => LengthUnit.Pole.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseFromBaseUnitsBuilder Perch => LengthUnit.Perch.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseFromBaseUnitsBuilder Fathom => LengthUnit.Fathom.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseFromBaseUnitsBuilder League => LengthUnit.League.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseFromBaseUnitsBuilder Yard => LengthUnit.Yard.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseFromBaseUnitsBuilder Foot => LengthUnit.Foot.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseFromBaseUnitsBuilder Hand => LengthUnit.Hand.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseFromBaseUnitsBuilder Inch => LengthUnit.Inch.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseFromBaseUnitsBuilder NauticalMile => LengthUnit.NauticalMile.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseFromBaseUnitsBuilder LightYear => LengthUnit.LightYear.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseFromBaseUnitsBuilder AstronomicalUnit => LengthUnit.AstronomicalUnit.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseFromBaseUnitsBuilder Meter => LengthUnit.Meter.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeAbsorbedDoseFromBaseUnitsBuilder Parsec => LengthUnit.Parsec.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableAbsorbedDoseUnits<out TCompositeUnit> :
            IPrefixableBaseEnergyUnits<CompositeAbsorbedDoseUnitBuilder>,
            LengthUnit.IPrefixableBaseLengthUnits<CompositeAbsorbedDoseFromBaseUnitsBuilder>
        {

        }
    }
}
