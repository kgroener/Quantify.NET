using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositeRadiantIntensityUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.PowerUnit,
    Quantify.NET.Quantities.Units.SolidAngleUnit,
    Quantify.NET.Quantities.Units.SolidAngleUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.PowerUnit,
        Quantify.NET.Quantities.Units.RadiantIntensityUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Radiant intensity is the radiant flux emitted per unit of solid angle.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record RadiantIntensityUnit :
        ICompositeUnit<PowerUnit, SolidAngleUnit>, PowerUnit.IStaticPowerUnits<CompositeRadiantIntensityUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositeRadiantIntensityUnitBuilder Watt { get; } = PowerUnit.Watt;

        /// <inheritdoc/>
        public static CompositeRadiantIntensityUnitBuilder ElectricHorsepower { get; } = PowerUnit.ElectricHorsepower;

        /// <inheritdoc/>
        public static CompositeRadiantIntensityUnitBuilder Horsepower { get; } = PowerUnit.Horsepower;

        /// <inheritdoc/>
        public static CompositeRadiantIntensityUnitBuilder MetricHorsepower { get; } = PowerUnit.MetricHorsepower;

        /// <inheritdoc />
        public static RadiantIntensityUnit SIBaseUnit { get; } = Watt.Per.Steradian;

        /// <inheritdoc />
        public static RadiantIntensityUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 2, time: -3, other: -2);

        /// <summary>
        /// Creates a new radiant intensity unit from the given power and solid angle units.
        /// </summary>
        public static RadiantIntensityUnit CreateFrom(PowerUnit power, SolidAngleUnit solidAngle)
        {
            return GetOrAddComposite(power, solidAngle, static (powerUnit, solidAngleUnit) =>
            {
                var abbreviation = $"{powerUnit.Abbreviation}.{solidAngleUnit.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(powerUnit).Per(solidAngleUnit).Build(unitName => new RadiantIntensityUnit(
                        abr,
                        unitName,
                        powerUnit.FactorToBase / solidAngleUnit.FactorToBase,
                        false)));
            });
        }

        static ICompositeUnit<PowerUnit, SolidAngleUnit> ICompositeUnit<PowerUnit, SolidAngleUnit>.CreateFrom(PowerUnit unit1, SolidAngleUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out PowerUnit? unit1, [NotNullWhen(true)] out SolidAngleUnit? unit2)
        {
            return TryGetComponents<PowerUnit, SolidAngleUnit>(out unit1, out unit2);
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            PowerUnit.IBasePowerUnits<CompositeRadiantIntensityUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositeRadiantIntensityUnitBuilder ElectricHorsepower => PowerUnit.ElectricHorsepower.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeRadiantIntensityUnitBuilder Horsepower => PowerUnit.Horsepower.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeRadiantIntensityUnitBuilder MetricHorsepower => PowerUnit.MetricHorsepower.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeRadiantIntensityUnitBuilder Watt => PowerUnit.Watt.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixableRadiantIntensityUnits<out TCompositeUnit> :
            PowerUnit.IPrefixableBasePowerUnits<CompositeRadiantIntensityUnitBuilder>
        {
        }
    }
}
