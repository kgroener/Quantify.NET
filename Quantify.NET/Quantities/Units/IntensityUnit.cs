using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositeIntensityUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.PowerUnit,
    Quantify.NET.Quantities.Units.AreaUnit,
    Quantify.NET.Quantities.Units.AreaUnit.CompositeAreaBuilder<
        Quantify.NET.Quantities.Units.PowerUnit,
        Quantify.NET.Quantities.Units.IntensityUnit>>;

using CompositeIntensityUnitBuilderFromMass = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.MassUnit,
    Quantify.NET.Quantities.Units.TimeUnit,
    Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.Base.Composition.CubedUnitBuilder<
                Quantify.NET.Quantities.Units.MassUnit,
                Quantify.NET.Quantities.Units.TimeUnit,
                Quantify.NET.Quantities.Units.IntensityUnit>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// In physics and many other areas of science and engineering the intensity or flux of radiant energy is the power transferred per unit area, where the area is measured on the plane perpendicular to the direction of propagation of the energy.
    /// </summary>
    [GeneratedUnit]
    public partial record IntensityUnit :
        ICompositeUnit<PowerUnit, AreaUnit>, PowerUnit.IStaticPowerUnits<CompositeIntensityUnitBuilder>,
        ICompositeUnit<PowerUnit, LengthUnit>,
        ICompositeUnit<MassUnit, TimeUnit>, MassUnit.IStaticMassUnits<CompositeIntensityUnitBuilderFromMass>

    {
        /// <inheritdoc/>
        public static CompositeIntensityUnitBuilder Watt => PowerUnit.Watt;

        /// <inheritdoc/>
        public static CompositeIntensityUnitBuilder ElectricHorsepower => PowerUnit.ElectricHorsepower;

        /// <inheritdoc/>
        public static CompositeIntensityUnitBuilder Horsepower => PowerUnit.Horsepower;

        /// <inheritdoc/>
        public static CompositeIntensityUnitBuilder MetricHorsepower => PowerUnit.MetricHorsepower;

        /// <inheritdoc/>
        public static CompositeIntensityUnitBuilderFromMass Gram => MassUnit.Gram;

        /// <inheritdoc/>
        public static CompositeIntensityUnitBuilderFromMass Ton => MassUnit.Ton;

        /// <inheritdoc/>
        public static CompositeIntensityUnitBuilderFromMass Pound => MassUnit.Pound;

        /// <inheritdoc/>
        public static CompositeIntensityUnitBuilderFromMass Ounce => MassUnit.Ounce;
        /// <inheritdoc/>
        public static IntensityUnit SIBaseUnit { get; } = Kilo.Gram.Per.Second.Cubed;

        /// <inheritdoc/>
        public static IntensityUnit BaseUnit { get; } = Watt.Per.Meter.Squared;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(mass: 1, time: -3);

        /// <summary>
        /// Create a new IntensityUnit from a PowerUnit and a LengthUnit.
        /// </summary>
        /// <param name="power"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static IntensityUnit CreateFrom(PowerUnit power, LengthUnit length)
        {
            var abbreviation = $"{power.Abbreviation}.{length.Abbreviation}⁻²";
            return GetOrAdd(abbreviation,
                (abr) =>
                {
                    if (power.FactorToBase == 0)
                    {
                        return new IntensityUnit(
                        abr,
                        $"{power.Name} per {length.Name}",
                        v => power.Convert((v * (length.FactorToBase * length.FactorToBase)), PowerUnit.SIBaseUnit),
                        v => PowerUnit.SIBaseUnit.Convert(v, power) / (length.FactorToBase * length.FactorToBase));
                    }

                    return new IntensityUnit(
                        abr,
                        $"{power.Name} per {length.Name} squared",
                        power.FactorToBase / (length.FactorToBase * length.FactorToBase),
                        false);
                });
        }

        /// <summary>
        /// Create a new IntensityUnit from a PowerUnit and an AreaUnit.
        /// </summary>
        /// <param name="power"></param>
        /// <param name="area"></param>
        /// <returns></returns>
        public static IntensityUnit CreateFrom(PowerUnit power, AreaUnit area)
        {
            if (area.TryGetLengthComponent(out var length))
            {
                return CreateFrom(power, length);
            }

            var abbreviation = $"{power.Abbreviation}.{area.Abbreviation}⁻¹";
            return GetOrAdd(abbreviation,
                (abr) =>
                {
                    if (power.FactorToBase == 0)
                    {
                        return new IntensityUnit(
                        abr,
                        $"{power.Name} per {area.Name}",
                        v => power.Convert((v * area.FactorToBase), PowerUnit.SIBaseUnit),
                        v => PowerUnit.SIBaseUnit.Convert(v, power) / area.FactorToBase);
                    }

                    return new IntensityUnit(
                    abr,
                    $"{power.Name} per {area.Name}",
                    power.FactorToBase / area.FactorToBase,
                    false);
                });
        }

        /// <summary>
        /// Create a new IntensityUnit from a MassUnit and a TimeUnit.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static IntensityUnit CreateFrom(MassUnit mass, TimeUnit time)
        {
            var abbreviation = $"{mass.Abbreviation}.{time.Abbreviation}⁻³";
            return GetOrAdd(abbreviation,
                (abr) =>
                new IntensityUnit(
                    abr,
                    $"{mass.Name} per {time.Name} cubed",
                    mass.FactorToBase / (time.FactorToBase * time.FactorToBase * time.FactorToBase),
                    false));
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
            PowerUnit.IBasePowerUnits<CompositeIntensityUnitBuilder>,
            MassUnit.IBaseMassUnits<CompositeIntensityUnitBuilderFromMass>
        {

            /// <inheritdoc/>
            public CompositeIntensityUnitBuilder ElectricHorsepower => PowerUnit.ElectricHorsepower.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeIntensityUnitBuilder Horsepower => PowerUnit.Horsepower.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeIntensityUnitBuilder MetricHorsepower => PowerUnit.MetricHorsepower.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeIntensityUnitBuilder Watt => PowerUnit.Watt.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeIntensityUnitBuilderFromMass Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeIntensityUnitBuilderFromMass Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeIntensityUnitBuilderFromMass Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeIntensityUnitBuilderFromMass Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixableIntensityUnits<out TCompositeUnit> :
            PowerUnit.IPrefixableBasePowerUnits<CompositeIntensityUnitBuilder>,
            MassUnit.IPrefixableBaseMassUnits<CompositeIntensityUnitBuilderFromMass>
        {

        }

    }
}
