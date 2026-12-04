using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using CompositeElectricPotentialUnitFromMassUnitBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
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
                    Quantify.NET.Quantities.Units.ElectricPotentialUnit>>>>>>;
using CompositeElectricPotentialUnitFromPowerUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.PowerUnit,
    Quantify.NET.Quantities.Units.ElectricCurrentUnit, Quantify.NET.Quantities.Units.ElectricCurrentUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.PowerUnit,
        Quantify.NET.Quantities.Units.ElectricPotentialUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    ///     Electric potential, not to be confused with <see cref="Voltage" /> or <see cref="ElectricPotentialDifference" />,
    ///     is defined as the amount of energy or work needed per unit of electric charge to move the charge from a reference
    ///     point to a specific point in an electric field.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record ElectricPotentialUnit :
        ICompositeUnit<PowerUnit, ElectricCurrentUnit>,
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit>, MassUnit.IStaticMassUnits<CompositeElectricPotentialUnitFromMassUnitBuilder>, PowerUnit.IStaticPowerUnits<CompositeElectricPotentialUnitFromPowerUnitBuilder>
    {
        /// <summary>
        ///     One volt is defined as the electric potential between two points of conducting wire when an electric current of one
        ///     ampere dissipates one watt of power between those points.
        /// </summary>
        [Prefixable]
        public static ElectricPotentialUnit Volt { get; } = new("V", "volt", 1, true);

        /// <inheritdoc />
        public static CompositeElectricPotentialUnitFromMassUnitBuilder Gram { get; } = MassUnit.Gram;

        /// <inheritdoc />
        public static CompositeElectricPotentialUnitFromMassUnitBuilder Ton { get; } = MassUnit.Ton;

        /// <inheritdoc />
        public static CompositeElectricPotentialUnitFromMassUnitBuilder Pound { get; } = MassUnit.Pound;

        /// <inheritdoc />
        public static CompositeElectricPotentialUnitFromMassUnitBuilder Ounce { get; } = MassUnit.Ounce;

        /// <inheritdoc />
        public static CompositeElectricPotentialUnitFromPowerUnitBuilder Watt { get; } = PowerUnit.Watt;

        /// <inheritdoc />
        public static CompositeElectricPotentialUnitFromPowerUnitBuilder ElectricHorsepower { get; } = PowerUnit.ElectricHorsepower;

        /// <inheritdoc />
        public static CompositeElectricPotentialUnitFromPowerUnitBuilder Horsepower { get; } = PowerUnit.Horsepower;

        /// <inheritdoc />
        public static CompositeElectricPotentialUnitFromPowerUnitBuilder MetricHorsepower { get; } = PowerUnit.MetricHorsepower;

        /// <inheritdoc />
        public static CompositeElectricPotentialUnitFromPowerUnitBuilder DecibelMilliwatt { get; } = PowerUnit.DecibelMilliwatt;

        /// <inheritdoc />
        public static ElectricPotentialUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Squared.Per.Second.Cubed.Ampere;
        /// <inheritdoc />
        public static ElectricPotentialUnit BaseUnit { get; } = Volt;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 2, time: -3, electricCurrent: -1);

        /// <summary>
        ///     Creates a new <see cref="ElectricPotentialUnit" /> from the given energy and electric charge units
        /// </summary>
        /// <param name="energy"></param>
        /// <param name="electricCharge"></param>
        /// <returns></returns>
        public static ElectricPotentialUnit CreateFrom(EnergyUnit energy, ElectricChargeUnit electricCharge)
        {
            return GetOrAddComposite(energy, electricCharge, static (energyUnit, electricChargeUnit) =>
            {
                var abbreviation = $"{energyUnit.Abbreviation}·{electricChargeUnit.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(energyUnit).Per(electricChargeUnit).Build(unitName => new ElectricPotentialUnit(
                        abr,
                        unitName,
                        energyUnit.FactorToBase / electricChargeUnit.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        ///     Creates a new <see cref="ElectricPotentialUnit" /> from the given mass, length, time and electric current units
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <param name="electricCurrent"></param>
        /// <returns></returns>
        public static ElectricPotentialUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time, ElectricCurrentUnit electricCurrent)
        {
            return GetOrAddComposite(mass, length, time, electricCurrent, static (component1, component2, component3, component4) =>
            {
                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}²·{component3.Abbreviation}⁻³·{component4.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).And(component2, 2).Per(component3, 3).And(component4).Build(unitName => new ElectricPotentialUnit(
                        abr,
                        unitName,
                        (component1.FactorToBase * component2.FactorToBase * component2.FactorToBase) / (component3.FactorToBase * component3.FactorToBase * component3.FactorToBase * component4.FactorToBase),
                        false)));
            });
        }

        /// <summary>
        ///     Creates a new <see cref="ElectricPotentialUnit" /> from the given power and electric current units
        /// </summary>
        /// <param name="power"></param>
        /// <param name="electricCurrent"></param>
        /// <returns></returns>
        public static ElectricPotentialUnit CreateFrom(PowerUnit power, ElectricCurrentUnit electricCurrent)
        {
            return GetOrAddComposite(power, electricCurrent, static (powerUnit, electricCurrentUnit) =>
            {
                var abbreviation = $"{powerUnit.Abbreviation}·{electricCurrentUnit.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr =>
                    {
                        if (powerUnit.FactorToBase == 0)
                        {
                            return UnitName.Of(powerUnit).Per(electricCurrentUnit).Build(unitName => new ElectricPotentialUnit(
                            abr,
                            unitName,
                            v => powerUnit.Convert((v * electricCurrentUnit.FactorToBase), PowerUnit.SIBaseUnit),
                            v => PowerUnit.SIBaseUnit.Convert(v, powerUnit) / electricCurrentUnit.FactorToBase));
                        }

                        return UnitName.Of(powerUnit).Per(electricCurrentUnit).Build(unitName => new ElectricPotentialUnit(
                            abr,
                            unitName,
                            powerUnit.FactorToBase / electricCurrentUnit.FactorToBase,
                            false));
                    });
            });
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
        static ICompositeUnit<PowerUnit, ElectricCurrentUnit> ICompositeUnit<PowerUnit, ElectricCurrentUnit>.CreateFrom(PowerUnit unit1, ElectricCurrentUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out PowerUnit? unit1, [NotNullWhen(true)] out ElectricCurrentUnit? unit2)
        {
            return TryGetComponents<PowerUnit, ElectricCurrentUnit>(out unit1, out unit2);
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

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> : 
            MassUnit.IBaseMassUnits<CompositeElectricPotentialUnitFromMassUnitBuilder>, 
            PowerUnit.IBasePowerUnits<CompositeElectricPotentialUnitFromPowerUnitBuilder>
        {
            /// <inheritdoc />
            public CompositeElectricPotentialUnitFromMassUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricPotentialUnitFromMassUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricPotentialUnitFromMassUnitBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricPotentialUnitFromMassUnitBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricPotentialUnitFromPowerUnitBuilder Watt => PowerUnit.Watt.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricPotentialUnitFromPowerUnitBuilder ElectricHorsepower => PowerUnit.ElectricHorsepower.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricPotentialUnitFromPowerUnitBuilder Horsepower => PowerUnit.Horsepower.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricPotentialUnitFromPowerUnitBuilder MetricHorsepower => PowerUnit.MetricHorsepower.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableElectricPotentialUnits<out TCompositeUnit> : MassUnit.IPrefixableBaseMassUnits<CompositeElectricPotentialUnitFromMassUnitBuilder>, PowerUnit.IPrefixableBasePowerUnits<CompositeElectricPotentialUnitFromPowerUnitBuilder>
        {
        }
    }
}
