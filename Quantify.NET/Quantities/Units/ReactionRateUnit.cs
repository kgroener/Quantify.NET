using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositeReactionRateUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.AmountOfSubstanceUnit,
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.AmountOfSubstanceUnit,
        Quantify.NET.Quantities.Units.Base.Composition.CubedUnitBuilder<
            Quantify.NET.Quantities.Units.AmountOfSubstanceUnit,
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
                Quantify.NET.Quantities.Units.AmountOfSubstanceUnit,
                Quantify.NET.Quantities.Units.LengthUnit,
                Quantify.NET.Quantities.Units.TimeUnit,
                Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
                    Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
                        Quantify.NET.Quantities.Units.AmountOfSubstanceUnit,
                        Quantify.NET.Quantities.Units.LengthUnit>,
                    Quantify.NET.Quantities.Units.ReactionRateUnit>>>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Reaction rate is the amount of substance converted per unit of volume per unit of time.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record ReactionRateUnit :
        ICompositeUnit<AmountOfSubstanceUnit, LengthUnit, TimeUnit>, AmountOfSubstanceUnit.IStaticAmountOfSubstanceUnits<CompositeReactionRateUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositeReactionRateUnitBuilder Mole { get; } = AmountOfSubstanceUnit.Mole;

        /// <inheritdoc/>
        public static CompositeReactionRateUnitBuilder PoundMole { get; } = AmountOfSubstanceUnit.PoundMole;

        /// <inheritdoc />
        public static ReactionRateUnit SIBaseUnit { get; } = Mole.Per.Meter.Cubed.Per.Second;

        /// <inheritdoc />
        public static ReactionRateUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(time: -1, length: -3, amountOfSubstance: 1);

        /// <summary>
        /// Creates a new reaction rate unit from the given amount of substance, length (interpreted as per length cubed) and time units.
        /// </summary>
        public static ReactionRateUnit CreateFrom(AmountOfSubstanceUnit amount, LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(amount, length, time, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}.{component2.Abbreviation}⁻³.{component3.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).Per(component2, 3).Per(component3).Build(unitName => new ReactionRateUnit(
                        abr,
                        unitName,
                        component1.FactorToBase / (component2.FactorToBase * component2.FactorToBase * component2.FactorToBase * component3.FactorToBase),
                        false)));
            });
        }

        static ICompositeUnit<IntermediateComposedUnit<AmountOfSubstanceUnit, LengthUnit>, TimeUnit> ICompositeUnit<IntermediateComposedUnit<AmountOfSubstanceUnit, LengthUnit>, TimeUnit>.CreateFrom(
            IntermediateComposedUnit<AmountOfSubstanceUnit, LengthUnit> unit1,
            TimeUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        static ICompositeUnit<AmountOfSubstanceUnit, LengthUnit, TimeUnit> ICompositeUnit<AmountOfSubstanceUnit, LengthUnit, TimeUnit>.CreateFrom(AmountOfSubstanceUnit unit1, LengthUnit unit2, TimeUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out AmountOfSubstanceUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3)
        {
            return TryGetComponents<AmountOfSubstanceUnit, LengthUnit, TimeUnit>(out unit1, out unit2, out unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<AmountOfSubstanceUnit, LengthUnit>? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            if (TryGetComponents<AmountOfSubstanceUnit, LengthUnit, TimeUnit>(out var unit11, out var unit12, out unit2))
            {
                unit1 = (IntermediateComposedUnit<AmountOfSubstanceUnit, LengthUnit>?)IntermediateComposedUnit<AmountOfSubstanceUnit, LengthUnit>.CreateFrom(unit11, unit12)!;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            AmountOfSubstanceUnit.IBaseAmountOfSubstanceUnits<CompositeReactionRateUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositeReactionRateUnitBuilder Mole => AmountOfSubstanceUnit.Mole.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeReactionRateUnitBuilder PoundMole => AmountOfSubstanceUnit.PoundMole.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixableReactionRateUnits<out TCompositeUnit> :
            AmountOfSubstanceUnit.IPrefixableBaseAmountOfSubstanceUnits<CompositeReactionRateUnitBuilder>
        {
        }
    }
}
