using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Quantify.NET.Quantities.Units.AbsorbedDoseUnit;
using static Quantify.NET.Quantities.Units.EnergyUnit;
using CompositeAbsorbedDoseUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.EnergyUnit,
    Quantify.NET.Quantities.Units.MassUnit,
    Quantify.NET.Quantities.Units.MassUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.EnergyUnit,
        Quantify.NET.Quantities.Units.AbsorbedDoseUnit>>;

namespace Quantify.NET.Quantities.Units
{
    public sealed record AbsorbedDoseUnit : PrefixableUnit<AbsorbedDoseUnit, PrefixedAbsorbedDoseUnitBuilder, PrefixedAbsorbedDoseUnitBuilder>, 
        IUnitMetadata<AbsorbedDoseUnit>,
        ICompositeUnit<EnergyUnit, MassUnit>
    {
        private AbsorbedDoseUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private AbsorbedDoseUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }

        public static AbsorbedDoseUnit Gray { get; } = new AbsorbedDoseUnit("Gy", "Gray", 1, true);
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
            return new AbsorbedDoseUnit(
                $"{energy.Abbreviation}.{mass.Abbreviation}⁻¹",
                $"{energy.Name} per {mass.Name}",
                energy.FactorToBase / mass.FactorToBase,
                false);
        }

        public bool TryGetComponents([NotNullWhen(true)] out EnergyUnit? unit1, [NotNullWhen(true)] out MassUnit? unit2)
        {
            return TryGetComponents<EnergyUnit, MassUnit>(out unit1, out unit2);
        }

        protected override AbsorbedDoseUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new AbsorbedDoseUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        protected override AbsorbedDoseUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return new AbsorbedDoseUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }

        public class PrefixedAbsorbedDoseUnitBuilder : IPrefixedUnitBuilder<PrefixedAbsorbedDoseUnitBuilder, PrefixedAbsorbedDoseUnitBuilder>, IPrefixableEnergyUnits<CompositeAbsorbedDoseUnitBuilder>
        {
            private readonly MetricUnitPrefix _prefix;

            private PrefixedAbsorbedDoseUnitBuilder(MetricUnitPrefix prefix)
            {
                _prefix = prefix;
            }

            public CompositeAbsorbedDoseUnitBuilder Joule => EnergyUnit.Joule.GetPrefixedUnit(_prefix);
            public CompositeAbsorbedDoseUnitBuilder Calorie => EnergyUnit.Calorie.GetPrefixedUnit(_prefix);
            public CompositeAbsorbedDoseUnitBuilder Btu => EnergyUnit.Btu.GetPrefixedUnit(_prefix);
            public CompositeAbsorbedDoseUnitBuilder ElectronVolt => EnergyUnit.ElectronVolt.GetPrefixedUnit(_prefix);
            public AbsorbedDoseUnit Gray => AbsorbedDoseUnit.Gray.GetPrefixedUnit(_prefix);
            public AbsorbedDoseUnit Rad => AbsorbedDoseUnit.Rad.GetPrefixedUnit(_prefix);

            public static PrefixedAbsorbedDoseUnitBuilder Create(MetricUnitPrefix prefix)
            {
                return new PrefixedAbsorbedDoseUnitBuilder(prefix);
            }
        }
    }
}
