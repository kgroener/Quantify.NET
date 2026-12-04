using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositeTemperatureGradientUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.TemperatureDifferenceUnit,
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.TemperatureDifferenceUnit,
        Quantify.NET.Quantities.Units.TemperatureGradientUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Temperature gradient is the change of temperature per unit of length.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record TemperatureGradientUnit :
        ICompositeUnit<TemperatureDifferenceUnit, LengthUnit>, TemperatureDifferenceUnit.IStaticTemperatureDifferenceUnits<CompositeTemperatureGradientUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositeTemperatureGradientUnitBuilder Kelvin { get; } = TemperatureDifferenceUnit.Kelvin;

        /// <inheritdoc/>
        public static CompositeTemperatureGradientUnitBuilder DegreesCelsius { get; } = TemperatureDifferenceUnit.DegreesCelsius;

        /// <inheritdoc/>
        public static CompositeTemperatureGradientUnitBuilder DegreesFahrenheit { get; } = TemperatureDifferenceUnit.DegreesFahrenheit;

        /// <inheritdoc/>
        public static CompositeTemperatureGradientUnitBuilder DegreesRankine { get; } = TemperatureDifferenceUnit.DegreesRankine;

        /// <inheritdoc/>
        public static CompositeTemperatureGradientUnitBuilder DegreesRømer { get; } = TemperatureDifferenceUnit.DegreesRømer;

        /// <inheritdoc/>
        public static CompositeTemperatureGradientUnitBuilder DegreesRéaumur { get; } = TemperatureDifferenceUnit.DegreesRéaumur;

        /// <inheritdoc/>
        public static CompositeTemperatureGradientUnitBuilder DegreesDelisle { get; } = TemperatureDifferenceUnit.DegreesDelisle;

        /// <inheritdoc/>
        public static CompositeTemperatureGradientUnitBuilder DegreesNewton { get; } = TemperatureDifferenceUnit.DegreesNewton;

        /// <inheritdoc />
        public static TemperatureGradientUnit SIBaseUnit { get; } = Kelvin.Per.Meter;

        /// <inheritdoc />
        public static TemperatureGradientUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: -1, temperature: 1);

        /// <summary>
        /// Creates a new temperature gradient unit from the given temperature difference and length units.
        /// </summary>
        public static TemperatureGradientUnit CreateFrom(TemperatureDifferenceUnit temperature, LengthUnit length)
        {
            return GetOrAddComposite(temperature, length, static (temperatureUnit, lengthUnit) =>
            {
                var abbreviation = $"{temperatureUnit.Abbreviation}·{lengthUnit.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(temperatureUnit).Per(lengthUnit).Build(unitName => new TemperatureGradientUnit(
                        abr,
                        unitName,
                        temperatureUnit.FactorToBase / lengthUnit.FactorToBase,
                        false)));
            });
        }

        static ICompositeUnit<TemperatureDifferenceUnit, LengthUnit> ICompositeUnit<TemperatureDifferenceUnit, LengthUnit>.CreateFrom(TemperatureDifferenceUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out TemperatureDifferenceUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<TemperatureDifferenceUnit, LengthUnit>(out unit1, out unit2);
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            TemperatureDifferenceUnit.IBaseTemperatureDifferenceUnits<CompositeTemperatureGradientUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositeTemperatureGradientUnitBuilder Kelvin => TemperatureDifferenceUnit.Kelvin.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeTemperatureGradientUnitBuilder DegreesCelsius => TemperatureDifferenceUnit.DegreesCelsius.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeTemperatureGradientUnitBuilder DegreesFahrenheit => TemperatureDifferenceUnit.DegreesFahrenheit.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeTemperatureGradientUnitBuilder DegreesRankine => TemperatureDifferenceUnit.DegreesRankine.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeTemperatureGradientUnitBuilder DegreesRømer => TemperatureDifferenceUnit.DegreesRømer.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeTemperatureGradientUnitBuilder DegreesRéaumur => TemperatureDifferenceUnit.DegreesRéaumur.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeTemperatureGradientUnitBuilder DegreesDelisle => TemperatureDifferenceUnit.DegreesDelisle.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeTemperatureGradientUnitBuilder DegreesNewton => TemperatureDifferenceUnit.DegreesNewton.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixableTemperatureGradientUnits<out TCompositeUnit> :
            TemperatureDifferenceUnit.IPrefixableBaseTemperatureDifferenceUnits<CompositeTemperatureGradientUnitBuilder>
        {
        }
    }
}
