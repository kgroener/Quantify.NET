using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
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
            Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<Quantify.NET.Quantities.Units.Base.Composition.Contracts.IntermediateComposedUnit<
                    Quantify.NET.Quantities.Units.EnergyUnit,
                    Quantify.NET.Quantities.Units.MassUnit>,
                Quantify.NET.Quantities.Units.AbsorbedDoseRateUnit>>>>;
using static Quantify.NET.Quantities.Units.AbsorbedDoseRateUnit;

namespace Quantify.NET.Quantities.Units
{
    public sealed record AbsorbedDoseRateUnit : PrefixableUnit<AbsorbedDoseRateUnit, PrefixedAbsorbedDoseRateUnitBuilder, PrefixedAbsorbedDoseRateUnitBuilder>,
                                                IUnitMetadata<AbsorbedDoseRateUnit>,
                                                ICompositeUnit<AbsorbedDoseUnit, TimeUnit>,
                                                ICompositeUnit<EnergyUnit, MassUnit, TimeUnit>

    {
        private AbsorbedDoseRateUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private AbsorbedDoseRateUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(
            abbreviation,
            name,
            conversionToSI,
            conversionFromSI)
        {
        }

        public static CompositeAbsorbedDoseRateFromEnergyUnitBuilder Btu { get; } = EnergyUnit.Btu;
        public static CompositeAbsorbedDoseRateFromEnergyUnitBuilder Calorie { get; } = EnergyUnit.Calorie;
        public static CompositeAbsorbedDoseRateFromEnergyUnitBuilder ElectronVolt { get; } = EnergyUnit.ElectronVolt;
        public static CompositeAbsorbedDoseRateFromEnergyUnitBuilder Erg { get; } = EnergyUnit.Erg;
        public static CompositeAbsorbedDoseRateFromEnergyUnitBuilder Foe { get; } = EnergyUnit.Foe;
        public static CompositeAbsorbedDoseRateFromEnergyUnitBuilder FootPound { get; } = EnergyUnit.FootPound;
        public static CompositeAbsorbedDoseRateFromEnergyUnitBuilder Joule => EnergyUnit.Joule;

        public static CompositeAbsorbedDoseRateUnitBuilder Gray => AbsorbedDoseUnit.Gray;
        public static CompositeAbsorbedDoseRateUnitBuilder Rad => AbsorbedDoseUnit.Rad;

        static ICompositeUnit<AbsorbedDoseUnit, TimeUnit> ICompositeUnit<AbsorbedDoseUnit, TimeUnit>.Create(AbsorbedDoseUnit unit1, TimeUnit unit2)
        {
            return Create(unit1, unit2);
        }

        public bool TryGetComponents([NotNullWhen(true)] out AbsorbedDoseUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<AbsorbedDoseUnit, TimeUnit>(out unit1, out unit2);
        }

        static ICompositeUnit<EnergyUnit, MassUnit, TimeUnit> ICompositeUnit<EnergyUnit, MassUnit, TimeUnit>.Create(EnergyUnit unit1, MassUnit unit2, TimeUnit unit3)
        {
            return Create(unit1, unit2, unit3);
        }

        public bool TryGetComponents([NotNullWhen(true)] out EnergyUnit? unit1, [NotNullWhen(true)] out MassUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3)
        {
            return TryGetComponents<EnergyUnit, MassUnit, TimeUnit>(out unit1, out unit2, out unit3);
        }

        static ICompositeUnit<IntermediateComposedUnit<EnergyUnit, MassUnit>, TimeUnit> ICompositeUnit<IntermediateComposedUnit<EnergyUnit, MassUnit>, TimeUnit>.Create(
            IntermediateComposedUnit<EnergyUnit, MassUnit> unit1,
            TimeUnit unit2)
        {
            return Create(unit1.Unit1, unit1.Unit2, unit2);
        }

        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<EnergyUnit, MassUnit>? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            if (TryGetComponents<EnergyUnit, MassUnit, TimeUnit>(out var unit11, out var unit12, out unit2))
            {
                unit1 = (IntermediateComposedUnit<EnergyUnit, MassUnit>?)IntermediateComposedUnit<EnergyUnit, MassUnit>.Create(unit11, unit12)!;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        public static AbsorbedDoseRateUnit SIBaseUnit => Gray.Per.Second;
        public static Dimensions Dimensions { get; } = new(length: 2, time: -3);

        public static AbsorbedDoseRateUnit Create(AbsorbedDoseUnit absorbedDose, TimeUnit time)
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

        public static AbsorbedDoseRateUnit Create(EnergyUnit energy, MassUnit mass, TimeUnit time)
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

        protected override AbsorbedDoseRateUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new AbsorbedDoseRateUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        protected override AbsorbedDoseRateUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return new AbsorbedDoseRateUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }

        public class PrefixedAbsorbedDoseRateUnitBuilder :
            IPrefixedUnitBuilder<PrefixedAbsorbedDoseRateUnitBuilder, PrefixedAbsorbedDoseRateUnitBuilder>, EnergyUnit.IPrefixableEnergyUnits<CompositeAbsorbedDoseRateFromEnergyUnitBuilder>
        {
            private readonly MetricUnitPrefix _prefix;

            private PrefixedAbsorbedDoseRateUnitBuilder(MetricUnitPrefix prefix)
            {
                _prefix = prefix;
            }

            public CompositeAbsorbedDoseRateUnitBuilder Gray => AbsorbedDoseUnit.Gray.GetPrefixedUnit(_prefix);
            public CompositeAbsorbedDoseRateUnitBuilder Rad => AbsorbedDoseUnit.Rad.GetPrefixedUnit(_prefix);

            public CompositeAbsorbedDoseRateFromEnergyUnitBuilder Joule => EnergyUnit.Joule.GetPrefixedUnit(_prefix);
            public CompositeAbsorbedDoseRateFromEnergyUnitBuilder Calorie => EnergyUnit.Calorie.GetPrefixedUnit(_prefix);
            public CompositeAbsorbedDoseRateFromEnergyUnitBuilder Btu => EnergyUnit.Btu.GetPrefixedUnit(_prefix);
            public CompositeAbsorbedDoseRateFromEnergyUnitBuilder ElectronVolt => EnergyUnit.ElectronVolt.GetPrefixedUnit(_prefix);

            public static PrefixedAbsorbedDoseRateUnitBuilder Create(MetricUnitPrefix prefix)
            {
                return new PrefixedAbsorbedDoseRateUnitBuilder(prefix);
            }
        }
    }
}