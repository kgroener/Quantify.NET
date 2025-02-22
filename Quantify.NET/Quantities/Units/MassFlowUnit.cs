using System;
using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Units.Base.Composition;
using static Quantify.NET.Quantities.Units.MassFlowUnit;
using CompositeMassFlowUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.MassUnit, Quantify.NET.Quantities.Units.MassUnit.CompositeUnitBuilder<Quantify.NET.Quantities.Units.Base.None, Quantify.NET.Quantities.Units.MassUnit>,
    Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<Quantify.NET.Quantities.Units.MassUnit, Quantify.NET.Quantities.Units.MassFlowUnit>>;

namespace Quantify.NET.Quantities.Units
{
    public sealed record MassFlowUnit :
        PrefixableUnit<MassFlowUnit, MassFlow, PrefixedMassFlowUnitBuilder, PrefixedMassFlowUnitBuilder>, 
        IUnitMetadata<MassFlowUnit>, 
        ICompositeUnit<MassFlowUnit, MassUnit, TimeUnit>
    {
        private MassFlowUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private MassFlowUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }

        public CompositeMassFlowUnitBuilder Gram => MassUnit.Gram;
        public CompositeMassFlowUnitBuilder Ton => MassUnit.Ton;
        public CompositeMassFlowUnitBuilder Pound => MassUnit.Pound;
        public CompositeMassFlowUnitBuilder Ounce => MassUnit.Ounce;

        public static MassFlowUnit SIBaseUnit => Kilo.Gram.Per.Kilo.Second;

        public static MassFlowUnit Create(MassUnit unit1, TimeUnit unit2)
        {
            return new MassFlowUnit($"{unit1.Abbreviation}/{unit2.Abbreviation}", $"{unit1.Name} per {unit2.Name}", unit1.FactorToBase / unit2.FactorToBase, false);
        }

        protected override MassFlowUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new MassFlowUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        /// <inheritdoc />
        protected override MassFlowUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return new MassFlowUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }

        (MassUnit, TimeUnit) ICompositeUnit<MassFlowUnit, MassUnit, TimeUnit>.Expand()
        {
            throw new NotImplementedException();
        }

        public class PrefixedMassFlowUnitBuilder : IPrefixedUnitBuilder<PrefixedMassFlowUnitBuilder, PrefixedMassFlowUnitBuilder>
        {
            private readonly UnitPrefix _prefix;

            private PrefixedMassFlowUnitBuilder(UnitPrefix prefix)
            {
                _prefix = prefix;
            }

            public CompositeMassFlowUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);
            public CompositeMassFlowUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);

            public static PrefixedMassFlowUnitBuilder Create(UnitPrefix prefix)
            {
                return new PrefixedMassFlowUnitBuilder(prefix);
            }
        }
    }
}
