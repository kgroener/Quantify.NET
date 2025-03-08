using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using static Quantify.NET.Quantities.Units.EnergyUnit;
using CompositeAbsorbedDoseUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.EnergyUnit,
    Quantify.NET.Quantities.Units.MassUnit, Quantify.NET.Quantities.Units.MassUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.EnergyUnit,
        Quantify.NET.Quantities.Units.AbsorbedDoseUnit>>;

namespace Quantify.NET.Quantities.Units
{
    [GeneratedUnit]
    public sealed partial record AbsorbedDoseUnit : ICompositeUnit<EnergyUnit, MassUnit>, IStaticEnergyUnits<CompositeAbsorbedDoseUnitBuilder>
    {
        [Prefixable]
        public static AbsorbedDoseUnit Gray { get; } = new AbsorbedDoseUnit("Gy", "Gray", 1, true);
        [Prefixable]
        public static AbsorbedDoseUnit Rad { get; } = new AbsorbedDoseUnit("rad", "rad", 0.01, true);
        public static CompositeAbsorbedDoseUnitBuilder Joule => EnergyUnit.Joule;
        public static CompositeAbsorbedDoseUnitBuilder Btu { get; } = EnergyUnit.Btu;
        public static CompositeAbsorbedDoseUnitBuilder Calorie { get; } = EnergyUnit.Calorie;
        public static CompositeAbsorbedDoseUnitBuilder ElectronVolt { get; } = EnergyUnit.ElectronVolt;
        public static CompositeAbsorbedDoseUnitBuilder Erg { get; } = EnergyUnit.Erg;
        public static CompositeAbsorbedDoseUnitBuilder Foe { get; } = EnergyUnit.Foe;
        public static CompositeAbsorbedDoseUnitBuilder FootPound { get; } = EnergyUnit.FootPound;

        public static AbsorbedDoseUnit SIBaseUnit => Joule.Per.Kilo.Gram;
        public static Dimensions Dimensions { get; } = new(length: 2, time: -2);

        static ICompositeUnit<EnergyUnit, MassUnit> ICompositeUnit<EnergyUnit, MassUnit>.Create(EnergyUnit unit1, MassUnit unit2)
        {
            return Create(unit1, unit2);
        }

        public static AbsorbedDoseUnit Create(EnergyUnit energy, MassUnit mass)
        {
            var abbreviation = $"{energy.Abbreviation}.{mass.Abbreviation}⁻¹";
            return GetOrAdd(
                abbreviation,
                abr => new AbsorbedDoseUnit(
                    abr,
                    $"{energy.Name} per {mass.Name}",
                    energy.FactorToBase / mass.FactorToBase,
                    false));
        }

        public bool TryGetComponents([NotNullWhen(true)] out EnergyUnit? unit1, [NotNullWhen(true)] out MassUnit? unit2)
        {
            return TryGetComponents<EnergyUnit, MassUnit>(out unit1, out unit2);
        }

        public partial class CompositeUnitBuilder<TUnitIn, TCompositeUnit> :
            IEnergyUnits<CompositeAbsorbedDoseUnitBuilder>
        {
            public CompositeAbsorbedDoseUnitBuilder Erg => EnergyUnit.Erg.GetPrefixedUnit(_prefix);

            public CompositeAbsorbedDoseUnitBuilder Foe => EnergyUnit.Foe.GetPrefixedUnit(_prefix);

            public CompositeAbsorbedDoseUnitBuilder FootPound => EnergyUnit.FootPound.GetPrefixedUnit(_prefix);


            public CompositeAbsorbedDoseUnitBuilder Btu => EnergyUnit.Btu.GetPrefixedUnit(_prefix);

            public CompositeAbsorbedDoseUnitBuilder Calorie => EnergyUnit.Calorie.GetPrefixedUnit(_prefix);

            public CompositeAbsorbedDoseUnitBuilder ElectronVolt => EnergyUnit.ElectronVolt.GetPrefixedUnit(_prefix);

            public CompositeAbsorbedDoseUnitBuilder Joule => EnergyUnit.Joule.GetPrefixedUnit(_prefix);

            CompositeEnergyUnitBuilder IPrefixableEnergyUnits<CompositeAbsorbedDoseUnitBuilder>.Gram => EnergyUnit.Gram;

            CompositeEnergyUnitBuilder MassUnit.IPrefixableMassUnits<CompositeEnergyUnitBuilder>.Gram => EnergyUnit.Gram;

            CompositeForceUnitBuilder MassUnit.IPrefixableMassUnits<CompositeForceUnitBuilder>.Gram => ForceUnit.Gram;

            CompositeEnergyUnitBuilder MassUnit.IPrefixableMassUnits<CompositeEnergyUnitBuilder>.Ton => EnergyUnit.Ton   ;

            CompositeForceUnitBuilder MassUnit.IPrefixableMassUnits<CompositeForceUnitBuilder>.Ton => ForceUnit.Ton;

            LengthUnit.CompositeUnitBuilder<ForceUnit, EnergyUnit> ForceUnit.IPrefixableForceUnits<LengthUnit.CompositeUnitBuilder<ForceUnit, EnergyUnit>>.Dyne => EnergyUnit.Dyne;

            LengthUnit.CompositeUnitBuilder<ForceUnit, EnergyUnit> ForceUnit.IPrefixableForceUnits<LengthUnit.CompositeUnitBuilder<ForceUnit, EnergyUnit>>.GramForce => EnergyUnit.GramForce;

            LengthUnit.CompositeUnitBuilder<ForceUnit, EnergyUnit> ForceUnit.IPrefixableForceUnits<LengthUnit.CompositeUnitBuilder<ForceUnit, EnergyUnit>>.Newton => EnergyUnit.Newton;

            LengthUnit.CompositeUnitBuilder<ForceUnit, EnergyUnit> ForceUnit.IPrefixableForceUnits<LengthUnit.CompositeUnitBuilder<ForceUnit, EnergyUnit>>.Pond => EnergyUnit.Pond;

            LengthUnit.CompositeUnitBuilder<ForceUnit, EnergyUnit> ForceUnit.IPrefixableForceUnits<LengthUnit.CompositeUnitBuilder<ForceUnit, EnergyUnit>>.Sthène => EnergyUnit.Sthène;

            LengthUnit.CompositeUnitBuilder<ForceUnit, EnergyUnit> ForceUnit.IPrefixableForceUnits<LengthUnit.CompositeUnitBuilder<ForceUnit, EnergyUnit>>.TonForce => EnergyUnit.TonForce;
        }

        public partial interface IPrefixableAbsorbedDoseUnits<out TCompositeUnit> :
            IPrefixableEnergyUnits<CompositeAbsorbedDoseUnitBuilder>
        {

        }
    }
}
