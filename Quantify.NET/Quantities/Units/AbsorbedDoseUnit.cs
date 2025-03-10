using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using static Quantify.NET.Quantities.Units.EnergyUnit;
using CompositeAbsorbedDoseUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.EnergyUnit,
    Quantify.NET.Quantities.Units.MassUnit, Quantify.NET.Quantities.Units.MassUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.EnergyUnit,
        Quantify.NET.Quantities.Units.AbsorbedDoseUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    ///    The absorbed dose is the amount of energy absorbed per unit mass.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record AbsorbedDoseUnit : ICompositeUnit<EnergyUnit, MassUnit>, IStaticEnergyUnits<CompositeAbsorbedDoseUnitBuilder>
    {
        /// <summary>
        ///    Gray is the SI unit of absorbed dose, where 1 Gray is equal to 1 joule of energy absorbed per kilogram of mass.
        /// </summary>
        [Prefixable]
        public static AbsorbedDoseUnit Gray { get; } = new AbsorbedDoseUnit("Gy", "Gray", 1, true);

        /// <summary>
        ///   Rad is the unit of absorbed dose, where 1 Rad is equal to 0.01 joules of energy absorbed per kilogram of mass.
        /// </summary>
        [Prefixable]
        public static AbsorbedDoseUnit Rad { get; } = new AbsorbedDoseUnit("rad", "rad", 0.01, true);

        /// <inheritdoc />
        public static CompositeAbsorbedDoseUnitBuilder Joule => EnergyUnit.Joule;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseUnitBuilder Btu { get; } = EnergyUnit.Btu;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseUnitBuilder Calorie { get; } = EnergyUnit.Calorie;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseUnitBuilder ElectronVolt { get; } = EnergyUnit.ElectronVolt;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseUnitBuilder Erg { get; } = EnergyUnit.Erg;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseUnitBuilder Foe { get; } = EnergyUnit.Foe;
        /// <inheritdoc />
        public static CompositeAbsorbedDoseUnitBuilder FootPound { get; } = EnergyUnit.FootPound;

        /// <inheritdoc />
        public static AbsorbedDoseUnit SIBaseUnit => Joule.Per.Kilo.Gram;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: 2, time: -2);

        static ICompositeUnit<EnergyUnit, MassUnit> ICompositeUnit<EnergyUnit, MassUnit>.CreateFrom(EnergyUnit unit1, MassUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public static AbsorbedDoseUnit CreateFrom(EnergyUnit energy, MassUnit mass)
        {
            var abbreviation = $"{energy.Abbreviation}.{mass.Abbreviation}⁻¹";
            return GetOrAdd(
                abbreviation,
                abr => new AbsorbedDoseUnit(
                    abr,
                    $"{energy.Name} per {mass.Name}",
                    energy.FactorToBase / mass.FactorToBase,
                    false));
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out EnergyUnit? unit1, [NotNullWhen(true)] out MassUnit? unit2)
        {
            return TryGetComponents<EnergyUnit, MassUnit>(out unit1, out unit2);
        }

        public partial class CompositeUnitBuilderBase<TSelf, TUnitIn, TCompositeUnit> :
            IBaseEnergyUnits<CompositeAbsorbedDoseUnitBuilder>
        {
            /// <inheritdoc />
            public CompositeAbsorbedDoseUnitBuilder Erg => EnergyUnit.Erg.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAbsorbedDoseUnitBuilder Foe => EnergyUnit.Foe.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAbsorbedDoseUnitBuilder FootPound => EnergyUnit.FootPound.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAbsorbedDoseUnitBuilder Btu => EnergyUnit.Btu.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAbsorbedDoseUnitBuilder Calorie => EnergyUnit.Calorie.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAbsorbedDoseUnitBuilder ElectronVolt => EnergyUnit.ElectronVolt.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAbsorbedDoseUnitBuilder Joule => EnergyUnit.Joule.GetPrefixedUnit(_prefix);

        }

        public partial interface IPrefixableAbsorbedDoseUnits<out TCompositeUnit> :
            IPrefixableBaseEnergyUnits<CompositeAbsorbedDoseUnitBuilder>
        {

        }
    }
}
