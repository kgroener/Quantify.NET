using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositeMomentumUnitBuilder = 
    Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
            Quantify.NET.Quantities.Units.MassUnit,
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.TimeUnit,
            Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
                Quantify.NET.Quantities.Units.MassUnit,
                Quantify.NET.Quantities.Units.LengthUnit,
                Quantify.NET.Quantities.Units.MomentumUnit>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Momentum is the product of the mass and velocity of an object. 
    /// </summary>
    [GeneratedUnit]
    public sealed partial record MomentumUnit :
        ICompositeUnit<MassUnit, VelocityUnit>,
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit>,
        MassUnit.IStaticMassUnits<CompositeMomentumUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositeMomentumUnitBuilder Gram { get; } = MassUnit.Gram;

        /// <inheritdoc/>
        public static CompositeMomentumUnitBuilder Ounce { get; } = MassUnit.Ounce;

        /// <inheritdoc/>
        public static CompositeMomentumUnitBuilder Pound { get; } = MassUnit.Pound;

        /// <inheritdoc/>
        public static CompositeMomentumUnitBuilder Ton { get; } = MassUnit.Ton;

        /// <inheritdoc/>
        public static MomentumUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Per.Second;

        /// <inheritdoc/>
        public static MomentumUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 1, time: -1);

        /// <summary>
        /// Create a MomentumUnit from mass and velocity units.
        /// </summary>
        public static MomentumUnit CreateFrom(MassUnit mass, VelocityUnit velocity)
        {
            return GetOrAddComposite(mass, velocity, static (massUnit, velocityUnit) =>
            {
                var abbreviation = $"{massUnit.Abbreviation}·{velocityUnit.Abbreviation}";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(massUnit).And(velocityUnit).Build(unitName => new MomentumUnit(
                        abr,
                        unitName,
                        massUnit.FactorToBase * velocityUnit.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        /// Create a MomentumUnit from mass, length and time units.
        /// </summary>
        public static MomentumUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(mass, length, time, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}·{component3.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).And(component2).Per(component3).Build(unitName => new MomentumUnit(
                        abr,
                        unitName,
                        component1.FactorToBase * component2.FactorToBase / component3.FactorToBase,
                        false)));
            });
        }

        static ICompositeUnit<MassUnit, VelocityUnit> ICompositeUnit<MassUnit, VelocityUnit>.CreateFrom(MassUnit unit1, VelocityUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static ICompositeUnit<MassUnit, LengthUnit, TimeUnit> ICompositeUnit<MassUnit, LengthUnit, TimeUnit>.CreateFrom(MassUnit unit1, LengthUnit unit2, TimeUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out VelocityUnit? unit2)
        {
            return TryGetComponents<MassUnit, VelocityUnit>(out unit1, out unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3)
        {
            return TryGetComponents<MassUnit, LengthUnit, TimeUnit>(out unit1, out unit2, out unit3);
        }

        bool ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit>.TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, LengthUnit>? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            if (TryGetComponents<MassUnit, LengthUnit, TimeUnit>(out var massUnit, out var lengthUnit, out var timeUnit))
            {
                unit1 = (IntermediateComposedUnit<MassUnit, LengthUnit>)IntermediateComposedUnit<MassUnit, LengthUnit>.CreateFrom(massUnit, lengthUnit);
                unit2 = timeUnit;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit> ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit>.CreateFrom(IntermediateComposedUnit<MassUnit, LengthUnit> unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            MassUnit.IBaseMassUnits<CompositeMomentumUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositeMomentumUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeMomentumUnitBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeMomentumUnitBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeMomentumUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixableMomentumUnits<out TCompositeUnit> :
            MassUnit.IPrefixableBaseMassUnits<CompositeMomentumUnitBuilder>
        {
        }
    }
}