using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using static Quantify.NET.Quantities.Units.AngularMomentumUnit;
using static Quantify.NET.Quantities.Units.MassUnit;
using CompositeAngularMomentumUnitBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.MassUnit, Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.LengthUnit, Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
            Quantify.NET.Quantities.Units.MassUnit,
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<Quantify.NET.Quantities.Units.Base.Composition.Contracts.IntermediateComposedUnit<
                    Quantify.NET.Quantities.Units.MassUnit,
                    Quantify.NET.Quantities.Units.LengthUnit>,
                Quantify.NET.Quantities.Units.AngularMomentumUnit>>>>;

namespace Quantify.NET.Quantities.Units
{
    public sealed record AngularMomentumUnit : PrefixableUnit<AngularMomentumUnit, PrefixedAngularMomentumUnitBuilder, IPrefixableMassUnits<CompositeAngularMomentumUnitBuilder>>,
                                               IUnitMetadata<AngularMomentumUnit>,
                                               ICompositeUnit<MassUnit, LengthUnit, TimeUnit>
    {
        /// <inheritdoc />
        private AngularMomentumUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        /// <inheritdoc />
        private AngularMomentumUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(
            abbreviation,
            name,
            conversionToSI,
            conversionFromSI)
        {
        }

        public static CompositeAngularMomentumUnitBuilder Gram => MassUnit.Gram;
        public static CompositeAngularMomentumUnitBuilder Ounce => MassUnit.Ounce;
        public static CompositeAngularMomentumUnitBuilder Pound => MassUnit.Pound;
        public static CompositeAngularMomentumUnitBuilder Ton => MassUnit.Ton;

        /// <inheritdoc />
        protected override AngularMomentumUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new AngularMomentumUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        /// <inheritdoc />
        protected override AngularMomentumUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return new AngularMomentumUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }

        public static AngularMomentumUnit Create(MassUnit mass, LengthUnit length, TimeUnit time)
        {
            return new AngularMomentumUnit(
                $"{mass.Abbreviation}.{length.Abbreviation}².{time.Abbreviation}⁻¹",
                $"{mass.Name} {length.Name} squared per {time.Name}",
                (mass.FactorToBase * length.FactorToBase * length.FactorToBase) / time.FactorToBase,
                false);
        }

        /// <inheritdoc />
        public static AngularMomentumUnit SIBaseUnit => Kilo.Gram.Meter.Squared.Per.Second;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 2, time: -1);

        /// <inheritdoc />
        static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit> ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit>.Create(
            IntermediateComposedUnit<MassUnit, LengthUnit> unit1,
            TimeUnit unit2)
        {
            return Create(unit1.Unit1, unit1.Unit2, unit2);
        }

        /// <inheritdoc />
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

        /// <inheritdoc />
        static ICompositeUnit<MassUnit, LengthUnit, TimeUnit> ICompositeUnit<MassUnit, LengthUnit, TimeUnit>.Create(MassUnit unit1, LengthUnit unit2, TimeUnit unit3)
        {
            return Create(unit1, unit2, unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3)
        {
            return TryGetComponents<MassUnit, LengthUnit, TimeUnit>(out unit1, out unit2, out unit3);
        }

        public class PrefixedAngularMomentumUnitBuilder :
            IPrefixedUnitBuilder<PrefixedAngularMomentumUnitBuilder, IPrefixableMassUnits<CompositeAngularMomentumUnitBuilder>>,
            IPrefixableMassUnits<CompositeAngularMomentumUnitBuilder>
        {
            private readonly MetricUnitPrefix _prefix;

            private PrefixedAngularMomentumUnitBuilder(MetricUnitPrefix prefix)
            {
                _prefix = prefix;
            }


            /// <inheritdoc />
            public static IPrefixableMassUnits<CompositeAngularMomentumUnitBuilder> Create(MetricUnitPrefix prefix)
            {
                return new PrefixedAngularMomentumUnitBuilder(prefix);
            }

            /// <inheritdoc />
            public CompositeAngularMomentumUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAngularMomentumUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);
        }
    }
}
