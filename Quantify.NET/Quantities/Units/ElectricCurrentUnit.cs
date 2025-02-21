using System;
using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using static Quantify.NET.Quantities.Units.ElectricCurrentUnit;

namespace Quantify.NET.Quantities.Units
{
    public sealed record ElectricCurrentUnit : 
        PrefixableUnit<ElectricCurrentUnit, ElectricCurrent, CompositeUnitBuilder<None, ElectricCurrentUnit>, IPrefixableElectricCurrentUnits<None, ElectricCurrentUnit>>, 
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

        public static ElectricCurrentUnit BaseUnit => Ampere;

        public sealed class CompositeUnitBuilder<TUnitIn, TCompositeUnit> :
            PrefixedCompositeUnitBuilder<ElectricCurrentUnit, IPrefixableElectricCurrentUnits<TUnitIn, TCompositeUnit>>,
            IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableElectricCurrentUnits<TUnitIn, TCompositeUnit>>,
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, TUnitIn, ElectricCurrentUnit>,
            IPrefixableElectricCurrentUnits<TUnitIn, TCompositeUnit>
            where TCompositeUnit : ICompositeUnit<TUnitIn, ElectricCurrentUnit>
            where TUnitIn : IUnitMetadata<TUnitIn>
        {
            private readonly TUnitIn _precedingUnit;
            private UnitPrefix _prefix = UnitPrefix.None;

            private CompositeUnitBuilder(TUnitIn precedingUnit)
            {
                _precedingUnit = precedingUnit;
            }

            private CompositeUnitBuilder(UnitPrefix prefix)
            {
                if (typeof(TUnitIn) != typeof(None))
                {
                    throw new InvalidOperationException("Expected a None unit as preceding unit.");
                }

                _prefix = prefix;
            }

            public TCompositeUnit Ampere => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, ElectricCurrentUnit.Ampere.GetPrefixedUnit(_prefix));

            public static CompositeUnitBuilder<TUnitIn, TCompositeUnit> Create(TUnitIn precedingUnit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(precedingUnit);
            }

            static IPrefixableElectricCurrentUnits<TUnitIn, TCompositeUnit> IPrefixedUnitBuilder<
                CompositeUnitBuilder<TUnitIn, TCompositeUnit>, 
                IPrefixableElectricCurrentUnits<TUnitIn, TCompositeUnit>>.Create(
                UnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            public override IPrefixableElectricCurrentUnits<TUnitIn, TCompositeUnit> Create(UnitPrefix prefix)
            {
                _prefix = prefix;
                return this;
            }
        }

        public interface IPrefixableElectricCurrentUnits<TUnitIn, out TCompositeUnit>
            where TCompositeUnit : ICompositeUnit<TUnitIn, ElectricCurrentUnit>
            where TUnitIn : IUnitMetadata<TUnitIn>
        {
            TCompositeUnit Ampere { get; }
        }

        
    }
}
