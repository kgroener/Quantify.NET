using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositeSpecificHeatCapacityUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.HeatUnit,
    Quantify.NET.Quantities.Units.TemperatureDifferenceUnit,
    Quantify.NET.Quantities.Units.TemperatureDifferenceUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.HeatUnit,
        Quantify.NET.Quantities.Units.MassUnit.CompositeUnitBuilder<
            Quantify.NET.Quantities.Units.HeatUnit,
            Quantify.NET.Quantities.Units.TemperatureDifferenceUnit,
            Quantify.NET.Quantities.Units.SpecificHeatCapacityUnit>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Specific heat capacity is the heat required to raise the temperature of a unit of mass by one unit of temperature.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record SpecificHeatCapacityUnit :
        ICompositeUnit<HeatUnit, TemperatureDifferenceUnit, MassUnit>, HeatUnit.IStaticHeatUnits<CompositeSpecificHeatCapacityUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositeSpecificHeatCapacityUnitBuilder Btu { get; } = HeatUnit.Btu;

        /// <inheritdoc/>
        public static CompositeSpecificHeatCapacityUnitBuilder Calorie { get; } = HeatUnit.Calorie;

        /// <inheritdoc/>
        public static CompositeSpecificHeatCapacityUnitBuilder Joule { get; } = HeatUnit.Joule;

        /// <inheritdoc/>
        public static CompositeSpecificHeatCapacityUnitBuilder Erg { get; } = HeatUnit.Erg;

        /// <inheritdoc/>
        public static CompositeSpecificHeatCapacityUnitBuilder Foe { get; } = HeatUnit.Foe;

        /// <inheritdoc />
        public static SpecificHeatCapacityUnit SIBaseUnit { get; } = CreateFrom(HeatUnit.Joule, TemperatureDifferenceUnit.Kelvin, MassUnit.SIBaseUnit);

        /// <inheritdoc />
        public static SpecificHeatCapacityUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: 2, time: -2, temperature: -1);

        /// <summary>
        /// Creates a new specific heat capacity unit from the given heat, temperature difference and mass units.
        /// </summary>
        public static SpecificHeatCapacityUnit CreateFrom(HeatUnit heat, TemperatureDifferenceUnit temperature, MassUnit mass)
        {
            return GetOrAddComposite(heat, temperature, mass, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}.{component2.Abbreviation}⁻¹.{component3.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => new SpecificHeatCapacityUnit(
                        abr,
                        $"{component1.Name} per {component2.Name} per {component3.Name}",
                        component1.FactorToBase / (component2.FactorToBase * component3.FactorToBase),
                        false));
            });
        }

        static ICompositeUnit<IntermediateComposedUnit<HeatUnit, TemperatureDifferenceUnit>, MassUnit> ICompositeUnit<IntermediateComposedUnit<HeatUnit, TemperatureDifferenceUnit>, MassUnit>.CreateFrom(
            IntermediateComposedUnit<HeatUnit, TemperatureDifferenceUnit> unit1,
            MassUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        static ICompositeUnit<HeatUnit, TemperatureDifferenceUnit, MassUnit> ICompositeUnit<HeatUnit, TemperatureDifferenceUnit, MassUnit>.CreateFrom(HeatUnit unit1, TemperatureDifferenceUnit unit2, MassUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out HeatUnit? unit1, [NotNullWhen(true)] out TemperatureDifferenceUnit? unit2, [NotNullWhen(true)] out MassUnit? unit3)
        {
            return TryGetComponents<HeatUnit, TemperatureDifferenceUnit, MassUnit>(out unit1, out unit2, out unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<HeatUnit, TemperatureDifferenceUnit>? unit1, [NotNullWhen(true)] out MassUnit? unit2)
        {
            if (TryGetComponents<HeatUnit, TemperatureDifferenceUnit, MassUnit>(out var unit11, out var unit12, out unit2))
            {
                unit1 = (IntermediateComposedUnit<HeatUnit, TemperatureDifferenceUnit>?)IntermediateComposedUnit<HeatUnit, TemperatureDifferenceUnit>.CreateFrom(unit11, unit12)!;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            HeatUnit.IBaseHeatUnits<CompositeSpecificHeatCapacityUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositeSpecificHeatCapacityUnitBuilder Btu => HeatUnit.Btu.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeSpecificHeatCapacityUnitBuilder Calorie => HeatUnit.Calorie.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeSpecificHeatCapacityUnitBuilder Joule => HeatUnit.Joule.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeSpecificHeatCapacityUnitBuilder Erg => HeatUnit.Erg.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeSpecificHeatCapacityUnitBuilder Foe => HeatUnit.Foe.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixableSpecificHeatCapacityUnits<out TCompositeUnit> :
            HeatUnit.IPrefixableBaseHeatUnits<CompositeSpecificHeatCapacityUnitBuilder>
        {
        }
    }
}
