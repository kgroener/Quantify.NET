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
            Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<Quantify.NET.Quantities.Units.Base.Composition.Contracts.IntermediateComposedUnit<
                    Quantify.NET.Quantities.Units.EnergyUnit,
                    Quantify.NET.Quantities.Units.MassUnit>,
                Quantify.NET.Quantities.Units.AbsorbedDoseRateUnit>>>>;
using Quantify.NET.Attributes;
using static Quantify.NET.Quantities.Units.EnergyUnit;
using static Quantify.NET.Quantities.Units.AbsorbedDoseUnit;

namespace Quantify.NET.Quantities.Units
{
    [GeneratedUnit]
    public sealed partial record AbsorbedDoseRateUnit : 
                                                ICompositeUnit<AbsorbedDoseUnit, TimeUnit>, IStaticAbsorbedDoseUnits<CompositeAbsorbedDoseRateUnitBuilder>,
                                                ICompositeUnit<EnergyUnit, MassUnit, TimeUnit>, IStaticEnergyUnits<CompositeAbsorbedDoseRateFromEnergyUnitBuilder>

    {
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

        public partial class CompositeUnitBuilder<TUnitIn, TCompositeUnit> :
            IEnergyUnits<CompositeAbsorbedDoseRateFromEnergyUnitBuilder>,
            IAbsorbedDoseUnits<CompositeAbsorbedDoseRateUnitBuilder>
        {
            public CompositeAbsorbedDoseRateFromEnergyUnitBuilder Erg => EnergyUnit.Erg.GetPrefixedUnit(_prefix);

            public CompositeAbsorbedDoseRateFromEnergyUnitBuilder Foe => EnergyUnit.Foe.GetPrefixedUnit(_prefix);

            public CompositeAbsorbedDoseRateFromEnergyUnitBuilder FootPound => EnergyUnit.FootPound.GetPrefixedUnit(_prefix);


            public CompositeAbsorbedDoseRateFromEnergyUnitBuilder Btu => EnergyUnit.Btu.GetPrefixedUnit(_prefix);

            public CompositeAbsorbedDoseRateFromEnergyUnitBuilder Calorie => EnergyUnit.Calorie.GetPrefixedUnit(_prefix);

            public CompositeAbsorbedDoseRateFromEnergyUnitBuilder ElectronVolt => EnergyUnit.ElectronVolt.GetPrefixedUnit(_prefix);

            public CompositeAbsorbedDoseRateFromEnergyUnitBuilder Joule => EnergyUnit.Joule.GetPrefixedUnit(_prefix);

            public CompositeAbsorbedDoseRateUnitBuilder Gray => AbsorbedDoseUnit.Gray.GetPrefixedUnit(_prefix);

            public CompositeAbsorbedDoseRateUnitBuilder Rad => AbsorbedDoseUnit.Rad.GetPrefixedUnit(_prefix);

            CompositeEnergyUnitBuilder IPrefixableEnergyUnits<CompositeAbsorbedDoseRateFromEnergyUnitBuilder>.Gram => EnergyUnit.Gram;

            CompositeEnergyUnitBuilder MassUnit.IPrefixableMassUnits<CompositeEnergyUnitBuilder>.Gram => EnergyUnit.Gram;

            CompositeForceUnitBuilder MassUnit.IPrefixableMassUnits<CompositeForceUnitBuilder>.Gram => ForceUnit.Gram;

            CompositeEnergyUnitBuilder IPrefixableEnergyUnits<PerCompositeBuilder<EnergyUnit, MassUnit, MassUnit.CompositeUnitBuilder<EnergyUnit, AbsorbedDoseUnit>>>.Gram => EnergyUnit.Gram;

            CompositeEnergyUnitBuilder MassUnit.IPrefixableMassUnits<CompositeEnergyUnitBuilder>.Ton => EnergyUnit.Ton;

            CompositeForceUnitBuilder MassUnit.IPrefixableMassUnits<CompositeForceUnitBuilder>.Ton => ForceUnit.Ton;

            LengthUnit.CompositeUnitBuilder<ForceUnit, EnergyUnit> ForceUnit.IPrefixableForceUnits<LengthUnit.CompositeUnitBuilder<ForceUnit, EnergyUnit>>.Dyne => EnergyUnit.Dyne;

            LengthUnit.CompositeUnitBuilder<ForceUnit, EnergyUnit> ForceUnit.IPrefixableForceUnits<LengthUnit.CompositeUnitBuilder<ForceUnit, EnergyUnit>>.GramForce => EnergyUnit.GramForce;

            LengthUnit.CompositeUnitBuilder<ForceUnit, EnergyUnit> ForceUnit.IPrefixableForceUnits<LengthUnit.CompositeUnitBuilder<ForceUnit, EnergyUnit>>.Newton => EnergyUnit.Newton;

            LengthUnit.CompositeUnitBuilder<ForceUnit, EnergyUnit> ForceUnit.IPrefixableForceUnits<LengthUnit.CompositeUnitBuilder<ForceUnit, EnergyUnit>>.Pond => EnergyUnit.Pond;

            LengthUnit.CompositeUnitBuilder<ForceUnit, EnergyUnit> ForceUnit.IPrefixableForceUnits<LengthUnit.CompositeUnitBuilder<ForceUnit, EnergyUnit>>.Sthène => EnergyUnit.Sthène;

            LengthUnit.CompositeUnitBuilder<ForceUnit, EnergyUnit> ForceUnit.IPrefixableForceUnits<LengthUnit.CompositeUnitBuilder<ForceUnit, EnergyUnit>>.TonForce => EnergyUnit.TonForce;

            PerCompositeBuilder<EnergyUnit, MassUnit, MassUnit.CompositeUnitBuilder<EnergyUnit, AbsorbedDoseUnit>> IPrefixableEnergyUnits<PerCompositeBuilder<EnergyUnit, MassUnit, MassUnit.CompositeUnitBuilder<EnergyUnit, AbsorbedDoseUnit>>>.Btu => AbsorbedDoseUnit.Btu;

            PerCompositeBuilder<EnergyUnit, MassUnit, MassUnit.CompositeUnitBuilder<EnergyUnit, AbsorbedDoseUnit>> IPrefixableEnergyUnits<PerCompositeBuilder<EnergyUnit, MassUnit, MassUnit.CompositeUnitBuilder<EnergyUnit, AbsorbedDoseUnit>>>.Calorie => AbsorbedDoseUnit.Calorie;

            PerCompositeBuilder<EnergyUnit, MassUnit, MassUnit.CompositeUnitBuilder<EnergyUnit, AbsorbedDoseUnit>> IPrefixableEnergyUnits<PerCompositeBuilder<EnergyUnit, MassUnit, MassUnit.CompositeUnitBuilder<EnergyUnit, AbsorbedDoseUnit>>>.ElectronVolt => AbsorbedDoseUnit.ElectronVolt;

            PerCompositeBuilder<EnergyUnit, MassUnit, MassUnit.CompositeUnitBuilder<EnergyUnit, AbsorbedDoseUnit>> IPrefixableEnergyUnits<PerCompositeBuilder<EnergyUnit, MassUnit, MassUnit.CompositeUnitBuilder<EnergyUnit, AbsorbedDoseUnit>>>.Joule => AbsorbedDoseUnit.Joule;
        }

        public partial interface IPrefixableAbsorbedDoseRateUnits<out TCompositeUnit> :
            IPrefixableEnergyUnits<CompositeAbsorbedDoseRateFromEnergyUnitBuilder>,
            IPrefixableAbsorbedDoseUnits<CompositeAbsorbedDoseRateUnitBuilder>
        {

        }
    }
}