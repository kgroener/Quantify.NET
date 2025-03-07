using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using static Quantify.NET.Quantities.Units.EnergyUnit;
using static Quantify.NET.Quantities.Units.ForceUnit;
using CompositeEnergyUnitBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.MassUnit, Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.LengthUnit, Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
            Quantify.NET.Quantities.Units.MassUnit,
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<Quantify.NET.Quantities.Units.Base.Composition.Contracts.IntermediateComposedUnit<
                Quantify.NET.Quantities.Units.MassUnit,
                Quantify.NET.Quantities.Units.LengthUnit>, Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<Quantify.NET.Quantities.Units.Base.Composition.Contracts.IntermediateComposedUnit<
                    Quantify.NET.Quantities.Units.MassUnit,
                    Quantify.NET.Quantities.Units.LengthUnit>,
                Quantify.NET.Quantities.Units.TimeUnit,
                Quantify.NET.Quantities.Units.EnergyUnit>>>>>;
using CompositeEnergyUnitFromForceUnitBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.ForceUnit,
    Quantify.NET.Quantities.Units.EnergyUnit>;

namespace Quantify.NET.Quantities.Units
{
    public sealed record EnergyUnit : PrefixableUnit<EnergyUnit, PrefixedEnergyUnitBuilder, PrefixedEnergyUnitBuilder>,
                                      IUnitMetadata<EnergyUnit>,
                                      ICompositeUnit<MassUnit, LengthUnit, TimeUnit>,
                                      ICompositeUnit<ForceUnit, LengthUnit>
    {
        private EnergyUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private EnergyUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }

        public static CompositeEnergyUnitBuilder Gram => MassUnit.Gram;
        public static CompositeEnergyUnitBuilder Ounce => MassUnit.Ounce;
        public static CompositeEnergyUnitBuilder Pound => MassUnit.Pound;
        public static CompositeEnergyUnitBuilder Ton => MassUnit.Ton;
        public static CompositeEnergyUnitFromForceUnitBuilder Dyne { get; } = ForceUnit.Dyne;
        public static CompositeEnergyUnitFromForceUnitBuilder GramForce { get; } = ForceUnit.GramForce;
        public static CompositeEnergyUnitFromForceUnitBuilder Kip { get; } = ForceUnit.Kip;
        public static CompositeEnergyUnitFromForceUnitBuilder Newton { get; } = ForceUnit.Newton;
        public static CompositeEnergyUnitFromForceUnitBuilder Pond { get; } = ForceUnit.Pond;
        public static CompositeEnergyUnitFromForceUnitBuilder Poundal { get; } = ForceUnit.Poundal;
        public static CompositeEnergyUnitFromForceUnitBuilder PoundForce { get; } = ForceUnit.PoundForce;
        public static CompositeEnergyUnitFromForceUnitBuilder Sthène { get; } = ForceUnit.Sthène;
        public static CompositeEnergyUnitFromForceUnitBuilder TonForce { get; } = ForceUnit.TonForce;

        [UnitAlias("BTU")]
        public static EnergyUnit Btu { get; } = new("Btu", "British thermal unit", 1055.05585, true);

        public static EnergyUnit Calorie { get; } = new("cal", "calorie", 4.184, true);
        public static EnergyUnit ElectronVolt { get; } = new("eV", "electronvolt", 1.602176634e-19, true);
        public static EnergyUnit Erg { get; } = new("erg", "erg", 1e-7, false);

        /// <summary>
        ///     Foe is an acronym of 'Fifty-one-ergs', also called a 'Bethe (B)', and is used to express the large amount of energy
        ///     released by a supernova.
        /// </summary>
        [UnitAlias("B", "bethe")]
        public static EnergyUnit Foe { get; } = new("foe", "foe", 1E-44, false);

        public static EnergyUnit FootPound { get; } = new("ft.lbf", "foot-pound", 1.3558179483314004, false);
        public static EnergyUnit Joule { get; } = new("J", "joule", 1, true);

        static ICompositeUnit<ForceUnit, LengthUnit> ICompositeUnit<ForceUnit, LengthUnit>.Create(ForceUnit unit1, LengthUnit unit2)
        {
            return Create(unit1, unit2);
        }

        public bool TryGetComponents([NotNullWhen(true)] out ForceUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<ForceUnit, LengthUnit>(out unit1, out unit2);
        }

        static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit> ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit>.Create(
            IntermediateComposedUnit<MassUnit, LengthUnit> unit1,
            TimeUnit unit2)
        {
            return Create(unit1.Unit1, unit1.Unit2, unit2);
        }

        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, LengthUnit>? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            if (TryGetComponents<MassUnit, LengthUnit, TimeUnit>(out var unit11, out var unit12, out unit2))
            {
                unit1 = (IntermediateComposedUnit<MassUnit, LengthUnit>?)IntermediateComposedUnit<MassUnit, LengthUnit>.Create(unit11, unit12)!;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        static ICompositeUnit<MassUnit, LengthUnit, TimeUnit> ICompositeUnit<MassUnit, LengthUnit, TimeUnit>.Create(MassUnit unit1, LengthUnit unit2, TimeUnit unit3)
        {
            return Create(unit1, unit2, unit3);
        }

        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3)
        {
            return TryGetComponents<MassUnit, LengthUnit, TimeUnit>(out unit1, out unit2, out unit3);
        }

        public static EnergyUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Squared.Per.Second.Squared;
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 2, time: -2);

        public static EnergyUnit Create(MassUnit mass, LengthUnit length, TimeUnit time)
        {
            var abbreviation = $"{mass.Abbreviation}.{length.Abbreviation}².{time.Abbreviation}⁻²";
            return GetOrAdd(
                abbreviation,
                abr => new EnergyUnit(
                    abr,
                    $"{mass.Name} {length.Name} squared per {time.Name} squared",
                    (mass.FactorToBase * length.FactorToBase * length.FactorToBase) / (time.FactorToBase * time.FactorToBase),
                    false));
        }

        public static EnergyUnit Create(ForceUnit force, LengthUnit length)
        {
            var abbreviation = $"{force.Abbreviation}.{length.Abbreviation}";
            return GetOrAdd(
                abbreviation,
                abr => new EnergyUnit(
                    abr,
                    $"{force.Name} {length.Name}",
                    force.FactorToBase * length.FactorToBase,
                    false));
        }

        protected override EnergyUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new EnergyUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        protected override EnergyUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return new EnergyUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }

        public sealed class CompositeUnitBuilder<TUnitIn, TCompositeUnit> :
            PrefixedCompositeUnitBuilder<EnergyUnit, IPrefixableEnergyUnits<TCompositeUnit>>,
            IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableEnergyUnits<TCompositeUnit>>,
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, TUnitIn, EnergyUnit>,
            IEnergyBaseUnits<TCompositeUnit>,
            IForceBaseUnits<CompositeEnergyUnitFromForceUnitBuilder>
            where TCompositeUnit : ICompositeUnit<TUnitIn, EnergyUnit>
            where TUnitIn : IUnitMetadata<TUnitIn>
        {
            private readonly TUnitIn _precedingUnit;
            private MetricUnitPrefix _prefix = MetricUnitPrefix.None;

            private CompositeUnitBuilder(TUnitIn precedingUnit)
            {
                _precedingUnit = precedingUnit;
            }

            private CompositeUnitBuilder(MetricUnitPrefix prefix)
            {
                if (typeof(TUnitIn) != typeof(None))
                {
                    throw new InvalidOperationException("Expected a None unit as preceding unit.");
                }

                _precedingUnit = default!;
                _prefix = prefix;
            }

            public CompositeEnergyUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);
            public CompositeEnergyUnitBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);
            public CompositeEnergyUnitBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);
            public CompositeEnergyUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);


            public static CompositeUnitBuilder<TUnitIn, TCompositeUnit> Create(TUnitIn precedingUnit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(precedingUnit);
            }

            public static implicit operator CompositeUnitBuilder<TUnitIn, TCompositeUnit>(TUnitIn unit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(unit);
            }

            public TCompositeUnit Erg => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, EnergyUnit.Erg.GetPrefixedUnit(_prefix));
            public TCompositeUnit Foe => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, EnergyUnit.Foe.GetPrefixedUnit(_prefix));
            public TCompositeUnit FootPound => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, EnergyUnit.FootPound.GetPrefixedUnit(_prefix));
            public CompositeEnergyUnitFromForceUnitBuilder Kip => ForceUnit.Kip.GetPrefixedUnit(_prefix);
            public CompositeEnergyUnitFromForceUnitBuilder Poundal => ForceUnit.Poundal.GetPrefixedUnit(_prefix);
            public CompositeEnergyUnitFromForceUnitBuilder PoundForce => ForceUnit.PoundForce.GetPrefixedUnit(_prefix);

            public TCompositeUnit Joule => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, EnergyUnit.Joule.GetPrefixedUnit(_prefix));
            public TCompositeUnit Btu => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, EnergyUnit.Btu.GetPrefixedUnit(_prefix));
            public TCompositeUnit Calorie => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, EnergyUnit.Calorie.GetPrefixedUnit(_prefix));
            public TCompositeUnit ElectronVolt => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, EnergyUnit.ElectronVolt.GetPrefixedUnit(_prefix));

            public CompositeEnergyUnitFromForceUnitBuilder Dyne => ForceUnit.Dyne.GetPrefixedUnit(_prefix);
            public CompositeEnergyUnitFromForceUnitBuilder GramForce => ForceUnit.GramForce.GetPrefixedUnit(_prefix);
            public CompositeEnergyUnitFromForceUnitBuilder Newton => ForceUnit.Newton.GetPrefixedUnit(_prefix);
            public CompositeEnergyUnitFromForceUnitBuilder Pond => ForceUnit.Pond.GetPrefixedUnit(_prefix);
            public CompositeEnergyUnitFromForceUnitBuilder Sthène => ForceUnit.Sthène.GetPrefixedUnit(_prefix);
            public CompositeEnergyUnitFromForceUnitBuilder TonForce => ForceUnit.TonForce.GetPrefixedUnit(_prefix);

            static IPrefixableEnergyUnits<TCompositeUnit> IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableEnergyUnits<TCompositeUnit>>.Create(MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            public override IPrefixableEnergyUnits<TCompositeUnit> Create(MetricUnitPrefix prefix)
            {
                _prefix = prefix;
                return this;
            }
        }

        public interface IEnergyBaseUnits<out TCompositeUnit> : IPrefixableEnergyUnits<TCompositeUnit>
        {
            TCompositeUnit Erg { get; }
            TCompositeUnit Foe { get; }
            TCompositeUnit FootPound { get; }
        }

        public interface IPrefixableEnergyUnits<out TCompositeUnit>
        {
            TCompositeUnit Btu { get; }
            TCompositeUnit Calorie { get; }
            TCompositeUnit ElectronVolt { get; }
            TCompositeUnit Joule { get; }
        }

        public sealed class PrefixedEnergyUnitBuilder :
            IPrefixedUnitBuilder<PrefixedEnergyUnitBuilder, PrefixedEnergyUnitBuilder>, MassUnit.IPrefixableMassUnits<CompositeEnergyUnitBuilder>,
            IPrefixableEnergyUnits<EnergyUnit>,
            IPrefixableForceUnits<CompositeEnergyUnitFromForceUnitBuilder>
        {
            private readonly MetricUnitPrefix _prefix;

            private PrefixedEnergyUnitBuilder(MetricUnitPrefix prefix)
            {
                _prefix = prefix;
            }

            public EnergyUnit Joule => EnergyUnit.Joule.GetPrefixedUnit(_prefix);

            public EnergyUnit Btu => EnergyUnit.Btu.GetPrefixedUnit(_prefix);

            public EnergyUnit Calorie => EnergyUnit.Calorie.GetPrefixedUnit(_prefix);

            public EnergyUnit ElectronVolt => EnergyUnit.ElectronVolt.GetPrefixedUnit(_prefix);

            public CompositeEnergyUnitFromForceUnitBuilder Newton => ForceUnit.Newton.GetPrefixedUnit(_prefix);

            public CompositeEnergyUnitFromForceUnitBuilder Dyne => ForceUnit.Dyne.GetPrefixedUnit(_prefix);

            public CompositeEnergyUnitFromForceUnitBuilder GramForce => ForceUnit.GramForce.GetPrefixedUnit(_prefix);

            public CompositeEnergyUnitFromForceUnitBuilder TonForce => ForceUnit.TonForce.GetPrefixedUnit(_prefix);

            public CompositeEnergyUnitFromForceUnitBuilder Pond => ForceUnit.Pond.GetPrefixedUnit(_prefix);

            public CompositeEnergyUnitFromForceUnitBuilder Sthène => ForceUnit.Sthène.GetPrefixedUnit(_prefix);

            public CompositeEnergyUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);
            public CompositeEnergyUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);

            public static PrefixedEnergyUnitBuilder Create(MetricUnitPrefix prefix)
            {
                return new PrefixedEnergyUnitBuilder(prefix);
            }
        }
    }
}