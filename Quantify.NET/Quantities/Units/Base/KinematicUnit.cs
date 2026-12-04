using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Quantify.NET.Numerics;

namespace Quantify.NET.Quantities.Units.Base
{
    /// <summary>
    /// Represents a kinematic unit.
    /// </summary>
    /// <typeparam name="TSelf"></typeparam>
    /// <typeparam name="TCompositeBuilder"></typeparam>
    public abstract record KinematicUnit<TSelf, TCompositeBuilder> :
        PrefixableUnit<TSelf, KinematicUnit<TSelf, TCompositeBuilder>.CompositeUnitBuilder<None, TSelf>, LengthUnit.IPrefixableLengthUnits<TCompositeBuilder>>
        where TCompositeBuilder : ICompositeUnitBuilder<TCompositeBuilder, LengthUnit, TimeUnit>
        where TSelf : KinematicUnit<TSelf, TCompositeBuilder>, IUnitMetadata<TSelf>, ICompositeUnit<LengthUnit, TimeUnit>
    {
        /// <summary>
        /// Creates a new instance of a KinematicUnit
        /// </summary>
        /// <param name="abbreviation"></param>
        /// <param name="name"></param>
        /// <param name="factorToBase"></param>
        protected KinematicUnit(string abbreviation, string name, Rational128 factorToBase) : base(abbreviation, name, factorToBase, false)
        {
        }

        /// <summary>
        /// Creates a new instance of a KinematicUnit
        /// </summary>
        /// <param name="abbreviation"></param>
        /// <param name="name"></param>
        /// <param name="conversionToSI"></param>
        /// <param name="conversionFromSI"></param>
        protected KinematicUnit(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI) : base(
            abbreviation,
            name,
            conversionToSI,
            conversionFromSI)
        {
        }

        /// <summary>
        /// Composes a new unit based on Meter
        /// </summary>
        [Prefixable]
        public static TCompositeBuilder Meter { get; } = LengthUnit.Meter;
        /// <summary>
        /// Composes a new unit based on Angstrom
        /// </summary>
        public static TCompositeBuilder Angstrom { get; } = LengthUnit.Angstrom;
        /// <summary>
        /// Composes a new unit based on Mile
        /// </summary>
        public static TCompositeBuilder Mile { get; } = LengthUnit.Mile;
        /// <summary>
        /// Composes a new unit based on Furlong
        /// </summary>
        public static TCompositeBuilder Furlong { get; } = LengthUnit.Furlong;
        /// <summary>
        /// Composes a new unit based on Chain
        /// </summary>
        public static TCompositeBuilder Chain { get; } = LengthUnit.Chain;
        /// <summary>
        /// Composes a new unit based on Rod
        /// </summary>
        public static TCompositeBuilder Rod { get; } = LengthUnit.Rod;
        /// <summary>
        /// Composes a new unit based on Pole
        /// </summary>
        public static TCompositeBuilder Pole { get; } = LengthUnit.Pole;
        /// <summary>
        /// Composes a new unit based on Perch
        /// </summary>
        public static TCompositeBuilder Perch { get; } = LengthUnit.Perch;
        /// <summary>
        /// Composes a new unit based on Fathom
        /// </summary>
        public static TCompositeBuilder Fathom { get; } = LengthUnit.Fathom;
        /// <summary>
        /// Composes a new unit based on League
        /// </summary>
        public static TCompositeBuilder Yard { get; } = LengthUnit.Yard;
        /// <summary>
        /// Composes a new unit based on Foot
        /// </summary>
        public static TCompositeBuilder Foot { get; } = LengthUnit.Foot;
        /// <summary>
        /// Composes a new unit based on Hand
        /// </summary>
        public static TCompositeBuilder Hand { get; } = LengthUnit.Hand;
        /// <summary>
        /// Composes a new unit based on Inch
        /// </summary>
        public static TCompositeBuilder Inch { get; } = LengthUnit.Inch;
        /// <summary>
        /// Composes a new unit based on NauticalMile
        /// </summary>
        public static TCompositeBuilder NauticalMile { get; } = LengthUnit.NauticalMile;
        /// <summary>
        /// Composes a new unit based on Parsec
        /// </summary>
        [Prefixable]
        public static TCompositeBuilder Parsec { get; } = LengthUnit.Parsec;
        /// <summary>
        /// Composes a new unit based on LightYear
        /// </summary>
        public static TCompositeBuilder LightYear { get; } = LengthUnit.LightYear;
        /// <summary>
        /// Composes a new unit based on AstronomicalUnit
        /// </summary>
        public static TCompositeBuilder Astronomical { get; } = LengthUnit.AstronomicalUnit;

        /// <inheritdoc/>
        protected override TSelf Create(
            string abbreviation,
            string name,
            Rational128 factor,
            Rational128 offset,
            TSelf source,
            int prefixPower)
        {
            throw new NotSupportedException("KinematicUnit does not support creating new instances with a prefix. Use the constructor instead.");
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out LengthUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<LengthUnit, TimeUnit>(out unit1, out unit2);
        }

        /// <summary>
        ///     Explicitly converts a string to a unit using invariant culture.
        /// </summary>
        /// <param name="unit"></param>
        public static explicit operator KinematicUnit<TSelf, TCompositeBuilder>(string unit)
        {
            return Parse(unit, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// The composite builder class.
        /// </summary>
        public sealed class CompositeUnitBuilder<TUnitIn, TCompositeUnit> : 
                PrefixedCompositeUnitBuilder<LengthUnit.IPrefixableLengthUnits<TCompositeBuilder>>,
                IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, LengthUnit.IPrefixableLengthUnits<TCompositeBuilder>>,
                ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, TUnitIn, TSelf>,
                LengthUnit.ILengthUnits<TCompositeBuilder>
            where TCompositeUnit : ICompositeUnit<TUnitIn, TSelf>

        {
            private readonly TUnitIn _precedingUnit;
            private readonly MetricUnitPrefix _prefix = MetricUnitPrefix.None;

            private CompositeUnitBuilder(TUnitIn precedingUnit)
            {
                _precedingUnit = precedingUnit;
            }

            private CompositeUnitBuilder(TUnitIn precedingUnit, MetricUnitPrefix prefix)
            {
                _precedingUnit = precedingUnit;
                _prefix = prefix;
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

            /// <inheritdoc/>
            public TCompositeBuilder Meter => LengthUnit.Meter.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public TCompositeBuilder Parsec => LengthUnit.Parsec.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public TCompositeBuilder Angstrom => LengthUnit.Angstrom.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public TCompositeBuilder Mile => LengthUnit.Mile.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public TCompositeBuilder Furlong => LengthUnit.Furlong.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public TCompositeBuilder Chain => LengthUnit.Chain.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public TCompositeBuilder Rod => LengthUnit.Rod.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public TCompositeBuilder Pole => LengthUnit.Pole.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public TCompositeBuilder Perch => LengthUnit.Perch.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public TCompositeBuilder Fathom => LengthUnit.Fathom.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public TCompositeBuilder League => LengthUnit.League.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public TCompositeBuilder Yard => LengthUnit.Yard.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public TCompositeBuilder Foot => LengthUnit.Foot.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public TCompositeBuilder Hand => LengthUnit.Hand.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public TCompositeBuilder Inch => LengthUnit.Inch.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public TCompositeBuilder NauticalMile => LengthUnit.NauticalMile.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public TCompositeBuilder LightYear => LengthUnit.LightYear.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public TCompositeBuilder AstronomicalUnit => LengthUnit.AstronomicalUnit.GetPrefixedUnit(_prefix);

            /// <summary>
            /// Creates a new composite unit builder.
            /// </summary>
            /// <param name="precedingUnit"></param>
            /// <returns></returns>
            public static CompositeUnitBuilder<TUnitIn, TCompositeUnit> Create(TUnitIn precedingUnit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(precedingUnit);
            }

            static LengthUnit.IPrefixableLengthUnits<TCompositeBuilder> IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, LengthUnit.IPrefixableLengthUnits<TCompositeBuilder>>.Create(
                MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            /// <summary>
            /// Creates a new composite unit builder.
            /// </summary>
            /// <param name="prefix"></param>
            /// <returns></returns>
            public override LengthUnit.IPrefixableLengthUnits<TCompositeBuilder> Create(MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(_precedingUnit, prefix);
            }

            /// <summary>
            /// Implicitly converts a unit to a composite unit builder.
            /// </summary>
            /// <param name="unit"></param>
            public static implicit operator CompositeUnitBuilder<TUnitIn, TCompositeUnit>(TUnitIn unit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(unit);
            }
        }
    }
}
