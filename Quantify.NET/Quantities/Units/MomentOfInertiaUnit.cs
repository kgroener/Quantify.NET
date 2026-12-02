using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositeMomentOfInertiaUnitBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.MassUnit,
    Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.MomentOfInertiaUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Moment of inertia is a physical quantity that describes how much torque is required for a desired angular acceleration about a rotational axis. It depends on the mass distribution of the object relative to the axis of rotation.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record MomentOfInertiaUnit :
        ICompositeUnit<MassUnit, LengthUnit>,
        MassUnit.IStaticMassUnits<CompositeMomentOfInertiaUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositeMomentOfInertiaUnitBuilder Gram { get; } = MassUnit.Gram;

        /// <inheritdoc/>
        public static CompositeMomentOfInertiaUnitBuilder Ounce { get; } = MassUnit.Ounce;

        /// <inheritdoc/>
        public static CompositeMomentOfInertiaUnitBuilder Pound { get; } = MassUnit.Pound;

        /// <inheritdoc/>
        public static CompositeMomentOfInertiaUnitBuilder Ton { get; } = MassUnit.Ton;

        /// <inheritdoc/>
        public static MomentOfInertiaUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Squared;

        /// <inheritdoc/>
        public static MomentOfInertiaUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 2);

        /// <summary>
        /// Creates a moment of inertia unit from a mass unit and a length unit (squared).
        /// </summary>
        public static MomentOfInertiaUnit CreateFrom(MassUnit mass, LengthUnit length)
        {
            return GetOrAddComposite(mass, length, static (massUnit, lengthUnit) =>
            {
                var abbreviation = $"{massUnit.Abbreviation}.{lengthUnit.Abbreviation}²";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(massUnit).And(lengthUnit, 2).Build(unitName => new MomentOfInertiaUnit(
                        abr,
                        unitName,
                        massUnit.FactorToBase * lengthUnit.FactorToBase * lengthUnit.FactorToBase,
                        false)));
            });
        }

        static ICompositeUnit<MassUnit, LengthUnit> ICompositeUnit<MassUnit, LengthUnit>.CreateFrom(MassUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<MassUnit, LengthUnit>(out unit1, out unit2);
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            MassUnit.IBaseMassUnits<CompositeMomentOfInertiaUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositeMomentOfInertiaUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeMomentOfInertiaUnitBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeMomentOfInertiaUnitBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeMomentOfInertiaUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixableMomentOfInertiaUnits<out TCompositeUnit> :
            MassUnit.IPrefixableBaseMassUnits<CompositeMomentOfInertiaUnitBuilder>
        {
        }
    }
}