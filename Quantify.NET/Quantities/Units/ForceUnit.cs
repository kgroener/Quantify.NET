using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using static Quantify.NET.Quantities.Units.ForceUnit;
using CompositeForceUnitBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.MassUnit, Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<Quantify.NET.Quantities.Units.Base.Composition.Contracts.IntermediateComposedUnit<
            Quantify.NET.Quantities.Units.MassUnit,
            Quantify.NET.Quantities.Units.LengthUnit>, Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<Quantify.NET.Quantities.Units.Base.Composition.Contracts.IntermediateComposedUnit<
                Quantify.NET.Quantities.Units.MassUnit,
                Quantify.NET.Quantities.Units.LengthUnit>,
            Quantify.NET.Quantities.Units.TimeUnit,
            Quantify.NET.Quantities.Units.ForceUnit>>>>;

namespace Quantify.NET.Quantities.Units
{
    public sealed record ForceUnit :
        PrefixableUnit<ForceUnit, PrefixedForceUnitBuilder, PrefixedForceUnitBuilder>,
        IUnitMetadata<ForceUnit>,
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit>,
        ICompositeUnit<MassUnit, AccelerationUnit>
    {
        /// <inheritdoc />
        private ForceUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        /// <inheritdoc />
        private ForceUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }

        public static CompositeForceUnitBuilder Gram => MassUnit.Gram;
        public static CompositeForceUnitBuilder Ounce => MassUnit.Ounce;
        public static CompositeForceUnitBuilder Pound => MassUnit.Pound;
        public static CompositeForceUnitBuilder Ton => MassUnit.Ton;
        public static ForceUnit Dyne { get; } = new("dyn", "dyne", 1E-5, true);
        public static ForceUnit GramForce { get; } = new("gf", "gram-force", 0.00980665, true);
        public static ForceUnit Kip { get; } = new("kip", "kip", 4448.2216152605, false);
        public static ForceUnit Newton { get; } = new("N", "newton", 1, true);
        public static ForceUnit Pond { get; } = new("p", "pond", 0.00980665, true);
        public static ForceUnit Poundal { get; } = new("pdl", "poundal", 0.138254954376, false);
        public static ForceUnit PoundForce { get; } = new("lbf", "pound-force", 4.4482216152605, false);
        public static ForceUnit Sthène { get; } = new("sn", "sthène", 1000, true);
        public static ForceUnit TonForce { get; } = new("tf", "ton-force", 9806.65, true);

        /// <inheritdoc />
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

        static ICompositeUnit<MassUnit, AccelerationUnit> ICompositeUnit<MassUnit, AccelerationUnit>.Create(MassUnit mass, AccelerationUnit acceleration)
        {
            return Create(mass, acceleration);
        }

        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out AccelerationUnit? unit2)
        {
            return TryGetComponents<MassUnit, AccelerationUnit>(out unit1, out unit2);
        }

        /// <inheritdoc />
        static ICompositeUnit<MassUnit, LengthUnit, TimeUnit> ICompositeUnit<MassUnit, LengthUnit, TimeUnit>.Create(MassUnit unit1, LengthUnit unit2, TimeUnit unit3)
        {
            return Create(unit1, unit2, unit3);
        }

        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3)
        {
            return TryGetComponents<MassUnit, LengthUnit, TimeUnit>(out unit1, out unit2, out unit3);
        }

        public static Dimensions Dimensions { get; } = new(mass: 1, length: 1, time: -2);

        /// <inheritdoc />
        public static ForceUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Per.Second.Squared;

        public static ForceUnit Create(MassUnit mass, LengthUnit length, TimeUnit time)
        {
            return Create(mass, AccelerationUnit.Create(length, time));
        }

        public static ForceUnit Create(MassUnit mass, AccelerationUnit acceleration)
        {
            var abbreviation = $"{mass.Abbreviation}.{acceleration.Abbreviation}";
            return GetOrAdd(
                abbreviation,
                abr => new ForceUnit(
                    abr,
                    $"{mass.Name} {acceleration.Name}",
                    mass.FactorToBase * acceleration.FactorToBase,
                    false));
        }

        /// <inheritdoc />
        protected override ForceUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new ForceUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        /// <inheritdoc />
        protected override ForceUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return new ForceUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }

        public sealed class CompositeUnitBuilder<TUnitIn, TCompositeUnit> :
            PrefixedCompositeUnitBuilder<ForceUnit, IPrefixableForceUnits<TCompositeUnit>>,
            IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableForceUnits<TCompositeUnit>>,
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, TUnitIn, ForceUnit>,
            IForceBaseUnits<TCompositeUnit>
            where TCompositeUnit : ICompositeUnit<TUnitIn, ForceUnit>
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

            public CompositeForceUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);
            public CompositeForceUnitBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);
            public CompositeForceUnitBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);
            public CompositeForceUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);

            public static CompositeUnitBuilder<TUnitIn, TCompositeUnit> Create(TUnitIn precedingUnit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(precedingUnit);
            }

            public static implicit operator CompositeUnitBuilder<TUnitIn, TCompositeUnit>(TUnitIn unit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(unit);
            }

            public TCompositeUnit Kip => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, ForceUnit.Kip.GetPrefixedUnit(_prefix));
            public TCompositeUnit Poundal => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, ForceUnit.Poundal.GetPrefixedUnit(_prefix));
            public TCompositeUnit PoundForce => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, ForceUnit.PoundForce.GetPrefixedUnit(_prefix));

            public TCompositeUnit Newton => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, ForceUnit.Newton.GetPrefixedUnit(_prefix));
            public TCompositeUnit Dyne => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, ForceUnit.Dyne.GetPrefixedUnit(_prefix));
            public TCompositeUnit GramForce => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, ForceUnit.GramForce.GetPrefixedUnit(_prefix));
            public TCompositeUnit TonForce => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, ForceUnit.TonForce.GetPrefixedUnit(_prefix));
            public TCompositeUnit Pond => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, ForceUnit.Pond.GetPrefixedUnit(_prefix));
            public TCompositeUnit Sthène => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, ForceUnit.Sthène.GetPrefixedUnit(_prefix));

            static IPrefixableForceUnits<TCompositeUnit> IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableForceUnits<TCompositeUnit>>.Create(MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            public override IPrefixableForceUnits<TCompositeUnit> Create(MetricUnitPrefix prefix)
            {
                _prefix = prefix;
                return this;
            }
        }

        public interface IForceBaseUnits<out TCompositeUnit> : IPrefixableForceUnits<TCompositeUnit>
        {
            TCompositeUnit Kip { get; }
            TCompositeUnit Poundal { get; }
            TCompositeUnit PoundForce { get; }
        }

        public interface IPrefixableForceUnits<out TCompositeUnit>
        {
            TCompositeUnit Dyne { get; }
            TCompositeUnit GramForce { get; }
            TCompositeUnit Newton { get; }
            TCompositeUnit Pond { get; }
            TCompositeUnit Sthène { get; }
            TCompositeUnit TonForce { get; }
        }

        public sealed class PrefixedForceUnitBuilder : IPrefixedUnitBuilder<PrefixedForceUnitBuilder, PrefixedForceUnitBuilder>, MassUnit.IPrefixableMassUnits<CompositeForceUnitBuilder>,
                                                       IPrefixableForceUnits<ForceUnit>
        {
            private readonly MetricUnitPrefix _prefix;

            private PrefixedForceUnitBuilder(MetricUnitPrefix prefix)
            {
                _prefix = prefix;
            }

            public ForceUnit Newton => ForceUnit.Newton.GetPrefixedUnit(_prefix);
            public ForceUnit Dyne => ForceUnit.Dyne.GetPrefixedUnit(_prefix);
            public ForceUnit GramForce => ForceUnit.GramForce.GetPrefixedUnit(_prefix);
            public ForceUnit TonForce => ForceUnit.TonForce.GetPrefixedUnit(_prefix);
            public ForceUnit Pond => ForceUnit.Pond.GetPrefixedUnit(_prefix);
            public ForceUnit Sthène => ForceUnit.Sthène.GetPrefixedUnit(_prefix);
            public CompositeForceUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);
            public CompositeForceUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);


            public static PrefixedForceUnitBuilder Create(MetricUnitPrefix prefix)
            {
                return new PrefixedForceUnitBuilder(prefix);
            }
        }
    }
}