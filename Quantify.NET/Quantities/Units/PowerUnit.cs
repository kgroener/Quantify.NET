using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using static Quantify.NET.Quantities.Units.EnergyUnit;
using static Quantify.NET.Quantities.Units.PowerUnit;
using CompositePowerUnitBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.MassUnit, Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.LengthUnit, Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
            Quantify.NET.Quantities.Units.MassUnit,
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<Quantify.NET.Quantities.Units.Base.Composition.Contracts.IntermediateComposedUnit<
                Quantify.NET.Quantities.Units.MassUnit,
                Quantify.NET.Quantities.Units.LengthUnit>, Quantify.NET.Quantities.Units.Base.Composition.CubedUnitBuilder<Quantify.NET.Quantities.Units.Base.Composition.Contracts.IntermediateComposedUnit<
                    Quantify.NET.Quantities.Units.MassUnit,
                    Quantify.NET.Quantities.Units.LengthUnit>,
                Quantify.NET.Quantities.Units.TimeUnit,
                Quantify.NET.Quantities.Units.PowerUnit>>>>>;
using CompositePowerUnitFromEnergyUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.EnergyUnit,
    Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.EnergyUnit,
        Quantify.NET.Quantities.Units.PowerUnit>>;

namespace Quantify.NET.Quantities.Units
{
    public sealed record PowerUnit :
        PrefixableUnit<PowerUnit, PrefixedPowerUnitBuilder, PrefixedPowerUnitBuilder>,
        IUnitMetadata<PowerUnit>,
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit>,
        ICompositeUnit<EnergyUnit, TimeUnit>,
        ICompositeUnit<ForceUnit, VelocityUnit>
    //TODO: ICompositeUnit<VoltageUnit, ElectricCurrentUnit>,
    //TODO: ICompositeUnit<TorqueUnit, AngularVelocityUnit>
    {
        private PowerUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private PowerUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }

        public static CompositePowerUnitBuilder Gram => MassUnit.Gram;
        public static CompositePowerUnitBuilder Ounce => MassUnit.Ounce;
        public static CompositePowerUnitBuilder Pound => MassUnit.Pound;
        public static CompositePowerUnitBuilder Ton => MassUnit.Ton;
        public static CompositePowerUnitFromEnergyUnitBuilder Btu => EnergyUnit.Btu;
        public static CompositePowerUnitFromEnergyUnitBuilder Calorie => EnergyUnit.Calorie;
        public static CompositePowerUnitFromEnergyUnitBuilder ElectronVolt => EnergyUnit.ElectronVolt;
        public static CompositePowerUnitFromEnergyUnitBuilder Erg => EnergyUnit.Erg;
        public static CompositePowerUnitFromEnergyUnitBuilder FootPound => EnergyUnit.FootPound;
        public static CompositePowerUnitFromEnergyUnitBuilder Joule => EnergyUnit.Joule;

        public static PowerUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Squared.Per.Second.Cubed;
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 2, time: -3);

        [UnitAlias("hpE")]
        public static PowerUnit ElectricHorsepower { get; } = new("hpₑ", "electric horsepower", 746, false);

        public static PowerUnit Horsepower { get; } = new("hp", "horsepower", 745.699872, false);

        [UnitAlias("hpI")] [UnitAlias("bhp")]
        public static PowerUnit MechanicHorsepower { get; } = new("hpᵢ", "mechanic horsepower", 745.699872, false);

        [UnitAlias("hpM")] [UnitAlias("cv")] [UnitAlias("PS")] [UnitAlias("KM")] [UnitAlias("hk")] [UnitAlias("pk")] [UnitAlias("k")] [UnitAlias("ks")] [UnitAlias("ch")] [UnitAlias("CP")]
        [UnitAlias("к.с.")]
        public static PowerUnit MetricHorsepower { get; } = new("hpₘ", "metric horsepower", 735.49875, false);

        public static PowerUnit Watt { get; } = new("W", "watt", 1, true);
        public static PowerUnit DecibelMilliwatt { get; } = new("dBm", "decibel-milliwatt", d => Math.Pow(10, d / 10) / 1000, w => (10 * Math.Log10(w)) + 30);

        static ICompositeUnit<EnergyUnit, TimeUnit> ICompositeUnit<EnergyUnit, TimeUnit>.Create(EnergyUnit unit1, TimeUnit unit2)
        {
            return Create(unit1, unit2);
        }

        public bool TryGetComponents([NotNullWhen(true)] out EnergyUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<EnergyUnit, TimeUnit>(out unit1, out unit2);
        }

        static ICompositeUnit<ForceUnit, VelocityUnit> ICompositeUnit<ForceUnit, VelocityUnit>.Create(ForceUnit unit1, VelocityUnit unit2)
        {
            return Create(unit1, unit2);
        }

        public bool TryGetComponents([NotNullWhen(true)] out ForceUnit? unit1, [NotNullWhen(true)] out VelocityUnit? unit2)
        {
            return TryGetComponents<ForceUnit, VelocityUnit>(out unit1, out unit2);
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


        public static PowerUnit Create(MassUnit mass, LengthUnit length, TimeUnit time)
        {
            var abbreviation = $"{mass.Abbreviation}.{length.Abbreviation}².{time.Abbreviation}⁻³";
            return GetOrAdd(
                abbreviation,
                abr => new PowerUnit(
                    abr,
                    $"{mass.Name} {length.Name} squared per {time.Name} cubed",
                    (mass.FactorToBase * length.FactorToBase) / (time.FactorToBase * time.FactorToBase * time.FactorToBase),
                    false));
        }

        public static PowerUnit Create(EnergyUnit energy, TimeUnit time)
        {
            var abbreviation = $"{energy.Abbreviation}.{time.Abbreviation}⁻¹";
            return GetOrAdd(
                abbreviation,
                abr => new PowerUnit(
                    abr,
                    $"{energy.Name} per {time.Name}",
                    energy.FactorToBase / time.FactorToBase,
                    false));
        }

        public static PowerUnit Create(ForceUnit force, VelocityUnit velocity)
        {
            var abbreviation = $"{force.Abbreviation}.{velocity.Abbreviation}";
            return GetOrAdd(
                abbreviation,
                abr => new PowerUnit(
                    abr,
                    $"{force.Name} {velocity.Name}",
                    force.FactorToBase * velocity.FactorToBase,
                    false));
        }

        protected override PowerUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new PowerUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        protected override PowerUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return new PowerUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }

        public sealed class CompositeUnitBuilder<TUnitIn, TCompositeUnit> :
            PrefixedCompositeUnitBuilder<PowerUnit, IPrefixablePowerUnits<TCompositeUnit>>,
            IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixablePowerUnits<TCompositeUnit>>,
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, TUnitIn, PowerUnit>,
            IPowerBaseUnits<TCompositeUnit>,
            IEnergyBaseUnits<CompositePowerUnitFromEnergyUnitBuilder>
            where TCompositeUnit : ICompositeUnit<TUnitIn, PowerUnit>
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

            public CompositePowerUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);
            public CompositePowerUnitBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);
            public CompositePowerUnitBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);
            public CompositePowerUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);

            public static CompositeUnitBuilder<TUnitIn, TCompositeUnit> Create(TUnitIn precedingUnit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(precedingUnit);
            }

            public static implicit operator CompositeUnitBuilder<TUnitIn, TCompositeUnit>(TUnitIn unit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(unit);
            }

            public CompositePowerUnitFromEnergyUnitBuilder Erg => EnergyUnit.Erg.GetPrefixedUnit(_prefix);

            public CompositePowerUnitFromEnergyUnitBuilder FootPound => EnergyUnit.FootPound.GetPrefixedUnit(_prefix);

            public CompositePowerUnitFromEnergyUnitBuilder Foe => EnergyUnit.Foe.GetPrefixedUnit(_prefix);

            public TCompositeUnit DecibelMilliwatt => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, PowerUnit.DecibelMilliwatt.GetPrefixedUnit(_prefix));

            public TCompositeUnit Horsepower => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, PowerUnit.Horsepower.GetPrefixedUnit(_prefix));

            public TCompositeUnit MechanicHorsepower => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, PowerUnit.MechanicHorsepower.GetPrefixedUnit(_prefix));

            public TCompositeUnit MetricHorsepower => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, PowerUnit.MetricHorsepower.GetPrefixedUnit(_prefix));

            public TCompositeUnit ElectricHorsepower => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, PowerUnit.ElectricHorsepower.GetPrefixedUnit(_prefix));

            public CompositePowerUnitFromEnergyUnitBuilder Joule => EnergyUnit.Joule.GetPrefixedUnit(_prefix);

            public CompositePowerUnitFromEnergyUnitBuilder Btu => EnergyUnit.Btu.GetPrefixedUnit(_prefix);

            public CompositePowerUnitFromEnergyUnitBuilder Calorie => EnergyUnit.Calorie.GetPrefixedUnit(_prefix);

            public CompositePowerUnitFromEnergyUnitBuilder ElectronVolt => EnergyUnit.ElectronVolt.GetPrefixedUnit(_prefix);

            public TCompositeUnit Watt => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, PowerUnit.Watt.GetPrefixedUnit(_prefix));

            static IPrefixablePowerUnits<TCompositeUnit> IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixablePowerUnits<TCompositeUnit>>.Create(MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            public override IPrefixablePowerUnits<TCompositeUnit> Create(MetricUnitPrefix prefix)
            {
                _prefix = prefix;
                return this;
            }
        }

        public interface IPowerBaseUnits<out TCompositeUnit> : IPrefixablePowerUnits<TCompositeUnit>
        {
            TCompositeUnit DecibelMilliwatt { get; }
            TCompositeUnit ElectricHorsepower { get; }
            TCompositeUnit Horsepower { get; }
            TCompositeUnit MechanicHorsepower { get; }
            TCompositeUnit MetricHorsepower { get; }
        }

        public interface IPrefixablePowerUnits<out TCompositeUnit>
        {
            TCompositeUnit Watt { get; }
        }

        public sealed class PrefixedPowerUnitBuilder :
            IPrefixedUnitBuilder<PrefixedPowerUnitBuilder, PrefixedPowerUnitBuilder>, MassUnit.IPrefixableMassUnits<CompositePowerUnitBuilder>,
            IPrefixablePowerUnits<PowerUnit>
        {
            private readonly MetricUnitPrefix _prefix;

            private PrefixedPowerUnitBuilder(MetricUnitPrefix prefix)
            {
                _prefix = prefix;
            }

            public CompositePowerUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            public CompositePowerUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);

            public PowerUnit Watt => PowerUnit.Watt.GetPrefixedUnit(_prefix);

            public static PrefixedPowerUnitBuilder Create(MetricUnitPrefix prefix)
            {
                return new PrefixedPowerUnitBuilder(prefix);
            }
        }
    }
}