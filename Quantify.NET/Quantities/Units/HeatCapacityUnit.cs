using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;
using CompositeHeatCapacityUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.HeatUnit,
    Quantify.NET.Quantities.Units.TemperatureDifferenceUnit,
    Quantify.NET.Quantities.Units.TemperatureDifferenceUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.HeatUnit,
        Quantify.NET.Quantities.Units.HeatCapacityUnit>>;

using CompositeHeatCapacityUnitFromMassBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
   Quantify.NET.Quantities.Units.MassUnit,
   Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
       Quantify.NET.Quantities.Units.MassUnit,
       Quantify.NET.Quantities.Units.LengthUnit,
       Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
           Quantify.NET.Quantities.Units.MassUnit,
           Quantify.NET.Quantities.Units.LengthUnit,
           Quantify.NET.Quantities.Units.TimeUnit,
           Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
               Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
               Quantify.NET.Quantities.Units.MassUnit,
               Quantify.NET.Quantities.Units.LengthUnit>,
               Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
                   Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
                   Quantify.NET.Quantities.Units.MassUnit,
                   Quantify.NET.Quantities.Units.LengthUnit>,
               Quantify.NET.Quantities.Units.TimeUnit,
               Quantify.NET.Quantities.Units.TemperatureDifferenceUnit.CompositeUnitBuilder<
                   Quantify.NET.Quantities.Units.MassUnit,
                   Quantify.NET.Quantities.Units.LengthUnit,
                   Quantify.NET.Quantities.Units.TimeUnit,
                   Quantify.NET.Quantities.Units.HeatCapacityUnit>>>>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Heat capacity is the amount of heat energy required to raise the temperature of a substance by a certain amount.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record HeatCapacityUnit :
        ICompositeUnit<HeatUnit, TemperatureDifferenceUnit>, HeatUnit.IStaticHeatUnits<CompositeHeatCapacityUnitBuilder>,
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit, TemperatureDifferenceUnit>, MassUnit.IStaticMassUnits<CompositeHeatCapacityUnitFromMassBuilder>
    {
        /// <inheritdoc/>
        public static CompositeHeatCapacityUnitBuilder Btu { get; } = HeatUnit.Btu;

        /// <inheritdoc/>
        public static CompositeHeatCapacityUnitBuilder Calorie { get; } = HeatUnit.Calorie;

        /// <inheritdoc/>
        public static CompositeHeatCapacityUnitBuilder Joule { get; } = HeatUnit.Joule;

        /// <inheritdoc/>
        public static CompositeHeatCapacityUnitBuilder Erg { get; } = HeatUnit.Erg;

        /// <inheritdoc/>
        public static CompositeHeatCapacityUnitBuilder Foe { get; } = HeatUnit.Foe;

        /// <inheritdoc/>
        public static CompositeHeatCapacityUnitFromMassBuilder Gram { get; } = MassUnit.Gram;

        /// <inheritdoc/>
        public static CompositeHeatCapacityUnitFromMassBuilder Ton { get; } = MassUnit.Ton;

        /// <inheritdoc/>
        public static CompositeHeatCapacityUnitFromMassBuilder Pound { get; } = MassUnit.Pound;

        /// <inheritdoc/>
        public static CompositeHeatCapacityUnitFromMassBuilder Ounce { get; } = MassUnit.Ounce;

        /// <inheritdoc/>
        public static HeatCapacityUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Squared.Per.Second.Squared.Kelvin;

        /// <inheritdoc/>
        public static HeatCapacityUnit BaseUnit { get; } = Joule.Per.Kelvin;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 2, time: -2, temperature: -1);

        /// <summary>
        ///  Creates a new instance of the <see cref="HeatCapacityUnit"/> class from the specified heat and temperature units.
        /// </summary>
        /// <param name="heat"></param>
        /// <param name="temperature"></param>
        /// <returns></returns>
        public static HeatCapacityUnit CreateFrom(HeatUnit heat, TemperatureDifferenceUnit temperature)
        {
            return GetOrAddComposite(heat, temperature, static (heatUnit, temperatureUnit) =>
            {
                var abbreviation = $"{heatUnit.Abbreviation}·{temperatureUnit.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation,
                    (abr) => UnitName.Of(heatUnit).Per(temperatureUnit).Build(unitName => new HeatCapacityUnit(
                        abr,
                        unitName,
                        heatUnit.FactorToBase / temperatureUnit.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        ///  Creates a new instance of the <see cref="HeatCapacityUnit"/> class from the specified mass, length, time, and temperature units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <param name="temperature"></param>
        /// <returns></returns>
        public static HeatCapacityUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time, TemperatureDifferenceUnit temperature)
        {
            return GetOrAddComposite(mass, length, time, temperature, static (component1, component2, component3, component4) =>
            {
                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}²·{component3.Abbreviation}⁻²·{component4.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation,
                    (abr) => UnitName.Of(component1).And(component2, 2).Per(component3, 2).And(component4).Build(unitName => new HeatCapacityUnit(
                        abr,
                        unitName,
                        component1.FactorToBase * component2.FactorToBase * component2.FactorToBase / (component3.FactorToBase * component3.FactorToBase * component4.FactorToBase),
                        false)));
            });
        }

        static ICompositeUnit<HeatUnit, TemperatureDifferenceUnit> ICompositeUnit<HeatUnit, TemperatureDifferenceUnit>.CreateFrom(HeatUnit unit1, TemperatureDifferenceUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static ICompositeUnit<MassUnit, LengthUnit, TimeUnit, TemperatureDifferenceUnit> ICompositeUnit<MassUnit, LengthUnit, TimeUnit, TemperatureDifferenceUnit>.CreateFrom(MassUnit unit1, LengthUnit unit2, TimeUnit unit3, TemperatureDifferenceUnit unit4)
        {
            return CreateFrom(unit1, unit2, unit3, unit4);
        }

        static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>, TemperatureDifferenceUnit> ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>, TemperatureDifferenceUnit>.CreateFrom(IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit> unit1, TemperatureDifferenceUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit1.Unit3, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out HeatUnit? unit1, [NotNullWhen(true)] out TemperatureDifferenceUnit? unit2)
        {
            return TryGetComponents<HeatUnit, TemperatureDifferenceUnit>(out unit1, out unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3, [NotNullWhen(true)] out TemperatureDifferenceUnit? unit4)
        {
            return TryGetComponents<MassUnit, LengthUnit, TimeUnit, TemperatureDifferenceUnit>(out unit1, out unit2, out unit3, out unit4);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>? unit1, [NotNullWhen(true)] out TemperatureDifferenceUnit? unit2)
        {
            if (TryGetComponents<MassUnit, LengthUnit, TimeUnit, TemperatureDifferenceUnit>(out var unit1a, out var unit2a, out var unit3a, out unit2))
            {
                unit1 = new IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>(unit1a!, unit2a!, unit3a!);
                return true;
            }

            unit1 = null;
            return false;
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            HeatUnit.IBaseHeatUnits<CompositeHeatCapacityUnitBuilder>,
            MassUnit.IBaseMassUnits<CompositeHeatCapacityUnitFromMassBuilder>
        {
            /// <inheritdoc/>
            public CompositeHeatCapacityUnitFromMassBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeHeatCapacityUnitFromMassBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeHeatCapacityUnitFromMassBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeHeatCapacityUnitFromMassBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeHeatCapacityUnitBuilder Erg => HeatUnit.Erg.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeHeatCapacityUnitBuilder Foe => HeatUnit.Foe.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeHeatCapacityUnitBuilder Btu => HeatUnit.Btu.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeHeatCapacityUnitBuilder Calorie => HeatUnit.Calorie.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeHeatCapacityUnitBuilder Joule => HeatUnit.Joule.GetPrefixedUnit(_prefix);
        }


        partial interface IPrefixableHeatCapacityUnits<out TCompositeUnit> :
            HeatUnit.IPrefixableBaseHeatUnits<CompositeHeatCapacityUnitBuilder>,
            MassUnit.IPrefixableBaseMassUnits<CompositeHeatCapacityUnitFromMassBuilder>
        {
        }
    }
}
