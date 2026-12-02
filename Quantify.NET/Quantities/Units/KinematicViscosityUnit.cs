using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;
using CompositeKinematicViscosityUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.TimeUnit,
        Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.KinematicViscosityUnit>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Kinematic viscosity is defined as the ratio of dynamic viscosity to density.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record KinematicViscosityUnit :
        ICompositeUnit<LengthUnit, TimeUnit>, LengthUnit.IStaticLengthUnits<CompositeKinematicViscosityUnitBuilder>
    {
        /// <inheritdoc />
        public static CompositeKinematicViscosityUnitBuilder Meter => LengthUnit.Meter;

        /// <inheritdoc />
        public static CompositeKinematicViscosityUnitBuilder Parsec => LengthUnit.Parsec;

        /// <inheritdoc />
        public static CompositeKinematicViscosityUnitBuilder Angstrom => LengthUnit.Angstrom;

        /// <inheritdoc />
        public static CompositeKinematicViscosityUnitBuilder Mile => LengthUnit.Mile;

        /// <inheritdoc />
        public static CompositeKinematicViscosityUnitBuilder Furlong => LengthUnit.Furlong;

        /// <inheritdoc />
        public static CompositeKinematicViscosityUnitBuilder Chain => LengthUnit.Chain;

        /// <inheritdoc />
        public static CompositeKinematicViscosityUnitBuilder Rod => LengthUnit.Rod;

        /// <inheritdoc />
        public static CompositeKinematicViscosityUnitBuilder Pole => LengthUnit.Pole;

        /// <inheritdoc />
        public static CompositeKinematicViscosityUnitBuilder Perch => LengthUnit.Perch;

        /// <inheritdoc />
        public static CompositeKinematicViscosityUnitBuilder Fathom => LengthUnit.Fathom;

        /// <inheritdoc />
        public static CompositeKinematicViscosityUnitBuilder League => LengthUnit.League;

        /// <inheritdoc />
        public static CompositeKinematicViscosityUnitBuilder Yard => LengthUnit.Yard;

        /// <inheritdoc />
        public static CompositeKinematicViscosityUnitBuilder Foot => LengthUnit.Foot;

        /// <inheritdoc />
        public static CompositeKinematicViscosityUnitBuilder Hand => LengthUnit.Hand;

        /// <inheritdoc />
        public static CompositeKinematicViscosityUnitBuilder Inch => LengthUnit.Inch;

        /// <inheritdoc />
        public static CompositeKinematicViscosityUnitBuilder NauticalMile => LengthUnit.NauticalMile;

        /// <inheritdoc />
        public static CompositeKinematicViscosityUnitBuilder LightYear => LengthUnit.LightYear;

        /// <inheritdoc />
        public static CompositeKinematicViscosityUnitBuilder AstronomicalUnit => LengthUnit.AstronomicalUnit;

        /// <summary>
        /// Stoke is a unit of kinematic viscosity, where 1 stoke is equal to 1 cm²/s or 1E-4 m²/s.
        /// </summary>
        [Prefixable]
        public static KinematicViscosityUnit Stoke { get; } = new("St", "stoke", new Rational128(1, 10000), true);

        /// <inheritdoc />
        public static KinematicViscosityUnit SIBaseUnit { get; } = Meter.Squared.Per.Second;
        /// <inheritdoc />
        public static KinematicViscosityUnit BaseUnit { get; } = SIBaseUnit;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: 2, time: -1);

        /// <summary>
        /// Creates a new instance of <see cref="KinematicViscosityUnit"/> using the given length and time.
        /// </summary>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static KinematicViscosityUnit CreateFrom(LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(length, time, static (lengthUnit, timeUnit) =>
            {
                var abbreviation = $"{lengthUnit.Abbreviation}².{timeUnit.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(lengthUnit, 2).Per(timeUnit).Build(unitName => new KinematicViscosityUnit(
                        abr,
                        unitName,
                        lengthUnit.FactorToBase * lengthUnit.FactorToBase / timeUnit.FactorToBase,
                        false)));
            });
        }

        static ICompositeUnit<LengthUnit, TimeUnit> ICompositeUnit<LengthUnit, TimeUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out LengthUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<LengthUnit, TimeUnit>(out unit1, out unit2);
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            LengthUnit.IBaseLengthUnits<CompositeKinematicViscosityUnitBuilder>
        {
            /// <inheritdoc />
            public CompositeKinematicViscosityUnitBuilder Angstrom => LengthUnit.Angstrom.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeKinematicViscosityUnitBuilder Mile => LengthUnit.Mile.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeKinematicViscosityUnitBuilder Furlong => LengthUnit.Furlong.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeKinematicViscosityUnitBuilder Chain => LengthUnit.Chain.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeKinematicViscosityUnitBuilder Rod => LengthUnit.Rod.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeKinematicViscosityUnitBuilder Pole => LengthUnit.Pole.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeKinematicViscosityUnitBuilder Perch => LengthUnit.Perch.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeKinematicViscosityUnitBuilder Fathom => LengthUnit.Fathom.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeKinematicViscosityUnitBuilder League => LengthUnit.League.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeKinematicViscosityUnitBuilder Yard => LengthUnit.Yard.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeKinematicViscosityUnitBuilder Foot => LengthUnit.Foot.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeKinematicViscosityUnitBuilder Hand => LengthUnit.Hand.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeKinematicViscosityUnitBuilder Inch => LengthUnit.Inch.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeKinematicViscosityUnitBuilder NauticalMile => LengthUnit.NauticalMile.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeKinematicViscosityUnitBuilder LightYear => LengthUnit.LightYear.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeKinematicViscosityUnitBuilder AstronomicalUnit => LengthUnit.AstronomicalUnit.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeKinematicViscosityUnitBuilder Meter => LengthUnit.Meter.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeKinematicViscosityUnitBuilder Parsec => LengthUnit.Parsec.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixableKinematicViscosityUnits<out TCompositeUnit> :
            LengthUnit.IPrefixableBaseLengthUnits<CompositeKinematicViscosityUnitBuilder>
        {
        }

    }
}
