using System;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using static Quantify.NET.Quantities.Units.ElectricCurrentUnit;

namespace Quantify.NET.Quantities.Units
{
    public sealed record ElectricCurrentUnit :
        PrefixableUnit<ElectricCurrentUnit, CompositeUnitBuilder<None, ElectricCurrentUnit>, IPrefixableElectricCurrentUnits<ElectricCurrentUnit>>,
        IUnitMetadata<ElectricCurrentUnit>
    {
        private ElectricCurrentUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private ElectricCurrentUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(
            abbreviation,
            name,
            conversionToSI,
            conversionFromSI)
        {
        }

        protected override ElectricCurrentUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new ElectricCurrentUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        /// <inheritdoc />
        protected override ElectricCurrentUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return new ElectricCurrentUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }

        public static ElectricCurrentUnit Ampere { get; } = new("A", "ampere", 1, true);

        public static ElectricCurrentUnit SIBaseUnit => Ampere;
        public static Dimensions Dimensions { get; } = new(electricCurrent: 1);

        public sealed class CompositeUnitBuilder<TUnitIn, TCompositeUnit> :
            PrefixedCompositeUnitBuilder<ElectricCurrentUnit, IPrefixableElectricCurrentUnits<TCompositeUnit>>,
            IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableElectricCurrentUnits<TCompositeUnit>>,
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, TUnitIn, ElectricCurrentUnit>,
            IPrefixableElectricCurrentUnits<TCompositeUnit>
            where TCompositeUnit : ICompositeUnit<TUnitIn, ElectricCurrentUnit>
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

            public TCompositeUnit Ampere => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, ElectricCurrentUnit.Ampere.GetPrefixedUnit(_prefix));

            public static CompositeUnitBuilder<TUnitIn, TCompositeUnit> Create(TUnitIn precedingUnit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(precedingUnit);
            }

            static IPrefixableElectricCurrentUnits<TCompositeUnit> IPrefixedUnitBuilder<
                CompositeUnitBuilder<TUnitIn, TCompositeUnit>,
                IPrefixableElectricCurrentUnits<TCompositeUnit>>.Create(
                MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            public override IPrefixableElectricCurrentUnits<TCompositeUnit> Create(MetricUnitPrefix prefix)
            {
                _prefix = prefix;
                return this;
            }

            public static implicit operator CompositeUnitBuilder<TUnitIn, TCompositeUnit>(TUnitIn unit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(unit);
            }
        }

        public interface IPrefixableElectricCurrentUnits<out TCompositeUnit>
        {
            TCompositeUnit Ampere { get; }
        }


    }
}
