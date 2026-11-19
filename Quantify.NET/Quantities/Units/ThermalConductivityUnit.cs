using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositeThermalConductivityUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.PowerUnit,
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.PowerUnit,
        Quantify.NET.Quantities.Units.TemperatureDifferenceUnit.CompositeUnitBuilder<
            Quantify.NET.Quantities.Units.PowerUnit,
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.ThermalConductivityUnit>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Thermal conductivity is the ability of a material to conduct heat.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record ThermalConductivityUnit :
        ICompositeUnit<PowerUnit, LengthUnit, TemperatureDifferenceUnit>, PowerUnit.IStaticPowerUnits<CompositeThermalConductivityUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositeThermalConductivityUnitBuilder Watt { get; } = PowerUnit.Watt;

        /// <inheritdoc/>
        public static CompositeThermalConductivityUnitBuilder ElectricHorsepower { get; } = PowerUnit.ElectricHorsepower;

        /// <inheritdoc/>
        public static CompositeThermalConductivityUnitBuilder Horsepower { get; } = PowerUnit.Horsepower;

        /// <inheritdoc/>
        public static CompositeThermalConductivityUnitBuilder MetricHorsepower { get; } = PowerUnit.MetricHorsepower;

        /// <inheritdoc />
        public static ThermalConductivityUnit SIBaseUnit { get; } = CreateFrom(PowerUnit.Watt, LengthUnit.Meter, TemperatureDifferenceUnit.Kelvin);

        /// <inheritdoc />
        public static ThermalConductivityUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 1, time: -3, temperature: -1);

        /// <summary>
        /// Creates a new thermal conductivity unit from the given power, length and temperature difference units.
        /// </summary>
        public static ThermalConductivityUnit CreateFrom(PowerUnit power, LengthUnit length, TemperatureDifferenceUnit temperature)
        {
            return GetOrAddComposite(power, length, temperature, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}.{component2.Abbreviation}⁻¹.{component3.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => new ThermalConductivityUnit(
                        abr,
                        $"{component1.Name} per {component2.Name} per {component3.Name}",
                        component1.FactorToBase / (component2.FactorToBase * component3.FactorToBase),
                        false));
            });
        }

        static ICompositeUnit<IntermediateComposedUnit<PowerUnit, LengthUnit>, TemperatureDifferenceUnit> ICompositeUnit<IntermediateComposedUnit<PowerUnit, LengthUnit>, TemperatureDifferenceUnit>.CreateFrom(
            IntermediateComposedUnit<PowerUnit, LengthUnit> unit1,
            TemperatureDifferenceUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        static ICompositeUnit<PowerUnit, LengthUnit, TemperatureDifferenceUnit> ICompositeUnit<PowerUnit, LengthUnit, TemperatureDifferenceUnit>.CreateFrom(PowerUnit unit1, LengthUnit unit2, TemperatureDifferenceUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out PowerUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out TemperatureDifferenceUnit? unit3)
        {
            return TryGetComponents<PowerUnit, LengthUnit, TemperatureDifferenceUnit>(out unit1, out unit2, out unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<PowerUnit, LengthUnit>? unit1, [NotNullWhen(true)] out TemperatureDifferenceUnit? unit2)
        {
            if (TryGetComponents<PowerUnit, LengthUnit, TemperatureDifferenceUnit>(out var unit11, out var unit12, out unit2))
            {
                unit1 = (IntermediateComposedUnit<PowerUnit, LengthUnit>?)IntermediateComposedUnit<PowerUnit, LengthUnit>.CreateFrom(unit11, unit12)!;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            PowerUnit.IBasePowerUnits<CompositeThermalConductivityUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositeThermalConductivityUnitBuilder ElectricHorsepower => PowerUnit.ElectricHorsepower.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeThermalConductivityUnitBuilder Horsepower => PowerUnit.Horsepower.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeThermalConductivityUnitBuilder MetricHorsepower => PowerUnit.MetricHorsepower.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeThermalConductivityUnitBuilder Watt => PowerUnit.Watt.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixableThermalConductivityUnits<out TCompositeUnit> :
            PowerUnit.IPrefixableBasePowerUnits<CompositeThermalConductivityUnitBuilder>
        {
        }
    }
}
