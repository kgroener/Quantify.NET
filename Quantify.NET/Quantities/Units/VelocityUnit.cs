using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Quantify.NET.Quantities.Units.VelocityUnit;
using CompositeVelocityUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.TimeUnit,
    Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.VelocityUnit>>;

namespace Quantify.NET.Quantities.Units
{
    public sealed record VelocityUnit : PrefixableUnit<VelocityUnit, PrefixedVelocityUnitBuilder, PrefixedVelocityUnitBuilder>,
        IUnitMetadata<VelocityUnit>,
        ICompositeUnit<LengthUnit, TimeUnit>
    {
        public VelocityUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        public VelocityUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }

        public static VelocityUnit SIBaseUnit => Meter.Per.Second;
        public static Dimensions Dimensions { get; } = new Dimensions(length: 1, time: -1);

        public static VelocityUnit MilesPerHour { get; } = new VelocityUnit("mph", "miles per hour", 0.44704, false);

        public static CompositeVelocityUnitBuilder Meter => LengthUnit.Meter;
        public static CompositeVelocityUnitBuilder Angstrom => LengthUnit.Angstrom;
        public static CompositeVelocityUnitBuilder Mile => LengthUnit.Mile;
        public static CompositeVelocityUnitBuilder Furlong => LengthUnit.Furlong;
        public static CompositeVelocityUnitBuilder Chain => LengthUnit.Chain;
        public static CompositeVelocityUnitBuilder Rod => LengthUnit.Rod;
        public static CompositeVelocityUnitBuilder Pole => LengthUnit.Pole;
        public static CompositeVelocityUnitBuilder Perch => LengthUnit.Perch;
        public static CompositeVelocityUnitBuilder Fathom => LengthUnit.Fathom;
        public static CompositeVelocityUnitBuilder Yard => LengthUnit.Yard;
        public static CompositeVelocityUnitBuilder Foot => LengthUnit.Foot;
        public static CompositeVelocityUnitBuilder Hand => LengthUnit.Hand;
        public static CompositeVelocityUnitBuilder Inch => LengthUnit.Inch;
        public static CompositeVelocityUnitBuilder NauticalMile => LengthUnit.NauticalMile;
        public static CompositeVelocityUnitBuilder Parsec => LengthUnit.Parsec;
        public static CompositeVelocityUnitBuilder LightYear => LengthUnit.LightYear;
        public static CompositeVelocityUnitBuilder Astronomical => LengthUnit.AstronomicalUnit;

        public static VelocityUnit Create(LengthUnit length, TimeUnit time)
        {
            return new VelocityUnit(
                $"{length.Abbreviation}.{time.Abbreviation}⁻¹",
                $"{length.Name} per {time.Name}",
                length.FactorToBase / time.FactorToBase,
                false);
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.Create(LengthUnit unit1, TimeUnit unit2)
        {
            return Create(unit1, unit2);
        }

        public bool TryGetComponents([NotNullWhen(true)] out LengthUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<LengthUnit, TimeUnit>(out unit1, out unit2);
        }

        protected override VelocityUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return Create(abbreviation, name, factor, isPrefixAllowed);
        }

        protected override VelocityUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return Create(abbreviation, name, conversionToSI, conversionFromSI);
        }

        public class PrefixedVelocityUnitBuilder : IPrefixedUnitBuilder<PrefixedVelocityUnitBuilder, PrefixedVelocityUnitBuilder>
        {
            private readonly MetricUnitPrefix _prefix;

            private PrefixedVelocityUnitBuilder(MetricUnitPrefix prefix)
            {
                _prefix = prefix;
            }

            public CompositeVelocityUnitBuilder Meter => LengthUnit.Meter.GetPrefixedUnit(_prefix);

            public static PrefixedVelocityUnitBuilder Create(MetricUnitPrefix prefix)
            {
                return new PrefixedVelocityUnitBuilder(prefix);
            }
        }
    }
}
