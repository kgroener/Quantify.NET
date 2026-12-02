using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using static Quantify.NET.Quantities.Units.MassUnit;
using CompositeAngularMomentumUnitBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.MassUnit,
    Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
            Quantify.NET.Quantities.Units.MassUnit,
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.TimeUnit,
            Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
                Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
                    Quantify.NET.Quantities.Units.MassUnit,
                    Quantify.NET.Quantities.Units.LengthUnit>,
                Quantify.NET.Quantities.Units.AngularMomentumUnit>>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Angular momentum is the product of the moment of inertia and the angular velocity of an object.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record AngularMomentumUnit :
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit>,
        IStaticMassUnits<CompositeAngularMomentumUnitBuilder>
    {

        /// <inheritdoc />
        public static CompositeAngularMomentumUnitBuilder Gram { get; } = MassUnit.Gram;

        /// <inheritdoc />
        public static CompositeAngularMomentumUnitBuilder Ounce { get; } = MassUnit.Ounce;

        /// <inheritdoc />
        public static CompositeAngularMomentumUnitBuilder Pound { get; } = MassUnit.Pound;

        /// <inheritdoc />
        public static CompositeAngularMomentumUnitBuilder Ton { get; } = MassUnit.Ton;

        /// <summary>
        /// Creates a new instance of <see cref="AngularMomentumUnit"/> from the given mass, length and time units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static AngularMomentumUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(mass, length, time, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}.{component2.Abbreviation}².{component3.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).And(component2, 2).Per(component3).Build(unitName => new AngularMomentumUnit(
                        abr,
                        unitName,
                        component1.FactorToBase * component2.FactorToBase * component2.FactorToBase / component3.FactorToBase,
                        false)));
            });
        }

        /// <inheritdoc />
        public static AngularMomentumUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Squared.Per.Second;

        /// <inheritdoc />
        public static AngularMomentumUnit BaseUnit { get; } = Kilo.Gram.Meter.Squared.Per.Second;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 2, time: -1);

        /// <inheritdoc />
        static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit> ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit>.CreateFrom(
            IntermediateComposedUnit<MassUnit, LengthUnit> unit1,
            TimeUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        /// <inheritdoc />
        bool ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit>.TryGetComponents(
            [NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, LengthUnit>? unit1,
            [NotNullWhen(true)] out TimeUnit? unit2)
        {
            if (TryGetComponents<MassUnit, LengthUnit, TimeUnit>(out var unit11, out var unit12, out unit2))
            {
                unit1 = (IntermediateComposedUnit<MassUnit, LengthUnit>)IntermediateComposedUnit<MassUnit, LengthUnit>.CreateFrom(unit11, unit12);
                return true;
            }

            unit1 = null;
            return false;
        }

        /// <inheritdoc />
        static ICompositeUnit<MassUnit, LengthUnit, TimeUnit> ICompositeUnit<MassUnit, LengthUnit, TimeUnit>.CreateFrom(MassUnit unit1, LengthUnit unit2, TimeUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3)
        {
            return TryGetComponents<MassUnit, LengthUnit, TimeUnit>(out unit1, out unit2, out unit3);
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            IMassUnits<CompositeAngularMomentumUnitBuilder>
        {
        /// <inheritdoc />
            public CompositeAngularMomentumUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);
        /// <inheritdoc />
            public CompositeAngularMomentumUnitBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);
        /// <inheritdoc />
            public CompositeAngularMomentumUnitBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);
        /// <inheritdoc />
            public CompositeAngularMomentumUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableAngularMomentumUnits<out TCompositeUnit> :
            IPrefixableMassUnits<CompositeAngularMomentumUnitBuilder>
        {

        }
    }
}
