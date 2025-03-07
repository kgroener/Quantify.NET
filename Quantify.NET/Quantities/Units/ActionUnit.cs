using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using static Quantify.NET.Quantities.Units.ActionUnit;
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
            Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<Quantify.NET.Quantities.Units.Base.Composition.Contracts.IntermediateComposedUnit<
                    Quantify.NET.Quantities.Units.MassUnit,
                    Quantify.NET.Quantities.Units.LengthUnit>,
                Quantify.NET.Quantities.Units.ActionUnit>>>>;

namespace Quantify.NET.Quantities.Units
{
    public sealed record ActionUnit : PrefixableUnit<ActionUnit, PrefixedActionUnitBuilder, PrefixedActionUnitBuilder>,
                                      IUnitMetadata<ActionUnit>,
                                      ICompositeUnit<EnergyUnit, FrequencyUnit>,
                                      ICompositeUnit<EnergyUnit, TimeUnit>,
                                      ICompositeUnit<MassUnit, LengthUnit, TimeUnit>
    {
        private ActionUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private ActionUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }

        public static CompositeActionUnitBuilder Btu => EnergyUnit.Btu;
        public static CompositeActionUnitBuilder Calorie => EnergyUnit.Calorie;
        public static CompositeActionUnitBuilder ElectronVolt => EnergyUnit.ElectronVolt;

        public static CompositeActionUnitBuilder Joule => EnergyUnit.Joule;
        public static CompositeActionUnitFromMassBuilder Gram => MassUnit.Gram;
        public static CompositeActionUnitFromMassBuilder Ounce => MassUnit.Ounce;
        public static CompositeActionUnitFromMassBuilder Pound => MassUnit.Pound;
        public static CompositeActionUnitFromMassBuilder Ton => MassUnit.Ton;

        static ICompositeUnit<EnergyUnit, FrequencyUnit> ICompositeUnit<EnergyUnit, FrequencyUnit>.Create(EnergyUnit unit1, FrequencyUnit unit2)
        {
            return Create(unit1, unit2);
        }

        public bool TryGetComponents([NotNullWhen(true)] out EnergyUnit? unit1, [NotNullWhen(true)] out FrequencyUnit? unit2)
        {
            return TryGetComponents<EnergyUnit, FrequencyUnit>(out unit1, out unit2);
        }

        static ICompositeUnit<EnergyUnit, TimeUnit> ICompositeUnit<EnergyUnit, TimeUnit>.Create(EnergyUnit unit1, TimeUnit unit2)
        {
            return Create(unit1, unit2);
        }

        public bool TryGetComponents([NotNullWhen(true)] out EnergyUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<EnergyUnit, TimeUnit>(out unit1, out unit2);
        }

        static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit> ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit>.Create(
            IntermediateComposedUnit<MassUnit, LengthUnit> unit1,
            TimeUnit unit2)
        {
            return Create(unit1.Unit1, unit1.Unit2, unit2);
        }

        bool ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit>.TryGetComponents(
            [NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, LengthUnit>? unit1,
            [NotNullWhen(true)] out TimeUnit? unit2)
        {
            if (TryGetComponents<MassUnit, LengthUnit, TimeUnit>(out var unit11, out var unit12, out unit2))
            {
                unit1 = (IntermediateComposedUnit<MassUnit, LengthUnit>)IntermediateComposedUnit<MassUnit, LengthUnit>.Create(unit11, unit12);
                return true;
            }

            unit1 = null;
            return false;
        }

        static ICompositeUnit<MassUnit, LengthUnit, TimeUnit> ICompositeUnit<MassUnit, LengthUnit, TimeUnit>.Create(MassUnit unit1, LengthUnit unit2, TimeUnit unit3)
        {
            return Create(unit1, unit2, unit3);
        }

        bool ICompositeUnit<MassUnit, LengthUnit, TimeUnit>.TryGetComponents(
            [NotNullWhen(true)] out MassUnit? unit1,
            [NotNullWhen(true)] out LengthUnit? unit2,
            [NotNullWhen(true)] out TimeUnit? unit3)
        {
            return TryGetComponents(out unit1, out unit2, out unit3);
        }

        public static ActionUnit SIBaseUnit => Joule.Per.Hertz;

        public static Dimensions Dimensions { get; } = new(mass: 1, length: 2, time: -1);

        public static ActionUnit Create(EnergyUnit energy, FrequencyUnit frequency)
        {
            // Avoid units like "Joule per per second"
            if (frequency.TryGetTimeComponent(out var time))
            {
                return Create(energy, time);
            }

            var abbreviation = $"{energy.Abbreviation}.{frequency.Abbreviation}⁻¹";
            return GetOrAdd(
                abbreviation,
                abr => new ActionUnit(
                    abr,
                    $"{energy.Name} per {frequency.Name}",
                    energy.FactorToBase / frequency.FactorToBase,
                    false));
        }

        public static ActionUnit Create(EnergyUnit energy, TimeUnit time)
        {
            var abbreviation = $"{energy.Abbreviation}.{time.Abbreviation}";
            return GetOrAdd(
                abbreviation,
                abr => new ActionUnit(
                    abr,
                    $"{energy.Name} {time.Name}",
                    energy.FactorToBase * time.FactorToBase,
                    false));
        }

        public static ActionUnit Create(MassUnit mass, LengthUnit length, TimeUnit time)
        {
            var abbreviation = $"{mass.Abbreviation}.{length.Abbreviation}².{time}⁻¹";
            return GetOrAdd(
                abbreviation,
                abr => new ActionUnit(
                    abr,
                    $"{mass.Name} {length.Name} squared per {time.Name}",
                    (mass.FactorToBase * length.FactorToBase * length.FactorToBase) / time.FactorToBase,
                    false));
        }

        protected override ActionUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new ActionUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        protected override ActionUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return new ActionUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }

        public class PrefixedActionUnitBuilder :
            IPrefixedUnitBuilder<PrefixedActionUnitBuilder, PrefixedActionUnitBuilder>,
            IPrefixableEnergyUnits<CompositeActionUnitBuilder>,
            IMassUnits<CompositeActionUnitFromMassBuilder>
        {
            private readonly MetricUnitPrefix _prefix;

            private PrefixedActionUnitBuilder(MetricUnitPrefix prefix)
            {
                _prefix = prefix;
            }

            public CompositeActionUnitFromMassBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);

            public CompositeActionUnitFromMassBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);

            public CompositeActionUnitBuilder Joule => EnergyUnit.Joule.GetPrefixedUnit(_prefix);

            public CompositeActionUnitBuilder Btu => EnergyUnit.Btu.GetPrefixedUnit(_prefix);

            public CompositeActionUnitBuilder Calorie => EnergyUnit.Calorie.GetPrefixedUnit(_prefix);

            public CompositeActionUnitBuilder ElectronVolt => EnergyUnit.ElectronVolt.GetPrefixedUnit(_prefix);

            public CompositeActionUnitFromMassBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            public CompositeActionUnitFromMassBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);

            public static PrefixedActionUnitBuilder Create(MetricUnitPrefix prefix)
            {
                return new PrefixedActionUnitBuilder(prefix);
            }
        }
    }
}