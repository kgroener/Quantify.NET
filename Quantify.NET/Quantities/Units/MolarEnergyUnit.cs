using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositeMolarEnergyUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.EnergyUnit,
    Quantify.NET.Quantities.Units.AmountOfSubstanceUnit,
    Quantify.NET.Quantities.Units.AmountOfSubstanceUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.EnergyUnit,
        Quantify.NET.Quantities.Units.MolarEnergyUnit>>;

using CompositeMolarEnergyUnitFromBaseUnitsBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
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
                    Quantify.NET.Quantities.Units.MassUnit,
                    Quantify.NET.Quantities.Units.LengthUnit,
                    Quantify.NET.Quantities.Units.TimeUnit,
                Quantify.NET.Quantities.Units.AmountOfSubstanceUnit.CompositeUnitBuilder<
                    Quantify.NET.Quantities.Units.MassUnit,
                    Quantify.NET.Quantities.Units.LengthUnit,
                    Quantify.NET.Quantities.Units.TimeUnit,
                    Quantify.NET.Quantities.Units.MolarEnergyUnit>>>>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Molar energy is the amount of energy per amount of substance.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record MolarEnergyUnit :
        ICompositeUnit<EnergyUnit, AmountOfSubstanceUnit>,
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit, AmountOfSubstanceUnit>,
        EnergyUnit.IStaticEnergyUnits<CompositeMolarEnergyUnitBuilder>,
        MassUnit.IStaticMassUnits<CompositeMolarEnergyUnitFromBaseUnitsBuilder>
    {
        /// <inheritdoc/>
        public static CompositeMolarEnergyUnitBuilder Btu { get; } = EnergyUnit.Btu;

        /// <inheritdoc/>
        public static CompositeMolarEnergyUnitBuilder Calorie { get; } = EnergyUnit.Calorie;
        /// <inheritdoc/>
        public static CompositeMolarEnergyUnitBuilder WattHour { get; } = EnergyUnit.WattHour;

        /// <inheritdoc/>
        public static CompositeMolarEnergyUnitBuilder ElectronVolt { get; } = EnergyUnit.ElectronVolt;

        /// <inheritdoc/>
        public static CompositeMolarEnergyUnitBuilder Joule { get; } = EnergyUnit.Joule;

        /// <inheritdoc/>
        public static CompositeMolarEnergyUnitBuilder Erg { get; } = EnergyUnit.Erg;

        /// <inheritdoc/>
        public static CompositeMolarEnergyUnitBuilder Foe { get; } = EnergyUnit.Foe;

        /// <inheritdoc/>
        public static CompositeMolarEnergyUnitBuilder FootPound { get; } = EnergyUnit.FootPound;

        /// <inheritdoc/>
        public static CompositeMolarEnergyUnitFromBaseUnitsBuilder Gram { get; } = MassUnit.Gram;

        /// <inheritdoc/>
        public static CompositeMolarEnergyUnitFromBaseUnitsBuilder Ton { get; } = MassUnit.Ton;

        /// <inheritdoc/>
        public static CompositeMolarEnergyUnitFromBaseUnitsBuilder Pound { get; } = MassUnit.Pound;

        /// <inheritdoc/>
        public static CompositeMolarEnergyUnitFromBaseUnitsBuilder Ounce { get; } = MassUnit.Ounce;

        /// <inheritdoc/>
        public static MolarEnergyUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Squared.Per.Second.Squared.Mole;

        /// <inheritdoc/>
        public static MolarEnergyUnit BaseUnit { get; } = Joule.Per.Mole;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 2, time: -2, amountOfSubstance: -1);

        /// <summary>
        /// Create a new molar energy unit from an energy unit and an amount-of-substance unit.
        /// </summary>
        public static MolarEnergyUnit CreateFrom(EnergyUnit energy, AmountOfSubstanceUnit amountOfSubstance)
        {
            return GetOrAddComposite(energy, amountOfSubstance, static (energyUnit, amountOfSubstanceUnit) =>
            {
                var abbreviation = $"{energyUnit.Abbreviation}·{amountOfSubstanceUnit.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation, abr => UnitName.Of(energyUnit).Per(amountOfSubstanceUnit).Build(unitName => new MolarEnergyUnit(
                    abr,
                    unitName,
                    energyUnit.FactorToBase / amountOfSubstanceUnit.FactorToBase,
                    false)));
            });
        }

        /// <summary>
        /// Create a new molar energy unit from mass/length/time/amount base units.
        /// </summary>
        public static MolarEnergyUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time, AmountOfSubstanceUnit amount)
        {
            return GetOrAddComposite(mass, length, time, amount, static (component1, component2, component3, component4) =>
            {
                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}²·{component3.Abbreviation}⁻²·{component4.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation, abr => UnitName.Of(component1).And(component2, 2).Per(component3, 2).And(component4).Build(unitName => new MolarEnergyUnit(
                    abr,
                    unitName,
                    component1.FactorToBase * component2.FactorToBase * component2.FactorToBase / (component3.FactorToBase * component3.FactorToBase * component4.FactorToBase),
                    false)));
            });
        }

        static ICompositeUnit<EnergyUnit, AmountOfSubstanceUnit> ICompositeUnit<EnergyUnit, AmountOfSubstanceUnit>.CreateFrom(EnergyUnit unit1, AmountOfSubstanceUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static ICompositeUnit<MassUnit, LengthUnit, TimeUnit, AmountOfSubstanceUnit> ICompositeUnit<MassUnit, LengthUnit, TimeUnit, AmountOfSubstanceUnit>.CreateFrom(MassUnit unit1, LengthUnit unit2, TimeUnit unit3, AmountOfSubstanceUnit unit4)
        {
            return CreateFrom(unit1, unit2, unit3, unit4);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out EnergyUnit? unit1, [NotNullWhen(true)] out AmountOfSubstanceUnit? unit2)
        {
            return TryGetComponents<EnergyUnit, AmountOfSubstanceUnit>(out unit1, out unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3, [NotNullWhen(true)] out AmountOfSubstanceUnit? unit4)
        {
            return TryGetComponents<MassUnit, LengthUnit, TimeUnit, AmountOfSubstanceUnit>(out unit1, out unit2, out unit3, out unit4);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>? unit1, [NotNullWhen(true)] out AmountOfSubstanceUnit? unit2)
        {
            if (TryGetComponents<MassUnit, LengthUnit, TimeUnit, AmountOfSubstanceUnit>(out var massUnit, out var lengthUnit, out var timeUnit, out var amountUnit))
            {
                unit1 = new IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>(massUnit, lengthUnit, timeUnit);
                unit2 = amountUnit;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>, AmountOfSubstanceUnit> ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>, AmountOfSubstanceUnit>.CreateFrom(IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit> unit1, AmountOfSubstanceUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit1.Unit3, unit2);
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            EnergyUnit.IBaseEnergyUnits<CompositeMolarEnergyUnitBuilder>,
            MassUnit.IBaseMassUnits<CompositeMolarEnergyUnitFromBaseUnitsBuilder>
        {
            /// <inheritdoc/>
            public CompositeMolarEnergyUnitBuilder Erg => EnergyUnit.Erg.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeMolarEnergyUnitBuilder Foe => EnergyUnit.Foe.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeMolarEnergyUnitBuilder FootPound => EnergyUnit.FootPound.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeMolarEnergyUnitBuilder Btu => EnergyUnit.Btu.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeMolarEnergyUnitBuilder Calorie => EnergyUnit.Calorie.GetPrefixedUnit(_prefix);
            /// <inheritdoc/>
            public CompositeMolarEnergyUnitBuilder WattHour => EnergyUnit.WattHour.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeMolarEnergyUnitBuilder ElectronVolt => EnergyUnit.ElectronVolt.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeMolarEnergyUnitBuilder Joule => EnergyUnit.Joule.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeMolarEnergyUnitFromBaseUnitsBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeMolarEnergyUnitFromBaseUnitsBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeMolarEnergyUnitFromBaseUnitsBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeMolarEnergyUnitFromBaseUnitsBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixableMolarEnergyUnits<out TCompositeUnit> :
            EnergyUnit.IPrefixableBaseEnergyUnits<CompositeMolarEnergyUnitBuilder>,
            MassUnit.IPrefixableBaseMassUnits<CompositeMolarEnergyUnitFromBaseUnitsBuilder>
        {
        }
    }
}