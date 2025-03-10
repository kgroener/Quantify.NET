using System;
using System.Diagnostics.CodeAnalysis;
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
                                                ICompositeUnit<EnergyUnit, MassUnit, TimeUnit>, IStaticEnergyUnits<CompositeAbsorbedDoseRateFromEnergyUnitBuilder>

    {
        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromEnergyUnitBuilder Btu { get; } = EnergyUnit.Btu;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromEnergyUnitBuilder Calorie { get; } = EnergyUnit.Calorie;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromEnergyUnitBuilder ElectronVolt { get; } = EnergyUnit.ElectronVolt;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromEnergyUnitBuilder Erg { get; } = EnergyUnit.Erg;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromEnergyUnitBuilder Foe { get; } = EnergyUnit.Foe;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromEnergyUnitBuilder FootPound { get; } = EnergyUnit.FootPound;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateFromEnergyUnitBuilder Joule => EnergyUnit.Joule;

        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateUnitBuilder Gray => AbsorbedDoseUnit.Gray;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseRateUnitBuilder Rad => AbsorbedDoseUnit.Rad;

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

        /// <inheritdoc />
        public static AbsorbedDoseRateUnit SIBaseUnit => Gray.Per.Second;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: 2, time: -3);

        /// <inheritdoc />
        public static AbsorbedDoseRateUnit CreateFrom(AbsorbedDoseUnit absorbedDose, TimeUnit time)
        {
            var abbreviation = $"{absorbedDose.Abbreviation}.{time.Abbreviation}⁻¹";
            return GetOrAdd(
                abbreviation,
                abr => new AbsorbedDoseRateUnit(
                    abr,
                    $"{absorbedDose.Name} per {time.Name}",
                    absorbedDose.FactorToBase / time.FactorToBase,
                    false));
        }

        /// <inheritdoc />
        public static AbsorbedDoseRateUnit CreateFrom(EnergyUnit energy, MassUnit mass, TimeUnit time)
        {
            var abbreviation = $"{energy.Abbreviation}.{mass.Abbreviation}⁻¹.{time.Abbreviation}⁻¹";
            return GetOrAdd(
                abbreviation,
                abr => new AbsorbedDoseRateUnit(
                    abr,
                    $"{energy.Name} per {mass.Name} per {time.Name}",
                    energy.FactorToBase / mass.FactorToBase / time.FactorToBase,
                    false));
        }

        public partial class CompositeUnitBuilderBase<TSelf, TUnitIn, TCompositeUnit> :
            IBaseEnergyUnits<CompositeAbsorbedDoseRateFromEnergyUnitBuilder>,
            IBaseAbsorbedDoseUnits<CompositeAbsorbedDoseRateUnitBuilder>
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
            public CompositeAbsorbedDoseRateFromEnergyUnitBuilder ElectronVolt => EnergyUnit.ElectronVolt.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAbsorbedDoseRateFromEnergyUnitBuilder Joule => EnergyUnit.Joule.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAbsorbedDoseRateUnitBuilder Gray => AbsorbedDoseUnit.Gray.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAbsorbedDoseRateUnitBuilder Rad => AbsorbedDoseUnit.Rad.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableAbsorbedDoseRateUnits<out TCompositeUnit> :
            IPrefixableBaseEnergyUnits<CompositeAbsorbedDoseRateFromEnergyUnitBuilder>,
            IPrefixableBaseAbsorbedDoseUnits<CompositeAbsorbedDoseRateUnitBuilder>
        {

        }
    }
}