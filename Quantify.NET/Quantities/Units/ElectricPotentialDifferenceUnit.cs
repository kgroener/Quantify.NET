using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using CompositeElectricPotentialDifferenceUnitFromMassUnitBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.MassUnit, Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.LengthUnit, Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
            Quantify.NET.Quantities.Units.MassUnit,
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
                Quantify.NET.Quantities.Units.MassUnit,
                Quantify.NET.Quantities.Units.LengthUnit>, Quantify.NET.Quantities.Units.Base.Composition.CubedUnitBuilder<
                Quantify.NET.Quantities.Units.MassUnit,
                Quantify.NET.Quantities.Units.LengthUnit,
                Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.ElectricCurrentUnit.CompositeUnitBuilder<
                    Quantify.NET.Quantities.Units.MassUnit,
                    Quantify.NET.Quantities.Units.LengthUnit,
                    Quantify.NET.Quantities.Units.TimeUnit,
                    Quantify.NET.Quantities.Units.ElectricPotentialDifferenceUnit>>>>>>;
using CompositeElectricPotentialDifferenceUnitFromEnergyUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.EnergyUnit,
    Quantify.NET.Quantities.Units.ElectricChargeUnit, Quantify.NET.Quantities.Units.ElectricChargeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.EnergyUnit,
        Quantify.NET.Quantities.Units.ElectricPotentialDifferenceUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    ///     Electric potential difference, also known as Voltage and not to be confused with <see cref="ElectricPotential" />,
    ///     is defined as the amount of power or work needed per unit of electric charge to move the charge from a reference
    ///     point to a specific point in an electric field.
    /// </summary>
    [GeneratedUnit]
    public partial record ElectricPotentialDifferenceUnit :
        IDeltaUnit<ElectricPotentialDifferenceUnit, ElectricPotentialUnit>,
        ICompositeUnit<EnergyUnit, ElectricChargeUnit>,
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit>, MassUnit.IStaticMassUnits<CompositeElectricPotentialDifferenceUnitFromMassUnitBuilder>, EnergyUnit.IStaticEnergyUnits<CompositeElectricPotentialDifferenceUnitFromEnergyUnitBuilder>
    {
        /// <summary>
        ///     One volt is defined as the electric potential difference between two points that will impart one joule of energy
        ///     per coulomb of charge that passes through it.
        /// </summary>
        [Prefixable]
        public static ElectricPotentialDifferenceUnit Volt { get; } = new("V", "volt", 1, true);

        /// <summary>
        ///     The statvolt is defined as 1 erg per statcoulomb.
        /// </summary>
        public static ElectricPotentialDifferenceUnit Statvolt { get; } = new("statV", "statvolt", new Rational128(149896229, 500000), true);

        /// <inheritdoc />
        public static CompositeElectricPotentialDifferenceUnitFromMassUnitBuilder Gram { get; } = MassUnit.Gram;

        /// <inheritdoc />
        public static CompositeElectricPotentialDifferenceUnitFromMassUnitBuilder Ton { get; } = MassUnit.Ton;

        /// <inheritdoc />
        public static CompositeElectricPotentialDifferenceUnitFromMassUnitBuilder Pound { get; } = MassUnit.Pound;

        /// <inheritdoc />
        public static CompositeElectricPotentialDifferenceUnitFromMassUnitBuilder Ounce { get; } = MassUnit.Ounce;

        /// <inheritdoc />
        public static CompositeElectricPotentialDifferenceUnitFromEnergyUnitBuilder Btu { get; } = EnergyUnit.Btu;

        /// <inheritdoc />
        public static CompositeElectricPotentialDifferenceUnitFromEnergyUnitBuilder Calorie { get; } = EnergyUnit.Calorie;
        /// <inheritdoc />
        public static CompositeElectricPotentialDifferenceUnitFromEnergyUnitBuilder WattHour { get; } = EnergyUnit.WattHour;

        /// <inheritdoc />
        public static CompositeElectricPotentialDifferenceUnitFromEnergyUnitBuilder ElectronVolt { get; } = EnergyUnit.ElectronVolt;

        /// <inheritdoc />
        public static CompositeElectricPotentialDifferenceUnitFromEnergyUnitBuilder Joule { get; } = EnergyUnit.Joule;

        /// <inheritdoc />
        public static CompositeElectricPotentialDifferenceUnitFromEnergyUnitBuilder Erg { get; } = EnergyUnit.Erg;

        /// <inheritdoc />
        public static CompositeElectricPotentialDifferenceUnitFromEnergyUnitBuilder Foe { get; } = EnergyUnit.Foe;

        /// <inheritdoc />
        public static CompositeElectricPotentialDifferenceUnitFromEnergyUnitBuilder FootPound { get; } = EnergyUnit.FootPound;

        /// <inheritdoc />
        public static ElectricPotentialDifferenceUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Squared.Per.Second.Cubed.Ampere;
        /// <inheritdoc />
        public static ElectricPotentialDifferenceUnit BaseUnit { get; } = Volt;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 2, time: -3, electricCurrent: -1);

        /// <summary>
        ///     Creates a new <see cref="ElectricPotentialDifferenceUnit" /> from the given energy and electric charge units
        /// </summary>
        /// <param name="energy"></param>
        /// <param name="electricCharge"></param>
        /// <returns></returns>
        public static ElectricPotentialDifferenceUnit CreateFrom(EnergyUnit energy, ElectricChargeUnit electricCharge)
        {
            return GetOrAddComposite(energy, electricCharge, static (energyUnit, electricChargeUnit) =>
            {
                var abbreviation = $"{energyUnit.Abbreviation}·{electricChargeUnit.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(energyUnit).Per(electricChargeUnit).Build(unitName => new ElectricPotentialDifferenceUnit(
                        abr,
                        unitName,
                        energyUnit.FactorToBase / electricChargeUnit.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        ///     Creates a new <see cref="ElectricPotentialDifferenceUnit" /> from the given mass, length, time and electric current
        ///     units
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <param name="electricCurrent"></param>
        /// <returns></returns>
        public static ElectricPotentialDifferenceUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time, ElectricCurrentUnit electricCurrent)
        {
            return GetOrAddComposite(mass, length, time, electricCurrent, static (component1, component2, component3, component4) =>
            {
                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}²·{component3.Abbreviation}⁻³·{component4.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).And(component2, 2).Per(component3, 3).And(component4).Build(unitName => new ElectricPotentialDifferenceUnit(
                        abr,
                        unitName,
                        (component1.FactorToBase * component2.FactorToBase * component2.FactorToBase) / (component3.FactorToBase * component3.FactorToBase * component3.FactorToBase * component4.FactorToBase),
                        false)));
            });
        }

        /// <inheritdoc />
        static ICompositeUnit<EnergyUnit, ElectricChargeUnit> ICompositeUnit<EnergyUnit, ElectricChargeUnit>.CreateFrom(EnergyUnit unit1, ElectricChargeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out EnergyUnit? unit1, [NotNullWhen(true)] out ElectricChargeUnit? unit2)
        {
            return TryGetComponents<EnergyUnit, ElectricChargeUnit>(out unit1, out unit2);
        }

        /// <inheritdoc />
        static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>, ElectricCurrentUnit>
            ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>, ElectricCurrentUnit>.CreateFrom(
                IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit> unit1,
                ElectricCurrentUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit1.Unit3, unit2);
        }

        /// <inheritdoc />
        bool ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>, ElectricCurrentUnit>.TryGetComponents(
            [NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>? unit1,
            [NotNullWhen(true)] out ElectricCurrentUnit? unit2)
        {
            throw new NotSupportedException();
        }

        /// <inheritdoc />
        static ICompositeUnit<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit> ICompositeUnit<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit>.CreateFrom(
            MassUnit unit1,
            LengthUnit unit2,
            TimeUnit unit3,
            ElectricCurrentUnit unit4)
        {
            return CreateFrom(unit1, unit2, unit3, unit4);
        }

        /// <inheritdoc />
        public bool TryGetComponents(
            [NotNullWhen(true)] out MassUnit? unit1,
            [NotNullWhen(true)] out LengthUnit? unit2,
            [NotNullWhen(true)] out TimeUnit? unit3,
            [NotNullWhen(true)] out ElectricCurrentUnit? unit4)
        {
            return TryGetComponents<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit>(out unit1, out unit2, out unit3, out unit4);
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> : MassUnit.IBaseMassUnits<CompositeElectricPotentialDifferenceUnitFromMassUnitBuilder>, EnergyUnit.IBaseEnergyUnits<CompositeElectricPotentialDifferenceUnitFromEnergyUnitBuilder>

        {
            /// <inheritdoc />
            public CompositeElectricPotentialDifferenceUnitFromMassUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricPotentialDifferenceUnitFromMassUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricPotentialDifferenceUnitFromMassUnitBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricPotentialDifferenceUnitFromMassUnitBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricPotentialDifferenceUnitFromEnergyUnitBuilder Btu => EnergyUnit.Btu.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricPotentialDifferenceUnitFromEnergyUnitBuilder Calorie => EnergyUnit.Calorie.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeElectricPotentialDifferenceUnitFromEnergyUnitBuilder WattHour => EnergyUnit.WattHour.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricPotentialDifferenceUnitFromEnergyUnitBuilder ElectronVolt => EnergyUnit.ElectronVolt.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricPotentialDifferenceUnitFromEnergyUnitBuilder Joule => EnergyUnit.Joule.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricPotentialDifferenceUnitFromEnergyUnitBuilder Erg => EnergyUnit.Erg.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricPotentialDifferenceUnitFromEnergyUnitBuilder Foe => EnergyUnit.Foe.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricPotentialDifferenceUnitFromEnergyUnitBuilder FootPound => EnergyUnit.FootPound.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableElectricPotentialDifferenceUnits<out TCompositeUnit> : MassUnit.IPrefixableBaseMassUnits<CompositeElectricPotentialDifferenceUnitFromMassUnitBuilder>, EnergyUnit.IPrefixableBaseEnergyUnits<CompositeElectricPotentialDifferenceUnitFromEnergyUnitBuilder>
        {
        }

        /// <inheritdoc />
        public static ElectricPotentialDifferenceUnit CreateFrom(ElectricPotentialUnit unit)
        {
            return Parse(unit.Abbreviation);
        }
    }
}
