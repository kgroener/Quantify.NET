using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using CompositeElectricChargeUnitBuilder = Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.ElectricCurrentUnit,
    Quantify.NET.Quantities.Units.ElectricChargeUnit>;


namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    ///     Electric charge is a physical property of matter that causes it to experience a force when placed in an
    ///     electromagnetic field.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record ElectricChargeUnit : ICompositeUnit<ElectricCurrentUnit, TimeUnit>, ElectricCurrentUnit.IStaticElectricCurrentUnits<CompositeElectricChargeUnitBuilder>
    {
        /// <summary>
        ///     Creates a new <see cref="ElectricChargeUnit" /> from the given electric current and time units.
        /// </summary>
        /// <param name="electricCurrent"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static ElectricChargeUnit CreateFrom(ElectricCurrentUnit electricCurrent, TimeUnit time)
        {
            return GetOrAddComposite(electricCurrent, time, static (electricCurrentUnit, timeUnit) =>
            {
                var abbreviation = $"{electricCurrentUnit.Abbreviation}.{timeUnit.Abbreviation}";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(electricCurrentUnit).And(timeUnit).Build(unitName => new ElectricChargeUnit(
                        abr,
                        unitName,
                        electricCurrentUnit.FactorToBase * timeUnit.FactorToBase,
                        false)));
            });
        }

        /// <inheritdoc />
        static ICompositeUnit<ElectricCurrentUnit, TimeUnit> ICompositeUnit<ElectricCurrentUnit, TimeUnit>.CreateFrom(ElectricCurrentUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out ElectricCurrentUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<ElectricCurrentUnit, TimeUnit>(out unit1, out unit2);
        }

        /// <inheritdoc />
        public static CompositeElectricChargeUnitBuilder Ampere { get; } = ElectricCurrentUnit.Ampere;

        /// <summary>
        ///     The coulomb is the SI unit of electric charge and is defined to be equal to the electric charged delivered by 1
        ///     ampere current in 1 second.
        /// </summary>
        [Prefixable]
        public static ElectricChargeUnit Coulomb { get; } = new("C", "coulomb", 1, true);

        /// <summary>
        ///     The statcoulomb is the unit of measurement for electrical charge used in the CGS-ESU and Gaussian system of units.
        /// </summary>
        public static ElectricChargeUnit Statcoulomb { get; } = new("statC", "statcoulomb", new Rational128(416955119, 1250000000000000000), true);

        /// <summary>
        ///     The Franklin is the unit of measurement for electrical charge used in the CGS-ESU and Gaussian system of units.
        /// </summary>
        public static ElectricChargeUnit Franklin { get; } = new("Fr", "franklin", new Rational128(416955119, 1250000000000000000), true);

        /// <summary>
        ///     The elementary charge is a fundamental physical constant, defined as the electric charge carried by a single
        ///     proton, or equivalently the magnitude of the negative electric charge carried by a single electron. It is equal to
        ///     1.602176634E-19 coulombs.
        /// </summary>
        public static ElectricChargeUnit ElementaryCharge { get; } = new("e", "elementary charge", 1.602176634E-19m, true);

        /// <inheritdoc />
        public static ElectricChargeUnit SIBaseUnit { get; } = Ampere.Second;
        /// <inheritdoc />
        public static ElectricChargeUnit BaseUnit { get; } = Coulomb;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(electricCurrent: 1, time: 1);

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            ElectricCurrentUnit.IBaseElectricCurrentUnits<CompositeElectricChargeUnitBuilder>
        {
            /// <inheritdoc />
            public CompositeElectricChargeUnitBuilder Ampere => ElectricCurrentUnit.Ampere.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableElectricChargeUnits<out TCompositeUnit> :
            ElectricCurrentUnit.IPrefixableBaseElectricCurrentUnits<CompositeElectricChargeUnitBuilder>
        {
        }
    }
}
