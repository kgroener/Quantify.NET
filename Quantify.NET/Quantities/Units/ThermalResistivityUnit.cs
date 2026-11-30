using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositeThermalResistivityUnitBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.TemperatureDifferenceUnit,
    Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
        Quantify.NET.Quantities.Units.TemperatureDifferenceUnit,
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.PowerUnit,
        Quantify.NET.Quantities.Units.PowerUnit.CompositeUnitBuilder<
            Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
                Quantify.NET.Quantities.Units.TemperatureDifferenceUnit,
                Quantify.NET.Quantities.Units.LengthUnit>,
            Quantify.NET.Quantities.Units.ThermalResistivityUnit>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Thermal resistivity is the reciprocal of thermal conductivity.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record ThermalResistivityUnit :
        ICompositeUnit<TemperatureDifferenceUnit, LengthUnit, PowerUnit>, TemperatureDifferenceUnit.IStaticTemperatureDifferenceUnits<CompositeThermalResistivityUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositeThermalResistivityUnitBuilder Kelvin { get; } = TemperatureDifferenceUnit.Kelvin;

        /// <inheritdoc/>
        public static CompositeThermalResistivityUnitBuilder DegreesCelsius { get; } = TemperatureDifferenceUnit.DegreesCelsius;

        /// <inheritdoc/>
        public static CompositeThermalResistivityUnitBuilder DegreesFahrenheit { get; } = TemperatureDifferenceUnit.DegreesFahrenheit;

        /// <inheritdoc/>
        public static CompositeThermalResistivityUnitBuilder DegreesRankine { get; } = TemperatureDifferenceUnit.DegreesRankine;

        /// <inheritdoc/>
        public static CompositeThermalResistivityUnitBuilder DegreesRømer { get; } = TemperatureDifferenceUnit.DegreesRømer;

        /// <inheritdoc/>
        public static CompositeThermalResistivityUnitBuilder DegreesRéaumur { get; } = TemperatureDifferenceUnit.DegreesRéaumur;

        /// <inheritdoc/>
        public static CompositeThermalResistivityUnitBuilder DegreesDelisle { get; } = TemperatureDifferenceUnit.DegreesDelisle;

        /// <inheritdoc/>
        public static CompositeThermalResistivityUnitBuilder DegreesNewton { get; } = TemperatureDifferenceUnit.DegreesNewton;

        /// <inheritdoc />
        public static ThermalResistivityUnit SIBaseUnit { get; } = Kelvin.Meter.Per.Watt;

        /// <inheritdoc />
        public static ThermalResistivityUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: -1, length: -1, time: 3, temperature: 1);

        /// <summary>
        /// Creates a new thermal resistivity unit from the given temperature difference, length and power units.
        /// </summary>
        public static ThermalResistivityUnit CreateFrom(TemperatureDifferenceUnit temperature, LengthUnit length, PowerUnit power)
        {
            return GetOrAddComposite(temperature, length, power, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}.{component2.Abbreviation}.{component3.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).And(component2).Per(component3).Build(unitName => new ThermalResistivityUnit(
                        abr,
                        unitName,
                        component1.FactorToBase * component2.FactorToBase / component3.FactorToBase,
                        false)));
            });
        }

        static ICompositeUnit<IntermediateComposedUnit<TemperatureDifferenceUnit, LengthUnit>, PowerUnit> ICompositeUnit<IntermediateComposedUnit<TemperatureDifferenceUnit, LengthUnit>, PowerUnit>.CreateFrom(
            IntermediateComposedUnit<TemperatureDifferenceUnit, LengthUnit> unit1,
            PowerUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        static ICompositeUnit<TemperatureDifferenceUnit, LengthUnit, PowerUnit> ICompositeUnit<TemperatureDifferenceUnit, LengthUnit, PowerUnit>.CreateFrom(TemperatureDifferenceUnit unit1, LengthUnit unit2, PowerUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out TemperatureDifferenceUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out PowerUnit? unit3)
        {
            return TryGetComponents<TemperatureDifferenceUnit, LengthUnit, PowerUnit>(out unit1, out unit2, out unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<TemperatureDifferenceUnit, LengthUnit>? unit1, [NotNullWhen(true)] out PowerUnit? unit2)
        {
            if (TryGetComponents<TemperatureDifferenceUnit, LengthUnit, PowerUnit>(out var unit11, out var unit12, out unit2))
            {
                unit1 = (IntermediateComposedUnit<TemperatureDifferenceUnit, LengthUnit>?)IntermediateComposedUnit<TemperatureDifferenceUnit, LengthUnit>.CreateFrom(unit11, unit12)!;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            TemperatureDifferenceUnit.IBaseTemperatureDifferenceUnits<CompositeThermalResistivityUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositeThermalResistivityUnitBuilder Kelvin => TemperatureDifferenceUnit.Kelvin.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeThermalResistivityUnitBuilder DegreesCelsius => TemperatureDifferenceUnit.DegreesCelsius.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeThermalResistivityUnitBuilder DegreesFahrenheit => TemperatureDifferenceUnit.DegreesFahrenheit.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeThermalResistivityUnitBuilder DegreesRankine => TemperatureDifferenceUnit.DegreesRankine.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeThermalResistivityUnitBuilder DegreesRømer => TemperatureDifferenceUnit.DegreesRømer.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeThermalResistivityUnitBuilder DegreesRéaumur => TemperatureDifferenceUnit.DegreesRéaumur.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeThermalResistivityUnitBuilder DegreesDelisle => TemperatureDifferenceUnit.DegreesDelisle.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeThermalResistivityUnitBuilder DegreesNewton => TemperatureDifferenceUnit.DegreesNewton.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixableThermalResistivityUnits<out TCompositeUnit> :
            TemperatureDifferenceUnit.IPrefixableBaseTemperatureDifferenceUnits<CompositeThermalResistivityUnitBuilder>
        {
        }
    }
}
