using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Attributes;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositeMassConcentrationUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.MassUnit,
    Quantify.NET.Quantities.Units.MassUnit, Quantify.NET.Quantities.Units.MassUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.MassConcentrationUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Mass concentration is the ratio of mass of a constituent to the total mass of a mixture.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record MassConcentrationUnit : ICompositeUnit<MassUnit, MassUnit>,
        MassUnit.IStaticMassUnits<CompositeMassConcentrationUnitBuilder>
    {
        /// <summary>
        /// Represents a percentage, which is a ratio expressed as a fraction of 100.
        /// </summary>
        public static MassConcentrationUnit Percentage { get; } = new("%", "percentage", new Rational128(1, 100), false);

        /// <summary>
        /// Represents a permille, which is a ratio expressed as a fraction of 1,000.
        /// </summary>
        public static MassConcentrationUnit Permille { get; } = new("‰", "permille", new Rational128(1, 1000), false);

        /// <summary>
        /// Represents a permyriad, which is a ratio expressed as a fraction of 10,000.
        /// </summary>
        public static MassConcentrationUnit Permyriad { get; } = new("‱", "permyriad", new Rational128(1, 10000), false);

        /// <summary>
        /// Represents parts per million (ppm), which is a ratio expressed as a fraction of 1,000,000.
        /// </summary>
        public static MassConcentrationUnit PartsPerMillion { get; } = new("ppm", "parts per million", new Rational128(1, 1000000), false);

        /// <summary>
        /// Represents parts per billion (ppb), which is a ratio expressed as a fraction of 1,000,000,000.
        /// </summary>
        public static MassConcentrationUnit PartsPerBillion { get; } = new("ppb", "parts per billion", new Rational128(1, 1000000000), false);

        /// <summary>
        /// Represents parts per trillion (ppt), which is a ratio expressed as a fraction of 1,000,000,000,000.
        /// </summary>
        public static MassConcentrationUnit PartsPerTrillion { get; } = new("ppt", "parts per trillion", new Rational128(1, 1000000000000), false);

        /// <inheritdoc />
        public static CompositeMassConcentrationUnitBuilder Gram => MassUnit.Gram;

        /// <inheritdoc />
        public static CompositeMassConcentrationUnitBuilder Ton => MassUnit.Ton;

        /// <inheritdoc />
        public static CompositeMassConcentrationUnitBuilder Pound => MassUnit.Pound;

        /// <inheritdoc />
        public static CompositeMassConcentrationUnitBuilder Ounce => MassUnit.Ounce;

        /// <inheritdoc />
        public static MassConcentrationUnit SIBaseUnit { get; } = Kilo.Gram.Per.Kilo.Gram;
        /// <inheritdoc />
        public static MassConcentrationUnit BaseUnit { get; } = SIBaseUnit;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: 0);

        /// <summary>
        /// Creates a new Mass concentration unit from the given Mass units.
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <returns></returns>
        public static MassConcentrationUnit CreateFrom(MassUnit unit1, MassUnit unit2)
        {
            return GetOrAddComposite(unit1, unit2, static (u1, u2) =>
            {
                var abbreviation = $"{u1.Abbreviation}.{u2.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation, abr => UnitName.Of(u1).Per(u2).Build(unitName => new MassConcentrationUnit(
                    abr,
                    unitName,
                    u1.FactorToBase / u2.FactorToBase,
                    false)));
            });
        }

        static ICompositeUnit<MassUnit, MassUnit> ICompositeUnit<MassUnit, MassUnit>.CreateFrom(MassUnit unit1, MassUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out MassUnit? unit2)
        {
            return TryGetComponents<MassUnit, MassUnit>(out unit1, out unit2);
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit>
        {
            /// <inheritdoc />
            public CompositeMassConcentrationUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeMassConcentrationUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableMassConcentrationUnits<out TCompositeUnit> : MassUnit.IPrefixableMassUnits<CompositeMassConcentrationUnitBuilder>
        {

        }
    }
}
