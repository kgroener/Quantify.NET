using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using static Quantify.NET.Quantities.Units.EnergyUnit;
using static Quantify.NET.Quantities.Units.MassUnit;
using CompositeActionUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.EnergyUnit,
    Quantify.NET.Quantities.Units.FrequencyUnit, Quantify.NET.Quantities.Units.FrequencyUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.EnergyUnit,
        Quantify.NET.Quantities.Units.ActionUnit>>;
using CompositeActionUnitFromMassBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.MassUnit, Quantify.NET.Quantities.Units.Base.Composition.CubedUnitBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.LengthUnit, Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
            Quantify.NET.Quantities.Units.MassUnit,
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
                    Quantify.NET.Quantities.Units.MassUnit,
                    Quantify.NET.Quantities.Units.LengthUnit>,
                Quantify.NET.Quantities.Units.ActionUnit>>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    ///  Action is a scalar quantity that describes how the balance of kinetic versus potential energy of a physical system changes with trajectory
    /// </summary>
    [GeneratedUnit]
    public sealed partial record ActionUnit :
                                      ICompositeUnit<EnergyUnit, FrequencyUnit>, IStaticEnergyUnits<CompositeActionUnitBuilder>,
                                      ICompositeUnit<EnergyUnit, TimeUnit>,
                                      ICompositeUnit<MassUnit, LengthUnit, TimeUnit>, IStaticMassUnits<CompositeActionUnitFromMassBuilder>
    {
        /// <inheritdoc />
        public static CompositeActionUnitBuilder Btu { get; } = EnergyUnit.Btu;
        /// <inheritdoc />
        public static CompositeActionUnitBuilder Calorie { get; } = EnergyUnit.Calorie;
        /// <inheritdoc />
        public static CompositeActionUnitBuilder WattHour { get; } = EnergyUnit.WattHour;
        /// <inheritdoc />
        public static CompositeActionUnitBuilder ElectronVolt { get; } = EnergyUnit.ElectronVolt;
        /// <inheritdoc />
        public static CompositeActionUnitBuilder Joule { get; } = EnergyUnit.Joule;
        /// <inheritdoc />
        public static CompositeActionUnitBuilder Erg { get; } = EnergyUnit.Erg;
        /// <inheritdoc />
        public static CompositeActionUnitBuilder Foe { get; } = EnergyUnit.Foe;
        /// <inheritdoc />
        public static CompositeActionUnitBuilder FootPound { get; } = EnergyUnit.FootPound;
        /// <inheritdoc />
        public static CompositeActionUnitFromMassBuilder Gram { get; } = MassUnit.Gram;
        /// <inheritdoc />
        public static CompositeActionUnitFromMassBuilder Ounce { get; } = MassUnit.Ounce;
        /// <inheritdoc />
        public static CompositeActionUnitFromMassBuilder Pound { get; } = MassUnit.Pound;
        /// <inheritdoc />
        public static CompositeActionUnitFromMassBuilder Ton { get; } = MassUnit.Ton;

        /// <inheritdoc />
        public static ActionUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Cubed.Per.Second;

        /// <summary>
        /// The base unit of action in the International System of Units is the Joule per Hertz.
        /// </summary>
        public static ActionUnit BaseUnit { get; } = Joule.Per.Hertz;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 2, time: -1);

        static ICompositeUnit<EnergyUnit, FrequencyUnit> ICompositeUnit<EnergyUnit, FrequencyUnit>.CreateFrom(EnergyUnit unit1, FrequencyUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out EnergyUnit? unit1, [NotNullWhen(true)] out FrequencyUnit? unit2)
        {
            return TryGetComponents<EnergyUnit, FrequencyUnit>(out unit1, out unit2);
        }

        static ICompositeUnit<EnergyUnit, TimeUnit> ICompositeUnit<EnergyUnit, TimeUnit>.CreateFrom(EnergyUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out EnergyUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<EnergyUnit, TimeUnit>(out unit1, out unit2);
        }

        static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit> ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit>.CreateFrom(
            IntermediateComposedUnit<MassUnit, LengthUnit> unit1,
            TimeUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        bool ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit>.TryGetComponents(
            [NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, LengthUnit>? unit1,
            [NotNullWhen(true)] out TimeUnit? unit2)
        {
            if (TryGetComponents<MassUnit, LengthUnit, TimeUnit>(out var unit11, out var unit12, out unit2))
            {
                unit1 = (IntermediateComposedUnit<MassUnit, LengthUnit>)IntermediateComposedUnit<MassUnit, LengthUnit>.CreateFrom(unit11, unit12);
                return true;
            }

            unit1 = null;
            return false;
        }

        static ICompositeUnit<MassUnit, LengthUnit, TimeUnit> ICompositeUnit<MassUnit, LengthUnit, TimeUnit>.CreateFrom(MassUnit unit1, LengthUnit unit2, TimeUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        bool ICompositeUnit<MassUnit, LengthUnit, TimeUnit>.TryGetComponents(
            [NotNullWhen(true)] out MassUnit? unit1,
            [NotNullWhen(true)] out LengthUnit? unit2,
            [NotNullWhen(true)] out TimeUnit? unit3)
        {
            return TryGetComponents(out unit1, out unit2, out unit3);
        }

        

        /// <summary>
        ///    Create a new ActionUnit from the given energy and frequency units.
        /// </summary>
        /// <param name="energy"></param>
        /// <param name="frequency"></param>
        /// <returns></returns>
        public static ActionUnit CreateFrom(EnergyUnit energy, FrequencyUnit frequency)
        {
            return GetOrAddComposite(energy, frequency, static (energyUnit, frequencyUnit) =>
            {
                // Avoid units like "Joule per per second"
                if (frequencyUnit.TryGetTimeComponent(out var time))
                {
                    return CreateFrom(energyUnit, time);
                }

                var abbreviation = $"{energyUnit.Abbreviation}·{frequencyUnit.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(energyUnit).Per(frequencyUnit).Build(unitName => new ActionUnit(
                        abr,
                        unitName,
                        energyUnit.FactorToBase / frequencyUnit.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        ///   Create a new ActionUnit from the given energy and time units.
        /// </summary>
        /// <param name="energy"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static ActionUnit CreateFrom(EnergyUnit energy, TimeUnit time)
        {
            return GetOrAddComposite(energy, time, static (energyUnit, timeUnit) =>
            {
                var abbreviation = $"{energyUnit.Abbreviation}·{timeUnit.Abbreviation}";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(energyUnit).And(timeUnit).Build(unitName => new ActionUnit(
                        abr,
                        unitName,
                        energyUnit.FactorToBase * timeUnit.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        ///  Create a new ActionUnit from the given mass, length and time units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static ActionUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(mass, length, time, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}²·{component3}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).And(component2, 2).Per(component3).Build(unitName => new ActionUnit(
                        abr,
                        unitName,
                        component1.FactorToBase * component2.FactorToBase * component2.FactorToBase / component3.FactorToBase,
                        false)));
            });
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            IBaseEnergyUnits<CompositeActionUnitBuilder>,
            IBaseMassUnits<CompositeActionUnitFromMassBuilder>
        {
            /// <inheritdoc />
            public CompositeActionUnitBuilder Erg => EnergyUnit.Erg.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeActionUnitBuilder Foe => EnergyUnit.Foe.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeActionUnitBuilder FootPound => EnergyUnit.FootPound.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeActionUnitBuilder Btu => EnergyUnit.Btu.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeActionUnitBuilder Calorie => EnergyUnit.Calorie.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeActionUnitBuilder WattHour => EnergyUnit.WattHour.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeActionUnitBuilder ElectronVolt => EnergyUnit.ElectronVolt.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeActionUnitBuilder Joule => EnergyUnit.Joule.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeActionUnitFromMassBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeActionUnitFromMassBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeActionUnitFromMassBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeActionUnitFromMassBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableActionUnits<out TCompositeUnit> :
            IPrefixableBaseEnergyUnits<CompositeActionUnitBuilder>,
            IPrefixableBaseMassUnits<CompositeActionUnitFromMassBuilder>
        {

        }
    }
}