using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using static Quantify.NET.Quantities.Units.EnergyUnit;
using static Quantify.NET.Quantities.Units.MassUnit;
using static Quantify.NET.Quantities.Units.ForceUnit;

using CompositePowerUnitBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.MassUnit, 
    Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.LengthUnit, 
        Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
            Quantify.NET.Quantities.Units.MassUnit,
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.TimeUnit,
            Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
                Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
                    Quantify.NET.Quantities.Units.MassUnit,
                    Quantify.NET.Quantities.Units.LengthUnit>, 
                Quantify.NET.Quantities.Units.Base.Composition.CubedUnitBuilder<
                    Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
                        Quantify.NET.Quantities.Units.MassUnit,
                        Quantify.NET.Quantities.Units.LengthUnit>,
                    Quantify.NET.Quantities.Units.TimeUnit,
                    Quantify.NET.Quantities.Units.PowerUnit>>>>>;

using CompositePowerUnitFromEnergyUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.EnergyUnit,
    Quantify.NET.Quantities.Units.TimeUnit, 
    Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.EnergyUnit,
        Quantify.NET.Quantities.Units.PowerUnit>>;

using CompositePowerUnitFromElectricUnitBuilder = 
    Quantify.NET.Quantities.Units.ElectricCurrentUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.ElectricPotentialDifferenceUnit,
        Quantify.NET.Quantities.Units.PowerUnit>;

using CompositePowerUnitFromForceUnitBuilder = Quantify.NET.Quantities.Units.VelocityUnit.CompositeUnitBuilder<Quantify.NET.Quantities.Units.ForceUnit, Quantify.NET.Quantities.Units.PowerUnit>;
using Quantify.NET.Quantities.Units.Base.Composition;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Power is the rate at which work is done or energy is transferred.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record PowerUnit :
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit>, IStaticMassUnits<CompositePowerUnitBuilder>,
        ICompositeUnit<EnergyUnit, TimeUnit>, IStaticEnergyUnits<CompositePowerUnitFromEnergyUnitBuilder>,
        ICompositeUnit<ForceUnit, VelocityUnit>, IStaticForceUnits<CompositePowerUnitFromForceUnitBuilder>,
        ICompositeUnit<ElectricPotentialDifferenceUnit, ElectricCurrentUnit>, ElectricPotentialDifferenceUnit.IStaticElectricPotentialDifferenceUnits<CompositePowerUnitFromElectricUnitBuilder>
    //TODO: ICompositeUnit<TorqueUnit, AngularVelocityUnit>
    {
        /// <inheritdoc />
        public static CompositePowerUnitBuilder Gram { get; } = MassUnit.Gram;
        /// <inheritdoc />
        public static CompositePowerUnitBuilder Ounce { get; } = MassUnit.Ounce;
        /// <inheritdoc />
        public static CompositePowerUnitBuilder Pound { get; } = MassUnit.Pound;
        /// <inheritdoc />
        public static CompositePowerUnitBuilder Ton { get; } = MassUnit.Ton;
        /// <inheritdoc />
        public static CompositePowerUnitFromEnergyUnitBuilder Btu { get; } = EnergyUnit.Btu;
        /// <inheritdoc />
        public static CompositePowerUnitFromEnergyUnitBuilder Calorie { get; } = EnergyUnit.Calorie;
        /// <inheritdoc />
        public static CompositePowerUnitFromEnergyUnitBuilder WattHour { get; } = EnergyUnit.WattHour;
        /// <inheritdoc />
        public static CompositePowerUnitFromEnergyUnitBuilder ElectronVolt { get; } = EnergyUnit.ElectronVolt;
        /// <inheritdoc />
        public static CompositePowerUnitFromEnergyUnitBuilder Erg { get; } = EnergyUnit.Erg;
        /// <inheritdoc />
        public static CompositePowerUnitFromEnergyUnitBuilder Foe { get; } = EnergyUnit.Foe;
        /// <inheritdoc />
        public static CompositePowerUnitFromEnergyUnitBuilder FootPound { get; } = EnergyUnit.FootPound;
        /// <inheritdoc />
        public static CompositePowerUnitFromEnergyUnitBuilder Joule { get; } = EnergyUnit.Joule;
        /// <inheritdoc />
        public static CompositePowerUnitFromForceUnitBuilder Dyne { get; } = ForceUnit.Dyne;
        /// <inheritdoc />
        public static CompositePowerUnitFromForceUnitBuilder GramForce { get; } = ForceUnit.GramForce;
        /// <inheritdoc />
        public static CompositePowerUnitFromForceUnitBuilder Newton { get; } = ForceUnit.Newton;
        /// <inheritdoc />
        public static CompositePowerUnitFromForceUnitBuilder Pond { get; } = ForceUnit.Pond;
        /// <inheritdoc />
        public static CompositePowerUnitFromForceUnitBuilder Sthène { get; } = ForceUnit.Sthène;
        /// <inheritdoc />
        public static CompositePowerUnitFromForceUnitBuilder TonForce { get; } = ForceUnit.TonForce;
        /// <inheritdoc />
        public static CompositePowerUnitFromForceUnitBuilder Kip { get; } = ForceUnit.Kip;
        /// <inheritdoc />
        public static CompositePowerUnitFromForceUnitBuilder Poundal { get; } = ForceUnit.Poundal;
        /// <inheritdoc />
        public static CompositePowerUnitFromForceUnitBuilder PoundForce { get; } = ForceUnit.PoundForce;
        /// <inheritdoc />
        public static CompositePowerUnitFromElectricUnitBuilder Volt { get; } = ElectricPotentialDifferenceUnit.Volt;
        /// <inheritdoc />
        public static CompositePowerUnitFromElectricUnitBuilder Statvolt { get; } = ElectricPotentialDifferenceUnit.Statvolt;

        /// <inheritdoc />
        public static PowerUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Squared.Per.Second.Cubed;

        /// <inheritdoc />
        public static PowerUnit BaseUnit { get; } = Joule.Per.Second;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 2, time: -3);

        /// <summary>
        /// The electric horsepower is a unit of power equal to 746 watts.
        /// </summary>
        [UnitAlias("hpE")]
        public static PowerUnit ElectricHorsepower { get; } = new("hpₑ", "electric horsepower", 746, false);

        /// <summary>
        /// The horsepower is a unit of power equal to 745.699872 watts.
        /// </summary>
        public static PowerUnit Horsepower { get; } = new("hp", "horsepower", new Rational128(23303121, 31250), false);

        /// <summary>
        /// The metric horsepower is a unit of power equal to 735.49875 watts.
        /// </summary>
        [UnitAlias("hpM")]
        [UnitAlias("cv")]
        [UnitAlias("PS")]
        [UnitAlias("KM")]
        [UnitAlias("hk")]
        [UnitAlias("pk")]
        [UnitAlias("k")]
        [UnitAlias("ks")]
        [UnitAlias("ch")]
        [UnitAlias("CP")]
        [UnitAlias("к.с.")]
        public static PowerUnit MetricHorsepower { get; } = new("hpₘ", "metric horsepower", new Rational128(588399, 800), false);

        /// <summary>
        /// The watt is the SI unit of power, where 1 watt is equal to 1 joule per second.
        /// </summary>
        [Prefixable]
        public static PowerUnit Watt { get; } = new("W", "watt", 1, true);

        /// <summary>
        /// The decibel-milliwatt is a logarithmic scale unit of power. Where 0 dBm is equal to 1 milliwatt and a 10 dBm increase is equal to a ten-fold increase in power.
        /// </summary>
        [NonCompositeUnit]
        public static PowerUnit DecibelMilliwatt { get; } = new("dBm", "decibel-milliwatt", d => Rational128.Pow(10, d / 10) / 1000, w => (10 * Rational128.Log10(w)) + 30);


        static ICompositeUnit<EnergyUnit, TimeUnit> ICompositeUnit<EnergyUnit, TimeUnit>.CreateFrom(EnergyUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out EnergyUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<EnergyUnit, TimeUnit>(out unit1, out unit2);
        }

        static ICompositeUnit<ForceUnit, VelocityUnit> ICompositeUnit<ForceUnit, VelocityUnit>.CreateFrom(ForceUnit unit1, VelocityUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out ForceUnit? unit1, [NotNullWhen(true)] out VelocityUnit? unit2)
        {
            return TryGetComponents<ForceUnit, VelocityUnit>(out unit1, out unit2);
        }

        static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit> ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit>.CreateFrom(
            IntermediateComposedUnit<MassUnit, LengthUnit> unit1,
            TimeUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, LengthUnit>? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            if (TryGetComponents<MassUnit, LengthUnit, TimeUnit>(out var unit11, out var unit12, out unit2))
            {
                unit1 = (IntermediateComposedUnit<MassUnit, LengthUnit>?)IntermediateComposedUnit<MassUnit, LengthUnit>.CreateFrom(unit11, unit12)!;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        static ICompositeUnit<MassUnit, LengthUnit, TimeUnit> ICompositeUnit<MassUnit, LengthUnit, TimeUnit>.CreateFrom(MassUnit unit1, LengthUnit unit2, TimeUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3)
        {
            return TryGetComponents<MassUnit, LengthUnit, TimeUnit>(out unit1, out unit2, out unit3);
        }

        static ICompositeUnit<ElectricPotentialDifferenceUnit, ElectricCurrentUnit> ICompositeUnit<ElectricPotentialDifferenceUnit, ElectricCurrentUnit>.CreateFrom(ElectricPotentialDifferenceUnit unit1, ElectricCurrentUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out ElectricPotentialDifferenceUnit? unit1, [NotNullWhen(true)] out ElectricCurrentUnit? unit2)
        {
            return TryGetComponents<ElectricPotentialDifferenceUnit, ElectricCurrentUnit>(out unit1, out unit2);
        }

        /// <summary>
        /// Creates a new instance of <see cref="PowerUnit"/> from the given mass, length and time units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static PowerUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(mass, length, time, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}²·{component3.Abbreviation}⁻³";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).And(component2, 2).Per(component3, 3).Build(unitName => new PowerUnit(
                        abr,
                        unitName,
                        component1.FactorToBase * component2.FactorToBase / (component3.FactorToBase * component3.FactorToBase * component3.FactorToBase),
                        false)));
            });
        }

        /// <summary>
        /// Creates a new instance of <see cref="PowerUnit"/> from the given energy and time units.
        /// </summary>
        /// <param name="energy"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static PowerUnit CreateFrom(EnergyUnit energy, TimeUnit time)
        {
            return GetOrAddComposite(energy, time, static (energyUnit, timeUnit) =>
            {
                var abbreviation = $"{energyUnit.Abbreviation}·{timeUnit.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(energyUnit).Per(timeUnit).Build(unitName => new PowerUnit(
                        abr,
                        unitName,
                        energyUnit.FactorToBase / timeUnit.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        /// Creates a new instance of <see cref="PowerUnit"/> from the given electric potential and electric current units.
        /// </summary>
        /// <param name="electricPotential"></param>
        /// <param name="electricCurrent"></param>
        /// <returns></returns>
        public static PowerUnit CreateFrom(ElectricPotentialDifferenceUnit electricPotential, ElectricCurrentUnit electricCurrent)
        {
            return GetOrAddComposite(electricPotential, electricCurrent, static (electricPotentialUnit, electricCurrentUnit) =>
            {
                var abbreviation = $"{electricPotentialUnit.Abbreviation}·{electricCurrentUnit.Abbreviation}";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(electricPotentialUnit).And(electricCurrentUnit).Build(unitName => new PowerUnit(
                        abr,
                        unitName,
                        electricPotentialUnit.FactorToBase * electricCurrentUnit.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        /// Creates a new instance of <see cref="PowerUnit"/> from the given force and velocity units.
        /// </summary>
        /// <param name="force"></param>
        /// <param name="velocity"></param>
        /// <returns></returns>
        public static PowerUnit CreateFrom(ForceUnit force, VelocityUnit velocity)
        {
            return GetOrAddComposite(force, velocity, static (forceUnit, velocityUnit) =>
            {
                var abbreviation = $"{forceUnit.Abbreviation}·{velocityUnit.Abbreviation}";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(forceUnit).And(velocityUnit).Build(unitName => new PowerUnit(
                        abr,
                        unitName,
                        forceUnit.FactorToBase * velocityUnit.FactorToBase,
                        false)));
            });
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            IBaseMassUnits<CompositePowerUnitBuilder>,
            IBaseForceUnits<CompositePowerUnitFromForceUnitBuilder>,
            IBaseEnergyUnits<CompositePowerUnitFromEnergyUnitBuilder>,
            ElectricPotentialDifferenceUnit.IBaseElectricPotentialDifferenceUnits<CompositePowerUnitFromElectricUnitBuilder>
        {
            /// <inheritdoc />
            public CompositePowerUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositePowerUnitBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositePowerUnitBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositePowerUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositePowerUnitFromEnergyUnitBuilder Erg => EnergyUnit.Erg.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositePowerUnitFromEnergyUnitBuilder FootPound => EnergyUnit.FootPound.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositePowerUnitFromEnergyUnitBuilder Foe => EnergyUnit.Foe.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositePowerUnitFromEnergyUnitBuilder Joule => EnergyUnit.Joule.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositePowerUnitFromEnergyUnitBuilder Btu => EnergyUnit.Btu.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositePowerUnitFromEnergyUnitBuilder Calorie => EnergyUnit.Calorie.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositePowerUnitFromEnergyUnitBuilder WattHour => EnergyUnit.WattHour.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositePowerUnitFromEnergyUnitBuilder ElectronVolt => EnergyUnit.ElectronVolt.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositePowerUnitFromForceUnitBuilder Kip => ForceUnit.Kip.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositePowerUnitFromForceUnitBuilder Poundal => ForceUnit.Poundal.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositePowerUnitFromForceUnitBuilder PoundForce => ForceUnit.PoundForce.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositePowerUnitFromForceUnitBuilder Dyne => ForceUnit.Dyne.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositePowerUnitFromForceUnitBuilder GramForce => ForceUnit.GramForce.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositePowerUnitFromForceUnitBuilder Newton => ForceUnit.Newton.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositePowerUnitFromForceUnitBuilder Pond => ForceUnit.Pond.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositePowerUnitFromForceUnitBuilder Sthène => ForceUnit.Sthène.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositePowerUnitFromForceUnitBuilder TonForce => ForceUnit.TonForce.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositePowerUnitFromElectricUnitBuilder Volt => ElectricPotentialDifferenceUnit.Volt.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositePowerUnitFromElectricUnitBuilder Statvolt => ElectricPotentialDifferenceUnit.Statvolt.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixablePowerUnits<out TCompositeUnit> :
            IPrefixableBaseMassUnits<CompositePowerUnitBuilder>,
            IPrefixableBaseForceUnits<CompositePowerUnitFromForceUnitBuilder>,
            IPrefixableBaseEnergyUnits<CompositePowerUnitFromEnergyUnitBuilder>,
            ElectricPotentialDifferenceUnit.IPrefixableBaseElectricPotentialDifferenceUnits<CompositePowerUnitFromElectricUnitBuilder>
        {

        }

    }
}