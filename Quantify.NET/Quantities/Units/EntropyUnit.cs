using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;
using CompositeEntropyUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.EnergyUnit,
    Quantify.NET.Quantities.Units.TemperatureUnit,
    Quantify.NET.Quantities.Units.TemperatureUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.EnergyUnit,
        Quantify.NET.Quantities.Units.EntropyUnit>>;

using CompositeEntropyUnitFromMassBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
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
               Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
                   Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
                   Quantify.NET.Quantities.Units.MassUnit,
                   Quantify.NET.Quantities.Units.LengthUnit>,
               Quantify.NET.Quantities.Units.TimeUnit,
               Quantify.NET.Quantities.Units.TemperatureUnit.CompositeUnitBuilder<
                   Quantify.NET.Quantities.Units.MassUnit,
                   Quantify.NET.Quantities.Units.LengthUnit,
                   Quantify.NET.Quantities.Units.TimeUnit,
                   Quantify.NET.Quantities.Units.EntropyUnit>>>>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Entropy is a scientific concept, most commonly associated with states of disorder, randomness, or uncertainty. It is a measure of the amount of energy in a physical system that is not available to do work.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record EntropyUnit :
        ICompositeUnit<EnergyUnit, TemperatureUnit>, EnergyUnit.IStaticEnergyUnits<CompositeEntropyUnitBuilder>,
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit, TemperatureUnit>, MassUnit.IStaticMassUnits<CompositeEntropyUnitFromMassBuilder>
    {
        /// <inheritdoc/>
        public static CompositeEntropyUnitBuilder Btu { get; } = EnergyUnit.Btu;

        /// <inheritdoc/>
        public static CompositeEntropyUnitBuilder Calorie { get; } = EnergyUnit.Calorie;
        /// <inheritdoc/>
        public static CompositeEntropyUnitBuilder WattHour { get; } = EnergyUnit.WattHour;

        /// <inheritdoc/>
        public static CompositeEntropyUnitBuilder ElectronVolt { get; } = EnergyUnit.ElectronVolt;

        /// <inheritdoc/>
        public static CompositeEntropyUnitBuilder Joule { get; } = EnergyUnit.Joule;

        /// <inheritdoc/>
        public static CompositeEntropyUnitBuilder Erg { get; } = EnergyUnit.Erg;

        /// <inheritdoc/>
        public static CompositeEntropyUnitBuilder Foe { get; } = EnergyUnit.Foe;

        /// <inheritdoc/>
        public static CompositeEntropyUnitBuilder FootPound { get; } = EnergyUnit.FootPound;

        /// <inheritdoc/>
        public static CompositeEntropyUnitFromMassBuilder Gram { get; } = MassUnit.Gram;

        /// <inheritdoc/>
        public static CompositeEntropyUnitFromMassBuilder Ton { get; } = MassUnit.Ton;

        /// <inheritdoc/>
        public static CompositeEntropyUnitFromMassBuilder Pound { get; } = MassUnit.Pound;

        /// <inheritdoc/>
        public static CompositeEntropyUnitFromMassBuilder Ounce { get; } = MassUnit.Ounce;

        /// <inheritdoc/>
        public static EntropyUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Squared.Per.Second.Squared.Kelvin;

        /// <inheritdoc/>
        public static EntropyUnit BaseUnit { get; } = Joule.Per.Kelvin;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 2, time: -2, temperature: -1);

        /// <summary>
        ///  Creates a new instance of the <see cref="EntropyUnit"/> class from the specified energy and temperature units.
        /// </summary>
        /// <param name="energy"></param>
        /// <param name="temperature"></param>
        /// <returns></returns>
        public static EntropyUnit CreateFrom(EnergyUnit energy, TemperatureUnit temperature)
        {
            return GetOrAddComposite(energy, temperature, static (energyUnit, temperatureUnit) =>
            {
                var abbreviation = $"{energyUnit.Abbreviation}·{temperatureUnit.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation,
                    (abr) => UnitName.Of(energyUnit).Per(temperatureUnit).Build(unitName => new EntropyUnit(
                        abr,
                        unitName,
                        energyUnit.FactorToBase / temperatureUnit.AsDelta<TemperatureDifferenceUnit>().FactorToBase,
                        false)));
            });
        }

        /// <summary>
        ///  Creates a new instance of the <see cref="EntropyUnit"/> class from the specified mass, length, time, and temperature units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <param name="temperature"></param>
        /// <returns></returns>
        public static EntropyUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time, TemperatureUnit temperature)
        {
            return GetOrAddComposite(mass, length, time, temperature, static (component1, component2, component3, component4) =>
            {
                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}²·{component3.Abbreviation}⁻²·{component4.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation,
                    (abr) => UnitName.Of(component1).And(component2, 2).Per(component3, 2).And(component4).Build(unitName => new EntropyUnit(
                        abr,
                        unitName,
                        component1.FactorToBase * component2.FactorToBase * component2.FactorToBase / (component3.FactorToBase * component3.FactorToBase * component4.AsDelta<TemperatureDifferenceUnit>().FactorToBase),
                        false)));
            });
        }

        static ICompositeUnit<EnergyUnit, TemperatureUnit> ICompositeUnit<EnergyUnit, TemperatureUnit>.CreateFrom(EnergyUnit unit1, TemperatureUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static ICompositeUnit<MassUnit, LengthUnit, TimeUnit, TemperatureUnit> ICompositeUnit<MassUnit, LengthUnit, TimeUnit, TemperatureUnit>.CreateFrom(MassUnit unit1, LengthUnit unit2, TimeUnit unit3, TemperatureUnit unit4)
        {
            return CreateFrom(unit1, unit2, unit3, unit4);
        }

        static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>, TemperatureUnit> ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>, TemperatureUnit>.CreateFrom(IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit> unit1, TemperatureUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit1.Unit3, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out EnergyUnit? unit1, [NotNullWhen(true)] out TemperatureUnit? unit2)
        {
            return TryGetComponents<EnergyUnit, TemperatureUnit>(out unit1, out unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3, [NotNullWhen(true)] out TemperatureUnit? unit4)
        {
            return TryGetComponents<MassUnit, LengthUnit, TimeUnit, TemperatureUnit>(out unit1, out unit2, out unit3, out unit4);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>? unit1, [NotNullWhen(true)] out TemperatureUnit? unit2)
        {
            if (TryGetComponents<MassUnit, LengthUnit, TimeUnit, TemperatureUnit>(out var unit1a, out var unit2a, out var unit3a, out unit2))
            {
                unit1 = new IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>(unit1a!, unit2a!, unit3a!);
                return true;
            }

            unit1 = null;
            return false;
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            EnergyUnit.IBaseEnergyUnits<CompositeEntropyUnitBuilder>,
            MassUnit.IBaseMassUnits<CompositeEntropyUnitFromMassBuilder>
        {
        /// <inheritdoc/>
            public CompositeEntropyUnitFromMassBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);

        /// <inheritdoc/>
            public CompositeEntropyUnitFromMassBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);

        /// <inheritdoc/>
            public CompositeEntropyUnitFromMassBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

        /// <inheritdoc/>
            public CompositeEntropyUnitFromMassBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);

        /// <inheritdoc/>
            public CompositeEntropyUnitBuilder Erg => EnergyUnit.Erg.GetPrefixedUnit(_prefix);

        /// <inheritdoc/>
            public CompositeEntropyUnitBuilder Foe => EnergyUnit.Foe.GetPrefixedUnit(_prefix);

        /// <inheritdoc/>
            public CompositeEntropyUnitBuilder FootPound => EnergyUnit.FootPound.GetPrefixedUnit(_prefix);

        /// <inheritdoc/>
            public CompositeEntropyUnitBuilder Btu => EnergyUnit.Btu.GetPrefixedUnit(_prefix);

        /// <inheritdoc/>
            public CompositeEntropyUnitBuilder Calorie => EnergyUnit.Calorie.GetPrefixedUnit(_prefix);
            /// <inheritdoc/>
            public CompositeEntropyUnitBuilder WattHour => EnergyUnit.WattHour.GetPrefixedUnit(_prefix);

        /// <inheritdoc/>
            public CompositeEntropyUnitBuilder ElectronVolt => EnergyUnit.ElectronVolt.GetPrefixedUnit(_prefix);

        /// <inheritdoc/>
            public CompositeEntropyUnitBuilder Joule => EnergyUnit.Joule.GetPrefixedUnit(_prefix);
        }


        partial interface IPrefixableEntropyUnits<out TCompositeUnit> :
            EnergyUnit.IPrefixableBaseEnergyUnits<CompositeEntropyUnitBuilder>,
            MassUnit.IPrefixableBaseMassUnits<CompositeEntropyUnitFromMassBuilder>
        {
        }
    }
}
