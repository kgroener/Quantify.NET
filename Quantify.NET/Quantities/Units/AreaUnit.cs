using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using static Quantify.NET.Quantities.Units.LengthUnit;
using CompositeAreaUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
    Quantify.NET.Quantities.Units.LengthUnit, 
    Quantify.NET.Quantities.Units.AreaUnit>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Area is the quantity that expresses the extent of a two-dimensional surface or shape in the plane.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record AreaUnit : ICompositeUnit<None, LengthUnit>, IStaticLengthUnits<CompositeAreaUnitBuilder>
    {
        /// <summary>
        /// The acre is a unit of land area used in the imperial and US customary systems.
        /// </summary>
        public static AreaUnit Acre { get; } = new("ac", "acre", new Rational128(316160658, 78125), false);

        /// <summary>
        /// The are is a unit of area, equal to 100 square metres.
        /// </summary>
        [Prefixable]
        public static AreaUnit Are { get; } = new("a", "are", 100, true);

        /// <summary>
        /// The barn is a unit of area, equal to 10^-28 square metres.
        /// </summary>
        [Prefixable]
        public static AreaUnit Barn { get; } = new("b", "barn", 10E-28m, true);

        /// <summary>
        /// The decare is a unit of area, equal to 1000 square metres.
        /// </summary>
        public static AreaUnit Decare { get; } = new("daa", "decare", 1000, false);

        /// <summary>
        /// The hectare is a unit of area, equal to 10000 square metres.
        /// </summary>
        public static AreaUnit Hectare { get; } = new("ha", "hectare", 10000, false);

        /// <inheritdoc />
        public static CompositeAreaUnitBuilder Angstrom { get; } = LengthUnit.Angstrom;
        /// <inheritdoc />
        public static CompositeAreaUnitBuilder AstronomicalUnit { get; } = LengthUnit.AstronomicalUnit;
        /// <inheritdoc />
        public static CompositeAreaUnitBuilder Chain { get; } = LengthUnit.Chain;
        /// <inheritdoc />
        public static CompositeAreaUnitBuilder Fathom { get; } = LengthUnit.Fathom;
        /// <inheritdoc />
        public static CompositeAreaUnitBuilder Foot { get; } = LengthUnit.Foot;
        /// <inheritdoc />
        public static CompositeAreaUnitBuilder Furlong { get; } = LengthUnit.Furlong;
        /// <inheritdoc />
        public static CompositeAreaUnitBuilder Hand { get; } = LengthUnit.Hand;
        /// <inheritdoc />
        public static CompositeAreaUnitBuilder Inch { get; } = LengthUnit.Inch;
        /// <inheritdoc />
        public static CompositeAreaUnitBuilder League { get; } = LengthUnit.League;
        /// <inheritdoc />
        public static CompositeAreaUnitBuilder LightYear { get; } = LengthUnit.LightYear;
        /// <inheritdoc />
        public static CompositeAreaUnitBuilder Meter { get; } = LengthUnit.Meter;
        /// <inheritdoc />
        public static CompositeAreaUnitBuilder Mile { get; } = LengthUnit.Mile;
        /// <inheritdoc />
        public static CompositeAreaUnitBuilder NauticalMile { get; } = LengthUnit.NauticalMile;
        /// <inheritdoc />
        public static CompositeAreaUnitBuilder Parsec { get; } = LengthUnit.Parsec;
        /// <inheritdoc />
        public static CompositeAreaUnitBuilder Perch { get; } = LengthUnit.Perch;
        /// <inheritdoc />
        public static CompositeAreaUnitBuilder Pole { get; } = LengthUnit.Pole;
        /// <inheritdoc />
        public static CompositeAreaUnitBuilder Rod { get; } = LengthUnit.Rod;
        /// <inheritdoc />
        public static CompositeAreaUnitBuilder Yard { get; } = LengthUnit.Yard;

        static ICompositeUnit<None, LengthUnit> ICompositeUnit<None, LengthUnit>.CreateFrom(None unit1, LengthUnit unit2)
        {
            return CreateFrom(unit2);
        }

        /// <summary>
        /// Tries to get the length component of the area unit.
        /// </summary>
        /// <param name="unit"></param>
        /// <returns></returns>
        public bool TryGetLengthComponent([NotNullWhen(true)] out LengthUnit? unit)
        {
            return TryGetComponents<None, LengthUnit>(out _, out unit);
        }

        bool ICompositeUnit<None, LengthUnit>.TryGetComponents([NotNullWhen(true)] out None? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents(out unit1, out unit2);
        }

        /// <inheritdoc />
        public static AreaUnit SIBaseUnit { get; } = Meter.Squared;

        /// <inheritdoc />
        public static AreaUnit BaseUnit { get; } = SIBaseUnit;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: 2);

        /// <inheritdoc />
        public static AreaUnit CreateFrom(LengthUnit length)
        {
            return GetOrAddComposite(length, static l => GetOrAdd($"{l.Abbreviation}²", abr => UnitName.Of(l, 2).Build(unitName => new AreaUnit(abr, unitName, l.FactorToBase * l.FactorToBase, false))));
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            IBaseLengthUnits<CompositeAreaUnitBuilder>
        {
            /// <inheritdoc />
            public CompositeAreaUnitBuilder Angstrom => LengthUnit.Angstrom.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeAreaUnitBuilder Mile => LengthUnit.Mile.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeAreaUnitBuilder Furlong => LengthUnit.Furlong.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeAreaUnitBuilder Chain => LengthUnit.Chain.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeAreaUnitBuilder Rod => LengthUnit.Rod.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeAreaUnitBuilder Pole => LengthUnit.Pole.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeAreaUnitBuilder Perch => LengthUnit.Perch.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeAreaUnitBuilder Fathom => LengthUnit.Fathom.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeAreaUnitBuilder League => LengthUnit.League.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeAreaUnitBuilder Yard => LengthUnit.Yard.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeAreaUnitBuilder Foot => LengthUnit.Foot.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeAreaUnitBuilder Hand => LengthUnit.Hand.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeAreaUnitBuilder Inch => LengthUnit.Inch.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeAreaUnitBuilder NauticalMile => LengthUnit.NauticalMile.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeAreaUnitBuilder LightYear => LengthUnit.LightYear.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeAreaUnitBuilder AstronomicalUnit => LengthUnit.AstronomicalUnit.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeAreaUnitBuilder Meter => LengthUnit.Meter.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeAreaUnitBuilder Parsec => LengthUnit.Parsec.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableAreaUnits<out TCompositeUnit> :
            IPrefixableBaseLengthUnits<CompositeAreaUnitBuilder>
        {

        }

        /// <summary>
        /// A builder for creating composite area units
        /// </summary>
        /// <typeparam name="TUnitIn"></typeparam>
        /// <typeparam name="TCompositeUnit"></typeparam>
        public sealed class CompositeAreaBuilder<TUnitIn, TCompositeUnit> : 
            CompositeUnitBuilderBase<CompositeAreaBuilder<TUnitIn, TCompositeUnit>, TUnitIn, TCompositeUnit>,
            IBaseLengthUnits<SquaredUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit>>,
            ICompositeUnitBuilder<CompositeAreaBuilder<TUnitIn, TCompositeUnit>, TUnitIn, AreaUnit>,
            IPrefixedUnitBuilder<CompositeAreaBuilder<TUnitIn, TCompositeUnit>, IPrefixableBaseAreaUnits<TCompositeUnit>>,
            IPrefixableBaseAreaUnits<TCompositeUnit>
            where TCompositeUnit : ICompositeUnit<TUnitIn, LengthUnit>, ICompositeUnit<TUnitIn, AreaUnit>
        {
            private CompositeAreaBuilder(TUnitIn precedingUnit) : base(precedingUnit)
            {
            }

            private CompositeAreaBuilder(MetricUnitPrefix prefix) : base(prefix)
            {
            }

            private SquaredUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Create(LengthUnit unit)
            {
                return (SquaredUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit>)SquaredUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit>.CreateFrom(_precedingUnit, unit.GetPrefixedUnit(_prefix));
            }

            /// <inheritdoc />
            public static implicit operator CompositeAreaBuilder<TUnitIn, TCompositeUnit>(TUnitIn unit)
            {
                return new CompositeAreaBuilder<TUnitIn, TCompositeUnit>(unit);
            }

            /// <inheritdoc />
            static IPrefixableBaseAreaUnits<TCompositeUnit> IPrefixedUnitBuilder<CompositeAreaBuilder<TUnitIn, TCompositeUnit>, IPrefixableBaseAreaUnits<TCompositeUnit>>.Create(
                MetricUnitPrefix prefix)
            {
                return new CompositeAreaBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            /// <inheritdoc />
            public static CompositeAreaBuilder<TUnitIn, TCompositeUnit> Create(TUnitIn precedingUnit)
            {
                return new CompositeAreaBuilder<TUnitIn, TCompositeUnit>(precedingUnit);
            }

            /// <inheritdoc/>
            public SquaredUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Angstrom => Create(LengthUnit.Angstrom);

            /// <inheritdoc/>
            public SquaredUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Mile => Create(LengthUnit.Mile);

            /// <inheritdoc/>
            public SquaredUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Furlong => Create(LengthUnit.Furlong);

            /// <inheritdoc/>
            public SquaredUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Chain => Create(LengthUnit.Chain);

            /// <inheritdoc/>
            public SquaredUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Rod => Create(LengthUnit.Rod);

            /// <inheritdoc/>
            public SquaredUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Pole => Create(LengthUnit.Pole);

            /// <inheritdoc/>
            public SquaredUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Perch => Create(LengthUnit.Perch);

            /// <inheritdoc/>
            public SquaredUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Fathom => Create(LengthUnit.Fathom);

            /// <inheritdoc/>
            public SquaredUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> League => Create(LengthUnit.League);

            /// <inheritdoc/>
            public SquaredUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Yard => Create(LengthUnit.Yard);

            /// <inheritdoc/>
            public SquaredUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Foot => Create(LengthUnit.Foot);

            /// <inheritdoc/>
            public SquaredUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Hand => Create(LengthUnit.Hand);

            /// <inheritdoc/>
            public SquaredUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Inch => Create(LengthUnit.Inch);

            /// <inheritdoc/>
            public SquaredUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> NauticalMile => Create(LengthUnit.NauticalMile);

            /// <inheritdoc/>
            public SquaredUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> LightYear => Create(LengthUnit.LightYear);

            /// <inheritdoc/>
            public SquaredUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> AstronomicalUnit => Create(LengthUnit.AstronomicalUnit);

            /// <inheritdoc/>
            public SquaredUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Meter => Create(LengthUnit.Meter);

            /// <inheritdoc/>
            public SquaredUnitBuilder<TUnitIn, LengthUnit, TCompositeUnit> Parsec => Create(LengthUnit.Parsec);
        }
    }
}