using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using static Quantify.NET.Quantities.Units.MassFlowUnit;
using CompositeMassFlowUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.MassUnit,
    Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.MassFlowUnit>>;

namespace Quantify.NET.Quantities.Units
{
    public sealed record MassFlowUnit :
        PrefixableUnit<MassFlowUnit, PrefixedMassFlowUnitBuilder, PrefixedMassFlowUnitBuilder>,
        IUnitMetadata<MassFlowUnit>,
        ICompositeUnit<MassUnit, TimeUnit>
    {
        private MassFlowUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private MassFlowUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }

        public CompositeMassFlowUnitBuilder Gram => MassUnit.Gram;
        public CompositeMassFlowUnitBuilder Ounce => MassUnit.Ounce;
        public CompositeMassFlowUnitBuilder Pound => MassUnit.Pound;
        public CompositeMassFlowUnitBuilder Ton => MassUnit.Ton;

        static ICompositeUnit<MassUnit, TimeUnit> ICompositeUnit<MassUnit, TimeUnit>.Create(MassUnit unit1, TimeUnit unit2)
        {
            return Create(unit1, unit2);
        }

        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<MassUnit, TimeUnit>(out unit1, out unit2);
        }

        public static MassFlowUnit SIBaseUnit => Kilo.Gram.Per.Kilo.Second;
        public static Dimensions Dimensions { get; } = new(mass: 1, time: -1);

        public static MassFlowUnit Create(MassUnit unit1, TimeUnit unit2)
        {
            var abbreviation = $"{unit1.Abbreviation}.{unit2.Abbreviation}⁻¹";
            return GetOrAdd(abbreviation, abr => new MassFlowUnit(abr, $"{unit1.Name} per {unit2.Name}", unit1.FactorToBase / unit2.FactorToBase, false));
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

        public class PrefixedMassFlowUnitBuilder : IPrefixedUnitBuilder<PrefixedMassFlowUnitBuilder, PrefixedMassFlowUnitBuilder>
        {
            private readonly MetricUnitPrefix _prefix;

            private PrefixedMassFlowUnitBuilder(MetricUnitPrefix prefix)
            {
                _prefix = prefix;
            }

            public CompositeMassFlowUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);
            public CompositeMassFlowUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);

            public static PrefixedMassFlowUnitBuilder Create(MetricUnitPrefix prefix)
            {
                return new PrefixedMassFlowUnitBuilder(prefix);
            }
        }
    }
}