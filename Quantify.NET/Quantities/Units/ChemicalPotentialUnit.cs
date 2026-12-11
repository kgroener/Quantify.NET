using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;

using CompositeChemicalPotentialUnitFromEnergyUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.EnergyUnit,
    Quantify.NET.Quantities.Units.AmountOfSubstanceUnit,
    Quantify.NET.Quantities.Units.AmountOfSubstanceUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.EnergyUnit,
        Quantify.NET.Quantities.Units.ChemicalPotentialUnit>>;

using CompositeChemicalPotentialUnitFromBaseUnitsBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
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
                    Quantify.NET.Quantities.Units.AmountOfSubstanceUnit.CompositeUnitBuilder<
                        Quantify.NET.Quantities.Units.MassUnit,
                        Quantify.NET.Quantities.Units.LengthUnit,
                        Quantify.NET.Quantities.Units.TimeUnit,
                        Quantify.NET.Quantities.Units.ChemicalPotentialUnit>>>>>>;
using Quantify.NET.Quantities.Units.Base.Composition;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Chemical potential is a measure of the energy that is stored in a substance due to the arrangement of its atoms or molecules.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record ChemicalPotentialUnit :
        ICompositeUnit<EnergyUnit, AmountOfSubstanceUnit>,
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit, AmountOfSubstanceUnit>,
        EnergyUnit.IStaticEnergyUnits<CompositeChemicalPotentialUnitFromEnergyUnitBuilder>,
        MassUnit.IStaticMassUnits<CompositeChemicalPotentialUnitFromBaseUnitsBuilder>
    {
        /// <inheritdoc/>
        public static CompositeChemicalPotentialUnitFromEnergyUnitBuilder Btu { get; } = EnergyUnit.Btu;

        /// <inheritdoc/>
        public static CompositeChemicalPotentialUnitFromEnergyUnitBuilder Calorie { get; } = EnergyUnit.Calorie;
        /// <inheritdoc/>
        public static CompositeChemicalPotentialUnitFromEnergyUnitBuilder WattHour { get; } = EnergyUnit.WattHour;

        /// <inheritdoc/>
        public static CompositeChemicalPotentialUnitFromEnergyUnitBuilder ElectronVolt { get; } = EnergyUnit.ElectronVolt;

        /// <inheritdoc/>
        public static CompositeChemicalPotentialUnitFromEnergyUnitBuilder Joule { get; } = EnergyUnit.Joule;

        /// <inheritdoc/>
        public static CompositeChemicalPotentialUnitFromEnergyUnitBuilder Erg { get; } = EnergyUnit.Erg;

        /// <inheritdoc/>
        public static CompositeChemicalPotentialUnitFromEnergyUnitBuilder Foe { get; } = EnergyUnit.Foe;

        /// <inheritdoc/>
        public static CompositeChemicalPotentialUnitFromEnergyUnitBuilder FootPound { get; } = EnergyUnit.FootPound;

        /// <inheritdoc/>
        public static CompositeChemicalPotentialUnitFromBaseUnitsBuilder Gram { get; } = MassUnit.Gram;

        /// <inheritdoc/>
        public static CompositeChemicalPotentialUnitFromBaseUnitsBuilder Ton { get; } = MassUnit.Ton;

        /// <inheritdoc/>
        public static CompositeChemicalPotentialUnitFromBaseUnitsBuilder Pound { get; } = MassUnit.Pound;

        /// <inheritdoc/>
        public static CompositeChemicalPotentialUnitFromBaseUnitsBuilder Ounce { get; } = MassUnit.Ounce;

        /// <inheritdoc/>
        public static ChemicalPotentialUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Squared.Per.Second.Squared.Mole;

        /// <inheritdoc/>
        public static ChemicalPotentialUnit BaseUnit { get; } = Joule.Per.Mole;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 2, time: -2, amountOfSubstance: -1);

        /// <summary>
        /// Creates a new instance of <see cref="ChemicalPotentialUnit"/> from the specified <paramref name="energy"/> and <paramref name="amountOfSubstance"/> units.
        /// </summary>
        /// <param name="energy"></param>
        /// <param name="amountOfSubstance"></param>
        /// <returns></returns>
        public static ChemicalPotentialUnit CreateFrom(EnergyUnit energy, AmountOfSubstanceUnit amountOfSubstance)
        {
            return GetOrAddComposite(energy, amountOfSubstance, static (energyUnit, amountOfSubstanceUnit) =>
            {
                var abbreviation = $"{energyUnit.Abbreviation}·{amountOfSubstanceUnit.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation, (abr) =>
                    UnitName.Of(energyUnit).Per(amountOfSubstanceUnit).Build(unitName => new ChemicalPotentialUnit(
                        abr,
                        unitName,
                        energyUnit.FactorToBase / amountOfSubstanceUnit.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        /// Creates a new instance of <see cref="ChemicalPotentialUnit"/> from the specified <paramref name="mass"/>, <paramref name="length"/>, <paramref name="time"/>, and <paramref name="amountOfSubstance"/> units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <param name="amountOfSubstance"></param>
        /// <returns></returns>
        public static ChemicalPotentialUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time, AmountOfSubstanceUnit amountOfSubstance)
        {
            return GetOrAddComposite(mass, length, time, amountOfSubstance, static (component1, component2, component3, component4) =>
            {
                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}²·{component3.Abbreviation}⁻²·{component4.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation, (abr) =>
                    UnitName.Of(component1).And(component2, 2).Per(component3, 2).And(component4).Build(unitName => new ChemicalPotentialUnit(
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

        static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>, AmountOfSubstanceUnit> ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>, AmountOfSubstanceUnit>.CreateFrom(IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit> unit1, AmountOfSubstanceUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit1.Unit3, unit2);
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

        bool ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>, AmountOfSubstanceUnit>.TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>? unit1, [NotNullWhen(true)] out AmountOfSubstanceUnit? unit2)
        {
            if (TryGetComponents(out MassUnit? mass, out LengthUnit? length, out TimeUnit? time, out unit2))
            {
                unit1 = new IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>(mass, length, time);
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            EnergyUnit.IBaseEnergyUnits<CompositeChemicalPotentialUnitFromEnergyUnitBuilder>,
            MassUnit.IBaseMassUnits<CompositeChemicalPotentialUnitFromBaseUnitsBuilder>
        {
            /// <inheritdoc/>
            public CompositeChemicalPotentialUnitFromBaseUnitsBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeChemicalPotentialUnitFromBaseUnitsBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeChemicalPotentialUnitFromBaseUnitsBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeChemicalPotentialUnitFromBaseUnitsBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeChemicalPotentialUnitFromEnergyUnitBuilder Erg => EnergyUnit.Erg.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeChemicalPotentialUnitFromEnergyUnitBuilder Foe => EnergyUnit.Foe.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeChemicalPotentialUnitFromEnergyUnitBuilder FootPound => EnergyUnit.FootPound.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeChemicalPotentialUnitFromEnergyUnitBuilder Btu => EnergyUnit.Btu.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeChemicalPotentialUnitFromEnergyUnitBuilder Calorie => EnergyUnit.Calorie.GetPrefixedUnit(_prefix);
            /// <inheritdoc/>
            public CompositeChemicalPotentialUnitFromEnergyUnitBuilder WattHour => EnergyUnit.WattHour.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeChemicalPotentialUnitFromEnergyUnitBuilder ElectronVolt => EnergyUnit.ElectronVolt.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeChemicalPotentialUnitFromEnergyUnitBuilder Joule => EnergyUnit.Joule.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableChemicalPotentialUnits<out TCompositeUnit>:
            EnergyUnit.IPrefixableBaseEnergyUnits<CompositeChemicalPotentialUnitFromEnergyUnitBuilder>,
            MassUnit.IPrefixableBaseMassUnits<CompositeChemicalPotentialUnitFromBaseUnitsBuilder>
        {

        }
    }
}
