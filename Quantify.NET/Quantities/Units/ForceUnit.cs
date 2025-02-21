using System;
using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using static Quantify.NET.Quantities.Units.ForceUnit;

namespace Quantify.NET.Quantities.Units
{
    public sealed record ForceUnit :
        PrefixableUnit<ForceUnit, Force, PrefixedForceUnitBuilder, PrefixedForceUnitBuilder>,
        IUnitMetadata<ForceUnit>,
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit>
    {
        /// <inheritdoc />
        private ForceUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        /// <inheritdoc />
        private ForceUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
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

        /// <inheritdoc />
        public static ForceUnit BaseUnit { get; } = Kilo.Gram.Meter.Per.Second.Squared;

        public class PrefixedForceUnitBuilder : IPrefixedUnitBuilder<PrefixedForceUnitBuilder, PrefixedForceUnitBuilder>
        {
            private readonly UnitPrefix _prefix;

            private PrefixedForceUnitBuilder(UnitPrefix prefix)
            {
                _prefix = prefix;
            }

            public LengthUnit.CompositeUnitBuilder<
                    MassUnit,
                    PerCompositeBuilder<
                        MassUnit,
                        LengthUnit,
                        TimeUnit, TimeUnit.CompositeUnitBuilder<
                            IntermediateComposedUnit<MassUnit, LengthUnit>,
                            SquaredUnitBuilder<
                                IntermediateComposedUnit<
                                    MassUnit,
                                    LengthUnit>,
                                TimeUnit,
                                ForceUnit>>>> Gram =>
                MassUnit.Gram.GetPrefixedUnit(_prefix);

            public LengthUnit.CompositeUnitBuilder<
                MassUnit,
                PerCompositeBuilder<
                    MassUnit,
                    LengthUnit,
                    TimeUnit, TimeUnit.CompositeUnitBuilder<
                        IntermediateComposedUnit<MassUnit, LengthUnit>,
                        SquaredUnitBuilder<
                            IntermediateComposedUnit<
                                MassUnit,
                                LengthUnit>,
                            TimeUnit,
                            ForceUnit>>>> Ton =>
                MassUnit.Ton.GetPrefixedUnit(_prefix);

            public static PrefixedForceUnitBuilder Create(UnitPrefix prefix)
            {
                return new PrefixedForceUnitBuilder(prefix);
            }
        }

        /// <inheritdoc />
        public static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit> Create(IntermediateComposedUnit<MassUnit, LengthUnit> unit1, TimeUnit unit2)
        {
            return Create(unit1.Unit1, unit1.Unit2, unit2);
        }

        /// <inheritdoc />
        public static ICompositeUnit<MassUnit, LengthUnit, TimeUnit> Create(MassUnit unit1, LengthUnit unit2, TimeUnit unit3)
        {
            return new ForceUnit(
                $"{unit1.Abbreviation}.{unit2.Abbreviation}.{unit3.Abbreviation}⁻²",
                $"{unit1.Name} {unit2.Name} per {unit3.Name} squared",
                (unit1.FactorToBase * unit2.FactorToBase) / (unit3.FactorToBase * unit3.FactorToBase),
                false);
        }
    }
}
