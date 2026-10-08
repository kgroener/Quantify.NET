using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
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
    [GeneratedUnit]
    public sealed partial record ThermalResistanceUnit :
        ICompositeUnit<TemperatureDifferenceUnit, PowerUnit>, TemperatureDifferenceUnit.IStaticTemperatureDifferenceUnits<CompositeThermalResistanceUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositeThermalResistanceUnitBuilder Kelvin { get; } = TemperatureDifferenceUnit.Kelvin;

        /// <inheritdoc/>
        public static CompositeThermalResistanceUnitBuilder DegreesCelsius { get; } = TemperatureDifferenceUnit.DegreesCelsius;

        /// <inheritdoc/>
        public static CompositeThermalResistanceUnitBuilder DegreesFahrenheit { get; } = TemperatureDifferenceUnit.DegreesFahrenheit;

        /// <inheritdoc/>
        public static CompositeThermalResistanceUnitBuilder DegreesRankine { get; } = TemperatureDifferenceUnit.DegreesRankine;

        /// <inheritdoc/>
        public static CompositeThermalResistanceUnitBuilder DegreesRømer { get; } = TemperatureDifferenceUnit.DegreesRømer;

        /// <inheritdoc/>
        public static CompositeThermalResistanceUnitBuilder DegreesRéaumur { get; } = TemperatureDifferenceUnit.DegreesRéaumur;

        /// <inheritdoc/>
        public static CompositeThermalResistanceUnitBuilder DegreesDelisle { get; } = TemperatureDifferenceUnit.DegreesDelisle;

        /// <inheritdoc/>
        public static CompositeThermalResistanceUnitBuilder DegreesNewton { get; } = TemperatureDifferenceUnit.DegreesNewton;

        /// <inheritdoc />
        public static ThermalResistanceUnit SIBaseUnit { get; } = CreateFrom(TemperatureDifferenceUnit.Kelvin, PowerUnit.Watt);

        /// <inheritdoc />
        public static ThermalResistanceUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(time: 3, length: -2, mass: -1, temperature: 1);

        /// <summary>
        /// Creates a new thermal resistance unit from the given temperature difference and power units.
        /// </summary>
        public static ThermalResistanceUnit CreateFrom(TemperatureDifferenceUnit temperature, PowerUnit power)
        {
            var abbreviation = $"{temperature.Abbreviation}.{power.Abbreviation}⁻¹";
            return GetOrAdd(
                abbreviation,
                abr => new ThermalResistanceUnit(
                    abr,
                    $"{temperature.Name} per {power.Name}",
                    temperature.FactorToBase / power.FactorToBase,
                    false));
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
