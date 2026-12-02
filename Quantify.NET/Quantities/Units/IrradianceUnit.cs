using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositeIrradianceUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.PowerUnit,
    Quantify.NET.Quantities.Units.AreaUnit,
    Quantify.NET.Quantities.Units.AreaUnit.CompositeAreaBuilder<
        Quantify.NET.Quantities.Units.PowerUnit,
        Quantify.NET.Quantities.Units.IrradianceUnit>>;

using CompositeIrradianceUnitBuilderFromMass = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.MassUnit,
    Quantify.NET.Quantities.Units.TimeUnit,
    Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.Base.Composition.CubedUnitBuilder<
                Quantify.NET.Quantities.Units.MassUnit,
                Quantify.NET.Quantities.Units.TimeUnit,
                Quantify.NET.Quantities.Units.IrradianceUnit>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// In radiometry, irradiance is the radiant flux received by a surface per unit area.
    /// </summary>
    [GeneratedUnit]
    public partial record IrradianceUnit :
        ICompositeUnit<PowerUnit, AreaUnit>, PowerUnit.IStaticPowerUnits<CompositeIrradianceUnitBuilder>,
        ICompositeUnit<PowerUnit, LengthUnit>,
        ICompositeUnit<MassUnit, TimeUnit>, MassUnit.IStaticMassUnits<CompositeIrradianceUnitBuilderFromMass>

    {
        /// <inheritdoc/>
        public static CompositeIrradianceUnitBuilder Watt => PowerUnit.Watt;

        /// <inheritdoc/>
        public static CompositeIrradianceUnitBuilder ElectricHorsepower => PowerUnit.ElectricHorsepower;

        /// <inheritdoc/>
        public static CompositeIrradianceUnitBuilder Horsepower => PowerUnit.Horsepower;

        /// <inheritdoc/>
        public static CompositeIrradianceUnitBuilder MetricHorsepower => PowerUnit.MetricHorsepower;

        /// <inheritdoc/>
        public static CompositeIrradianceUnitBuilderFromMass Gram => MassUnit.Gram;

        /// <inheritdoc/>
        public static CompositeIrradianceUnitBuilderFromMass Ton => MassUnit.Ton;

        /// <inheritdoc/>
        public static CompositeIrradianceUnitBuilderFromMass Pound => MassUnit.Pound;

        /// <inheritdoc/>
        public static CompositeIrradianceUnitBuilderFromMass Ounce => MassUnit.Ounce;
        /// <inheritdoc/>
        public static IrradianceUnit SIBaseUnit { get; } = Kilo.Gram.Per.Second.Cubed;

        /// <inheritdoc/>
        public static IrradianceUnit BaseUnit { get; } = Watt.Per.Meter.Squared;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(mass: 1, time: -3);

        /// <summary>
        /// Create a new IrradianceUnit from a PowerUnit and a LengthUnit.
        /// </summary>
        /// <param name="power"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static IrradianceUnit CreateFrom(PowerUnit power, LengthUnit length)
        {
            return GetOrAddComposite(power, length, static (powerUnit, lengthUnit) =>
            {
                var abbreviation = $"{powerUnit.Abbreviation}.{lengthUnit.Abbreviation}⁻²";
                return GetOrAdd(abbreviation,
                    (abr) =>
                    {
                        if (powerUnit.FactorToBase == 0)
                        {
                            return UnitName.Of(powerUnit).Per(lengthUnit, 2).Build(unitName => new IrradianceUnit(
                            abr,
                            unitName,
                            v => powerUnit.Convert((v * (lengthUnit.FactorToBase * lengthUnit.FactorToBase)), PowerUnit.SIBaseUnit),
                            v => PowerUnit.SIBaseUnit.Convert(v, powerUnit) / (lengthUnit.FactorToBase * lengthUnit.FactorToBase)));
                        }

                        return UnitName.Of(powerUnit).Per(lengthUnit, 2).Build(unitName => new IrradianceUnit(
                            abr,
                            unitName,
                            powerUnit.FactorToBase / (lengthUnit.FactorToBase * lengthUnit.FactorToBase),
                            false));
                    });
            });
        }

        /// <summary>
        /// Create a new IrradianceUnit from a PowerUnit and an AreaUnit.
        /// </summary>
        /// <param name="power"></param>
        /// <param name="area"></param>
        /// <returns></returns>
        public static IrradianceUnit CreateFrom(PowerUnit power, AreaUnit area)
        {
            return GetOrAddComposite(power, area, static (powerUnit, areaUnit) =>
            {
                if (areaUnit.TryGetLengthComponent(out var length))
                {
                    return CreateFrom(powerUnit, length);
                }

                var abbreviation = $"{powerUnit.Abbreviation}.{areaUnit.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation,
                    (abr) =>
                    {
                        if (powerUnit.FactorToBase == 0)
                        {
                            return UnitName.Of(powerUnit).Per(areaUnit).Build(unitName => new IrradianceUnit(
                            abr,
                            unitName,
                            v => powerUnit.Convert((v * areaUnit.FactorToBase), PowerUnit.SIBaseUnit),
                            v => PowerUnit.SIBaseUnit.Convert(v, powerUnit) / areaUnit.FactorToBase));
                        }

                        return UnitName.Of(powerUnit).Per(areaUnit).Build(unitName => new IrradianceUnit(
                        abr,
                        unitName,
                        powerUnit.FactorToBase / areaUnit.FactorToBase,
                        false));
                    });
            });
        }

        /// <summary>
        /// Create a new IrradianceUnit from a MassUnit and a TimeUnit.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static IrradianceUnit CreateFrom(MassUnit mass, TimeUnit time)
        {
            return GetOrAddComposite(mass, time, static (massUnit, timeUnit) =>
            {
                var abbreviation = $"{massUnit.Abbreviation}.{timeUnit.Abbreviation}⁻³";
                return GetOrAdd(abbreviation,
                    (abr) =>
                    UnitName.Of(massUnit).Per(timeUnit, 3).Build(unitName => new IrradianceUnit(
                        abr,
                        unitName,
                        massUnit.FactorToBase / (timeUnit.FactorToBase * timeUnit.FactorToBase * timeUnit.FactorToBase),
                        false)));
            });
        }

        static ICompositeUnit<PowerUnit, AreaUnit> ICompositeUnit<PowerUnit, AreaUnit>.CreateFrom(PowerUnit unit1, AreaUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static ICompositeUnit<PowerUnit, LengthUnit> ICompositeUnit<PowerUnit, LengthUnit>.CreateFrom(PowerUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static ICompositeUnit<MassUnit, TimeUnit> ICompositeUnit<MassUnit, TimeUnit>.CreateFrom(MassUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out PowerUnit? unit1, [NotNullWhen(true)] out AreaUnit? unit2)
        {
            return TryGetComponents<PowerUnit, AreaUnit>(out unit1, out unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out PowerUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<PowerUnit, LengthUnit>(out unit1, out unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<MassUnit, TimeUnit>(out unit1, out unit2);
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            PowerUnit.IBasePowerUnits<CompositeIrradianceUnitBuilder>,
            MassUnit.IBaseMassUnits<CompositeIrradianceUnitBuilderFromMass>
        {

            /// <inheritdoc/>
            public CompositeIrradianceUnitBuilder ElectricHorsepower => PowerUnit.ElectricHorsepower.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeIrradianceUnitBuilder Horsepower => PowerUnit.Horsepower.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeIrradianceUnitBuilder MetricHorsepower => PowerUnit.MetricHorsepower.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeIrradianceUnitBuilder Watt => PowerUnit.Watt.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeIrradianceUnitBuilderFromMass Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeIrradianceUnitBuilderFromMass Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeIrradianceUnitBuilderFromMass Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeIrradianceUnitBuilderFromMass Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixableIrradianceUnits<out TCompositeUnit> :
            PowerUnit.IPrefixableBasePowerUnits<CompositeIrradianceUnitBuilder>,
            MassUnit.IPrefixableBaseMassUnits<CompositeIrradianceUnitBuilderFromMass>
        {

        }

    }
}
