using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Base.Contracts;

namespace Quantify.NET.Quantities.Units.Base
{
    public abstract record KinematicUnit<TSelf, TQuantity, TCompositeBuilder> :
        PrefixableUnit<TSelf, TQuantity, PrefixedKinematicUnitBuilder<TCompositeBuilder>, PrefixedKinematicUnitBuilder<TCompositeBuilder>>
        where TCompositeBuilder : ICompositeUnitBuilder<TCompositeBuilder, LengthUnit, TimeUnit>
        where TSelf : KinematicUnit<TSelf, TQuantity, TCompositeBuilder>, IUnitMetadata<TSelf>, ICompositeUnit<LengthUnit, TimeUnit>
        where TQuantity : Quantity<TQuantity, TSelf>, IQuantityMetadata<TQuantity, TSelf>
    {
        protected KinematicUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        protected KinematicUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(
            abbreviation,
            name,
            conversionToSI,
            conversionFromSI)
        {
        }

        public static TCompositeBuilder Meter => LengthUnit.Meter;
        public static TCompositeBuilder Angstrom => LengthUnit.Angstrom;
        public static TCompositeBuilder Mile => LengthUnit.Mile;
        public static TCompositeBuilder Furlong => LengthUnit.Furlong;
        public static TCompositeBuilder Chain => LengthUnit.Chain;
        public static TCompositeBuilder Rod => LengthUnit.Rod;
        public static TCompositeBuilder Pole => LengthUnit.Pole;
        public static TCompositeBuilder Perch => LengthUnit.Perch;
        public static TCompositeBuilder Fathom => LengthUnit.Fathom;
        public static TCompositeBuilder Yard => LengthUnit.Yard;
        public static TCompositeBuilder Foot => LengthUnit.Foot;
        public static TCompositeBuilder Hand => LengthUnit.Hand;
        public static TCompositeBuilder Inch => LengthUnit.Inch;
        public static TCompositeBuilder NauticalMile => LengthUnit.NauticalMile;
        public static TCompositeBuilder Parsec => LengthUnit.Parsec;
        public static TCompositeBuilder LightYear => LengthUnit.LightYear;
        public static TCompositeBuilder Astronomical => LengthUnit.AstronomicalUnit;

        public bool TryGetComponents([NotNullWhen(true)] out LengthUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<LengthUnit, TimeUnit>(out unit1, out unit2);
        }
    }
    public class PrefixedKinematicUnitBuilder<TCompositeBuilder> : IPrefixedUnitBuilder<PrefixedKinematicUnitBuilder<TCompositeBuilder>, PrefixedKinematicUnitBuilder<TCompositeBuilder>>
        where TCompositeBuilder : ICompositeUnitBuilder<TCompositeBuilder, LengthUnit, TimeUnit>
    {
        private readonly MetricUnitPrefix _prefix;

        private PrefixedKinematicUnitBuilder(MetricUnitPrefix prefix)
        {
            _prefix = prefix;
        }

        public TCompositeBuilder Meter => LengthUnit.Meter.GetPrefixedUnit(_prefix);

        public static PrefixedKinematicUnitBuilder<TCompositeBuilder> Create(MetricUnitPrefix prefix)
        {
            return new PrefixedKinematicUnitBuilder<TCompositeBuilder>(prefix);
        }
    }
}
