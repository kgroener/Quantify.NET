using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositeThermalResistanceUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.TemperatureDifferenceUnit,
    Quantify.NET.Quantities.Units.PowerUnit,
    Quantify.NET.Quantities.Units.PowerUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.TemperatureDifferenceUnit,
        Quantify.NET.Quantities.Units.ThermalResistanceUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Thermal resistance is the temperature difference required to drive one unit of heat flow.
    /// </summary>
    /// <remarks>
    /// Use <see cref="SIBaseUnit"/> for K·W⁻¹, or build a unit by chaining a temperature difference unit, <c>Per</c>
    /// and a power unit, e.g. <c>ThermalResistanceUnit.Kelvin.Per.Watt</c> or <c>ThermalResistanceUnit.DegreesCelsius.Per.Kilo.Watt</c>.
    /// </remarks>
    [GeneratedUnit]
    public sealed partial record ThermalResistanceUnit :
        ICompositeUnit<TemperatureDifferenceUnit, PowerUnit>, TemperatureDifferenceUnit.IStaticTemperatureDifferenceUnits<CompositeThermalResistanceUnitBuilder>
    {
        /// <inheritdoc/>
        /// <remarks>
        /// Not a complete unit yet. Complete it with a power unit, e.g. <c>ThermalResistanceUnit.Kelvin.Per.Watt</c>.
        /// </remarks>
        public static CompositeThermalResistanceUnitBuilder Kelvin { get; } = TemperatureDifferenceUnit.Kelvin;

        /// <inheritdoc/>
        /// <remarks>
        /// Not a complete unit yet. Complete it with a power unit, e.g. <c>ThermalResistanceUnit.DegreesCelsius.Per.Watt</c>.
        /// </remarks>
        public static CompositeThermalResistanceUnitBuilder DegreesCelsius { get; } = TemperatureDifferenceUnit.DegreesCelsius;

        /// <inheritdoc/>
        /// <remarks>
        /// Not a complete unit yet. Complete it with a power unit, e.g. <c>ThermalResistanceUnit.DegreesFahrenheit.Per.Watt</c>.
        /// </remarks>
        public static CompositeThermalResistanceUnitBuilder DegreesFahrenheit { get; } = TemperatureDifferenceUnit.DegreesFahrenheit;

        /// <inheritdoc/>
        /// <remarks>
        /// Not a complete unit yet. Complete it with a power unit, e.g. <c>ThermalResistanceUnit.DegreesRankine.Per.Watt</c>.
        /// </remarks>
        public static CompositeThermalResistanceUnitBuilder DegreesRankine { get; } = TemperatureDifferenceUnit.DegreesRankine;

        /// <inheritdoc/>
        /// <remarks>
        /// Not a complete unit yet. Complete it with a power unit, e.g. <c>ThermalResistanceUnit.DegreesRømer.Per.Watt</c>.
        /// </remarks>
        public static CompositeThermalResistanceUnitBuilder DegreesRømer { get; } = TemperatureDifferenceUnit.DegreesRømer;

        /// <inheritdoc/>
        /// <remarks>
        /// Not a complete unit yet. Complete it with a power unit, e.g. <c>ThermalResistanceUnit.DegreesRéaumur.Per.Watt</c>.
        /// </remarks>
        public static CompositeThermalResistanceUnitBuilder DegreesRéaumur { get; } = TemperatureDifferenceUnit.DegreesRéaumur;

        /// <inheritdoc/>
        /// <remarks>
        /// Not a complete unit yet. Complete it with a power unit, e.g. <c>ThermalResistanceUnit.DegreesDelisle.Per.Watt</c>.
        /// </remarks>
        public static CompositeThermalResistanceUnitBuilder DegreesDelisle { get; } = TemperatureDifferenceUnit.DegreesDelisle;

        /// <inheritdoc/>
        /// <remarks>
        /// Not a complete unit yet. Complete it with a power unit, e.g. <c>ThermalResistanceUnit.DegreesNewton.Per.Watt</c>.
        /// </remarks>
        public static CompositeThermalResistanceUnitBuilder DegreesNewton { get; } = TemperatureDifferenceUnit.DegreesNewton;

        /// <inheritdoc />
        public static ThermalResistanceUnit SIBaseUnit { get; } = Kelvin.Per.Watt;

        /// <inheritdoc />
        public static ThermalResistanceUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(time: 3, length: -2, mass: -1, temperature: 1);

        /// <summary>
        /// Creates a new thermal resistance unit from the given temperature difference and power units.
        /// </summary>
        public static ThermalResistanceUnit CreateFrom(TemperatureDifferenceUnit temperature, PowerUnit power)
        {
            return GetOrAddComposite(temperature, power, static (temperatureUnit, powerUnit) =>
            {
                var abbreviation = $"{temperatureUnit.Abbreviation}·{powerUnit.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(temperatureUnit).Per(powerUnit).Build(unitName => new ThermalResistanceUnit(
                        abr,
                        unitName,
                        temperatureUnit.FactorToBase / powerUnit.FactorToBase,
                        false)));
            });
        }

        static ICompositeUnit<TemperatureDifferenceUnit, PowerUnit> ICompositeUnit<TemperatureDifferenceUnit, PowerUnit>.CreateFrom(TemperatureDifferenceUnit unit1, PowerUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out TemperatureDifferenceUnit? unit1, [NotNullWhen(true)] out PowerUnit? unit2)
        {
            return TryGetComponents<TemperatureDifferenceUnit, PowerUnit>(out unit1, out unit2);
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            TemperatureDifferenceUnit.IBaseTemperatureDifferenceUnits<CompositeThermalResistanceUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositeThermalResistanceUnitBuilder Kelvin => TemperatureDifferenceUnit.Kelvin.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeThermalResistanceUnitBuilder DegreesCelsius => TemperatureDifferenceUnit.DegreesCelsius.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeThermalResistanceUnitBuilder DegreesFahrenheit => TemperatureDifferenceUnit.DegreesFahrenheit.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeThermalResistanceUnitBuilder DegreesRankine => TemperatureDifferenceUnit.DegreesRankine.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeThermalResistanceUnitBuilder DegreesRømer => TemperatureDifferenceUnit.DegreesRømer.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeThermalResistanceUnitBuilder DegreesRéaumur => TemperatureDifferenceUnit.DegreesRéaumur.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeThermalResistanceUnitBuilder DegreesDelisle => TemperatureDifferenceUnit.DegreesDelisle.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeThermalResistanceUnitBuilder DegreesNewton => TemperatureDifferenceUnit.DegreesNewton.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixableThermalResistanceUnits<out TCompositeUnit> :
            TemperatureDifferenceUnit.IPrefixableBaseTemperatureDifferenceUnits<CompositeThermalResistanceUnitBuilder>
        {
        }
    }
}
