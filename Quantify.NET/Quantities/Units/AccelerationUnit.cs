using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using static Quantify.NET.Quantities.Units.AccelerationUnit;
using CompositeAccelerationUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.TimeUnit,
    Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.LengthUnit, Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.TimeUnit,
            Quantify.NET.Quantities.Units.AccelerationUnit>>>;

namespace Quantify.NET.Quantities.Units
{
    public sealed record AccelerationUnit :
        PrefixableUnit<AccelerationUnit, Acceleration, PrefixedAccelerationUnitBuilder, PrefixedAccelerationUnitBuilder>,
        IUnitMetadata<AccelerationUnit>,
        ICompositeUnit<LengthUnit, TimeUnit>
    {
        private AccelerationUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        private AccelerationUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(
            abbreviation,
            name,
            conversionToSI,
            conversionFromSI)
        {
        }

        public static CompositeAccelerationUnitBuilder Meter => LengthUnit.Meter;
        public static CompositeAccelerationUnitBuilder Angstrom => LengthUnit.Angstrom;
        public static CompositeAccelerationUnitBuilder Mile => LengthUnit.Mile;
        public static CompositeAccelerationUnitBuilder Furlong => LengthUnit.Furlong;
        public static CompositeAccelerationUnitBuilder Chain => LengthUnit.Chain;
        public static CompositeAccelerationUnitBuilder Rod => LengthUnit.Rod;
        public static CompositeAccelerationUnitBuilder Pole => LengthUnit.Pole;
        public static CompositeAccelerationUnitBuilder Perch => LengthUnit.Perch;
        public static CompositeAccelerationUnitBuilder Fathom => LengthUnit.Fathom;
        public static CompositeAccelerationUnitBuilder Yard => LengthUnit.Yard;
        public static CompositeAccelerationUnitBuilder Foot => LengthUnit.Foot;
        public static CompositeAccelerationUnitBuilder Hand => LengthUnit.Hand;
        public static CompositeAccelerationUnitBuilder Inch => LengthUnit.Inch;
        public static CompositeAccelerationUnitBuilder NauticalMile => LengthUnit.NauticalMile;
        public static CompositeAccelerationUnitBuilder Parsec => LengthUnit.Parsec;
        public static CompositeAccelerationUnitBuilder LightYear => LengthUnit.LightYear;
        public static CompositeAccelerationUnitBuilder Astronomical => LengthUnit.AstronomicalUnit;

        public static AccelerationUnit SIBaseUnit => Meter.Per.Second.Squared;

        public static AccelerationUnit Create(LengthUnit length, TimeUnit time)
        {
            return new AccelerationUnit(
                $"{length.Abbreviation}.{time.Abbreviation}⁻²",
                $"{length.Name} per {time.Name} squared",
                length.FactorToBase / (time.FactorToBase * time.FactorToBase),
                false);
        }

        public bool TryGetComponents([NotNullWhen(true)] out LengthUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<LengthUnit, TimeUnit>(out unit1, out unit2);
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.Create(LengthUnit unit1, TimeUnit unit2)
        {
            return Create(unit1, unit2);
        }

        protected override AccelerationUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new AccelerationUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        /// <inheritdoc />
        protected override AccelerationUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return new AccelerationUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }

        public class PrefixedAccelerationUnitBuilder : IPrefixedUnitBuilder<PrefixedAccelerationUnitBuilder, PrefixedAccelerationUnitBuilder>
        {
            private readonly MetricUnitPrefix _prefix;

            private PrefixedAccelerationUnitBuilder(MetricUnitPrefix prefix)
            {
                _prefix = prefix;
            }

            public CompositeAccelerationUnitBuilder Meter => LengthUnit.Meter.GetPrefixedUnit(_prefix);

            public static PrefixedAccelerationUnitBuilder Create(MetricUnitPrefix prefix)
            {
                return new PrefixedAccelerationUnitBuilder(prefix);
            }
        }
    }
}
