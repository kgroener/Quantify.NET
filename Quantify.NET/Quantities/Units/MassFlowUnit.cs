using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using CompositeMassFlowUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.MassUnit,
    Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.MassFlowUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Mass flow is the movement of mass per unit of time.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record MassFlowUnit : ICompositeUnit<MassUnit, TimeUnit>, MassUnit.IStaticMassUnits<CompositeMassFlowUnitBuilder>
    {
        /// <inheritdoc />
        public static CompositeMassFlowUnitBuilder Gram { get; } = MassUnit.Gram;
        /// <inheritdoc />
        public static CompositeMassFlowUnitBuilder Ounce { get; } = MassUnit.Ounce;
        /// <inheritdoc />
        public static CompositeMassFlowUnitBuilder Pound { get; } = MassUnit.Pound;
        /// <inheritdoc />
        public static CompositeMassFlowUnitBuilder Ton { get; } = MassUnit.Ton;

        static ICompositeUnit<MassUnit, TimeUnit> ICompositeUnit<MassUnit, TimeUnit>.CreateFrom(MassUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }


        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<MassUnit, TimeUnit>(out unit1, out unit2);
        }

        /// <inheritdoc />
        public static MassFlowUnit SIBaseUnit { get; } = Kilo.Gram.Per.Second;
        /// <inheritdoc />
        public static MassFlowUnit BaseUnit { get; } = SIBaseUnit;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, time: -1);

        /// <summary>
        /// Creates a new instance of <see cref="MassFlowUnit"/> from the given mass and time units.
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <returns></returns>
        public static MassFlowUnit CreateFrom(MassUnit unit1, TimeUnit unit2)
        {
            return GetOrAddComposite(unit1, unit2, static (u1, u2) =>
            {
                var abbreviation = $"{u1.Abbreviation}.{u2.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation, abr => UnitName.Of(u1).Per(u2).Build(unitName => new MassFlowUnit(abr, unitName, u1.FactorToBase / u2.FactorToBase, false)));
            });
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit>
        {
            /// <inheritdoc />
            public CompositeMassFlowUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeMassFlowUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableMassFlowUnits<out TCompositeUnit> : MassUnit.IPrefixableMassUnits<CompositeMassFlowUnitBuilder>
        {

        }
    }
}