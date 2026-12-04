using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositeRadianceUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.PowerUnit,
    Quantify.NET.Quantities.Units.SolidAngleUnit,
    Quantify.NET.Quantities.Units.SolidAngleUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.PowerUnit,
        Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
            Quantify.NET.Quantities.Units.PowerUnit,
            Quantify.NET.Quantities.Units.SolidAngleUnit,
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
                Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
                    Quantify.NET.Quantities.Units.PowerUnit,
                    Quantify.NET.Quantities.Units.SolidAngleUnit>,
                Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
                    Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
                        Quantify.NET.Quantities.Units.PowerUnit,
                        Quantify.NET.Quantities.Units.SolidAngleUnit>,
                    Quantify.NET.Quantities.Units.LengthUnit,
                    Quantify.NET.Quantities.Units.RadianceUnit>>>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Radiance is the radiant intensity per unit of projected area.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record RadianceUnit :
        ICompositeUnit<PowerUnit, SolidAngleUnit, LengthUnit>, PowerUnit.IStaticPowerUnits<CompositeRadianceUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositeRadianceUnitBuilder Watt { get; } = PowerUnit.Watt;

        /// <inheritdoc/>
        public static CompositeRadianceUnitBuilder ElectricHorsepower { get; } = PowerUnit.ElectricHorsepower;

        /// <inheritdoc/>
        public static CompositeRadianceUnitBuilder Horsepower { get; } = PowerUnit.Horsepower;

        /// <inheritdoc/>
        public static CompositeRadianceUnitBuilder MetricHorsepower { get; } = PowerUnit.MetricHorsepower;

        /// <inheritdoc />
        public static RadianceUnit SIBaseUnit { get; } = Watt.Per.Steradian.Per.Meter.Squared;

        /// <inheritdoc />
        public static RadianceUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, time: -3, other: -2);

        /// <summary>
        /// Creates a new radiance unit from the given power, solid angle and length units (length is interpreted as per length squared).
        /// </summary>
        public static RadianceUnit CreateFrom(PowerUnit power, SolidAngleUnit solidAngle, LengthUnit length)
        {
            return GetOrAddComposite(power, solidAngle, length, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}⁻¹·{component3.Abbreviation}⁻²";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).Per(component2).Per(component3, 2).Build(unitName => new RadianceUnit(
                        abr,
                        unitName,
                        component1.FactorToBase / (component2.FactorToBase * component3.FactorToBase * component3.FactorToBase),
                        false)));
            });
        }

        static ICompositeUnit<IntermediateComposedUnit<PowerUnit, SolidAngleUnit>, LengthUnit> ICompositeUnit<IntermediateComposedUnit<PowerUnit, SolidAngleUnit>, LengthUnit>.CreateFrom(
            IntermediateComposedUnit<PowerUnit, SolidAngleUnit> unit1,
            LengthUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        static ICompositeUnit<PowerUnit, SolidAngleUnit, LengthUnit> ICompositeUnit<PowerUnit, SolidAngleUnit, LengthUnit>.CreateFrom(PowerUnit unit1, SolidAngleUnit unit2, LengthUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out PowerUnit? unit1, [NotNullWhen(true)] out SolidAngleUnit? unit2, [NotNullWhen(true)] out LengthUnit? unit3)
        {
            return TryGetComponents<PowerUnit, SolidAngleUnit, LengthUnit>(out unit1, out unit2, out unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<PowerUnit, SolidAngleUnit>? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            if (TryGetComponents<PowerUnit, SolidAngleUnit, LengthUnit>(out var unit11, out var unit12, out unit2))
            {
                unit1 = (IntermediateComposedUnit<PowerUnit, SolidAngleUnit>?)IntermediateComposedUnit<PowerUnit, SolidAngleUnit>.CreateFrom(unit11, unit12)!;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            PowerUnit.IBasePowerUnits<CompositeRadianceUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositeRadianceUnitBuilder ElectricHorsepower => PowerUnit.ElectricHorsepower.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeRadianceUnitBuilder Horsepower => PowerUnit.Horsepower.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeRadianceUnitBuilder MetricHorsepower => PowerUnit.MetricHorsepower.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeRadianceUnitBuilder Watt => PowerUnit.Watt.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixableRadianceUnits<out TCompositeUnit> :
            PowerUnit.IPrefixableBasePowerUnits<CompositeRadianceUnitBuilder>
        {
        }
    }
}
