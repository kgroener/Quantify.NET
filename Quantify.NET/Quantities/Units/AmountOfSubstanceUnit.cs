using System;
using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using static Quantify.NET.Quantities.Units.AmountOfSubstanceUnit;

namespace Quantify.NET.Quantities.Units
{
    public sealed record AmountOfSubstanceUnit : PrefixableUnit<AmountOfSubstanceUnit, AmountOfSubstance, CompositeUnitBuilder<None, AmountOfSubstanceUnit>, IPrefixableAmountOfSubstanceUnits<None, AmountOfSubstanceUnit>>,
        IUnitMetadata<AmountOfSubstanceUnit>
    {
        private AmountOfSubstanceUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private AmountOfSubstanceUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(
            abbreviation,
            name,
            conversionToSI,
            conversionFromSI)
        {
        }

        /// <summary>
        ///     The mole (mol) is the base unit of amount of substance in the International System of Units (SI). One mole is
        ///     defined as exactly 6.02214076×10^23 elementary entities, which can be atoms, molecules, ions or other particles.
        ///     The number of particles in a mole is the Avogadro constant.
        /// </summary>
        public static AmountOfSubstanceUnit Mole => new("mol", "mole", 1, true);

        /// <summary>
        ///     The pound-mole (lb-mol) is an imperial or US customary unit of amount of substance.
        /// </summary>
        public static AmountOfSubstanceUnit PoundMole => new("lb-mol", "pound-mole", 453.59237, true);

        /// <summary>
        ///     The Avogadro number is the number of atoms, ions, or molecules in one mole of a substance.
        /// </summary>
        public const double AvogadroConstant = 6.02214076E+23;

        /// <summary>
        /// The base unit of amount of substance is the mole (mol).
        /// </summary>
        public static AmountOfSubstanceUnit BaseUnit => Mole;

        protected override AmountOfSubstanceUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new AmountOfSubstanceUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        /// <inheritdoc />
        protected override AmountOfSubstanceUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return new AmountOfSubstanceUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }

        public sealed class CompositeUnitBuilder<TUnitIn, TCompositeUnit> :
            PrefixedCompositeUnitBuilder<AmountOfSubstanceUnit, IPrefixableAmountOfSubstanceUnits<TUnitIn, TCompositeUnit>>,
            IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableAmountOfSubstanceUnits<TUnitIn, TCompositeUnit>>,
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, TUnitIn, AmountOfSubstanceUnit>,
            IPrefixableAmountOfSubstanceUnits<TUnitIn, TCompositeUnit>
            where TCompositeUnit : ICompositeUnit<TUnitIn, AmountOfSubstanceUnit>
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

            public TCompositeUnit Mole => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, AmountOfSubstanceUnit.Mole.GetPrefixedUnit(_prefix));

            public static CompositeUnitBuilder<TUnitIn, TCompositeUnit> Create(TUnitIn precedingUnit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(precedingUnit);
            }

            static IPrefixableAmountOfSubstanceUnits<TUnitIn, TCompositeUnit> IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableAmountOfSubstanceUnits<TUnitIn, TCompositeUnit>>.Create(
                UnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            public override IPrefixableAmountOfSubstanceUnits<TUnitIn, TCompositeUnit> Create(UnitPrefix prefix)
            {
                _prefix = prefix;
                return this;
            }
        }

        public interface IPrefixableAmountOfSubstanceUnits<TUnitIn, out TCompositeUnit>
            where TCompositeUnit : ICompositeUnit<TUnitIn, AmountOfSubstanceUnit>
            where TUnitIn : IUnitMetadata<TUnitIn>
        {
            TCompositeUnit Mole { get; }
        }
    }
}
