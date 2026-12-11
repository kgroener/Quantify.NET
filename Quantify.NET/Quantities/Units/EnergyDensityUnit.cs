using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;
using CompositeEnergyDensityUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.EnergyUnit,
    Quantify.NET.Quantities.Units.VolumeUnit,
    Quantify.NET.Quantities.Units.VolumeUnit.CompositeVolumeBuilder<
        Quantify.NET.Quantities.Units.EnergyUnit,
        Quantify.NET.Quantities.Units.EnergyDensityUnit>>;

using CompositeEnergyDensityUnitFromMassBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.MassUnit,
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
            Quantify.NET.Quantities.Units.MassUnit,
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
                Quantify.NET.Quantities.Units.MassUnit,
                Quantify.NET.Quantities.Units.LengthUnit,
                Quantify.NET.Quantities.Units.TimeUnit,
                Quantify.NET.Quantities.Units.EnergyDensityUnit>>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Energy density is the amount of energy stored in a given system or region of space per unit volume.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record EnergyDensityUnit :
        ICompositeUnit<EnergyUnit, VolumeUnit>, EnergyUnit.IStaticEnergyUnits<CompositeEnergyDensityUnitBuilder>,
        ICompositeUnit<EnergyUnit, LengthUnit>,
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit>, MassUnit.IStaticMassUnits<CompositeEnergyDensityUnitFromMassBuilder>
    {
        /// <inheritdoc/>
        public static CompositeEnergyDensityUnitBuilder Btu { get; } = EnergyUnit.Btu;

        /// <inheritdoc/>
        public static CompositeEnergyDensityUnitBuilder Calorie { get; } = EnergyUnit.Calorie;
        /// <inheritdoc/>
        public static CompositeEnergyDensityUnitBuilder WattHour { get; } = EnergyUnit.WattHour;

        /// <inheritdoc/>
        public static CompositeEnergyDensityUnitBuilder ElectronVolt { get; } = EnergyUnit.ElectronVolt;

        /// <inheritdoc/>
        public static CompositeEnergyDensityUnitBuilder Joule { get; } = EnergyUnit.Joule;

        /// <inheritdoc/>
        public static CompositeEnergyDensityUnitBuilder Erg { get; } = EnergyUnit.Erg;

        /// <inheritdoc/>
        public static CompositeEnergyDensityUnitBuilder Foe { get; } = EnergyUnit.Foe;

        /// <inheritdoc/>
        public static CompositeEnergyDensityUnitBuilder FootPound { get; } = EnergyUnit.FootPound;

        /// <inheritdoc/>
        public static CompositeEnergyDensityUnitFromMassBuilder Gram { get; } = MassUnit.Gram;

        /// <inheritdoc/>
        public static CompositeEnergyDensityUnitFromMassBuilder Ton { get; } = MassUnit.Ton;

        /// <inheritdoc/>
        public static CompositeEnergyDensityUnitFromMassBuilder Pound { get; } = MassUnit.Pound;

        /// <inheritdoc/>
        public static CompositeEnergyDensityUnitFromMassBuilder Ounce { get; } = MassUnit.Ounce;

        /// <inheritdoc/>
        public static EnergyDensityUnit SIBaseUnit { get; } = Kilo.Gram.Per.Meter.Second.Squared;

        /// <inheritdoc/>
        public static EnergyDensityUnit BaseUnit { get; } = Joule.Per.Meter.Cubed;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new Dimensions(mass: 1, length: -1, time: -2);

        /// <summary>
        /// Creates a new instance of <see cref="EnergyDensityUnit"/> from the given energy and length units.
        /// </summary>
        /// <param name="energy"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static EnergyDensityUnit CreateFrom(EnergyUnit energy, LengthUnit length)
        {
            return GetOrAddComposite(energy, length, static (energyUnit, lengthUnit) =>
            {
                var abbreviation = $"{energyUnit.Abbreviation}·{lengthUnit.Abbreviation}⁻³";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(energyUnit).Per(lengthUnit, 3).Build(unitName => new EnergyDensityUnit(
                        abr,
                        unitName,
                        energyUnit.FactorToBase / (lengthUnit.FactorToBase * lengthUnit.FactorToBase * lengthUnit.FactorToBase),
                        false)));
            });
        }

        /// <summary>
        /// Creates a new instance of <see cref="EnergyDensityUnit"/> from the given energy and volume units.
        /// </summary>
        /// <param name="energy"></param>
        /// <param name="volume"></param>
        /// <returns></returns>
        public static EnergyDensityUnit CreateFrom(EnergyUnit energy, VolumeUnit volume)
        {
            return GetOrAddComposite(energy, volume, static (energyUnit, volumeUnit) =>
            {
                if (volumeUnit.TryGetLengthComponent(out var length))
                {
                    return CreateFrom(energyUnit, length);
                }

                var abbreviation = $"{energyUnit.Abbreviation}·{volumeUnit.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(energyUnit).Per(volumeUnit).Build(unitName => new EnergyDensityUnit(
                        abr,
                        unitName,
                        energyUnit.FactorToBase / volumeUnit.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        /// Creates a new instance of <see cref="EnergyDensityUnit"/> from the given mass, length, and time units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static EnergyDensityUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(mass, length, time, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}⁻¹·{component3.Abbreviation}⁻²";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).Per(component2).And(component3, 2).Build(unitName => new EnergyDensityUnit(
                        abr,
                        unitName,
                        component1.FactorToBase / (component2.FactorToBase * component3.FactorToBase * component3.FactorToBase),
                        false)));
            });
        }

        static ICompositeUnit<EnergyUnit, VolumeUnit> ICompositeUnit<EnergyUnit, VolumeUnit>.CreateFrom(EnergyUnit unit1, VolumeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static ICompositeUnit<EnergyUnit, LengthUnit> ICompositeUnit<EnergyUnit, LengthUnit>.CreateFrom(EnergyUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static ICompositeUnit<MassUnit, LengthUnit, TimeUnit> ICompositeUnit<MassUnit, LengthUnit, TimeUnit>.CreateFrom(MassUnit unit1, LengthUnit unit2, TimeUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit> ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit>.CreateFrom(IntermediateComposedUnit<MassUnit, LengthUnit> unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out EnergyUnit? unit1, [NotNullWhen(true)] out VolumeUnit? unit2)
        {
            return TryGetComponents<EnergyUnit, VolumeUnit>(out unit1, out unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out EnergyUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<EnergyUnit, LengthUnit>(out unit1, out unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3)
        {
            return TryGetComponents<MassUnit, LengthUnit, TimeUnit>(out unit1, out unit2, out unit3);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, LengthUnit>? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            if (TryGetComponents<MassUnit, LengthUnit, TimeUnit>(out var unit11, out var unit12, out unit2))
            {
                unit1 = new IntermediateComposedUnit<MassUnit, LengthUnit>(unit11, unit12);
                return true;
            }

            unit1 = null;

            return false;
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            EnergyUnit.IBaseEnergyUnits<CompositeEnergyDensityUnitBuilder>,
            MassUnit.IBaseMassUnits<CompositeEnergyDensityUnitFromMassBuilder>
        {
            /// <inheritdoc/>
            public CompositeEnergyDensityUnitBuilder Erg => EnergyUnit.Erg.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEnergyDensityUnitBuilder Foe => EnergyUnit.Foe.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEnergyDensityUnitBuilder FootPound => EnergyUnit.FootPound.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEnergyDensityUnitBuilder Btu => EnergyUnit.Btu.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEnergyDensityUnitBuilder Calorie => EnergyUnit.Calorie.GetPrefixedUnit(_prefix);
            /// <inheritdoc/>
            public CompositeEnergyDensityUnitBuilder WattHour => EnergyUnit.WattHour.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEnergyDensityUnitBuilder ElectronVolt => EnergyUnit.ElectronVolt.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEnergyDensityUnitBuilder Joule => EnergyUnit.Joule.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEnergyDensityUnitFromMassBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEnergyDensityUnitFromMassBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEnergyDensityUnitFromMassBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeEnergyDensityUnitFromMassBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);
        }


        partial interface IPrefixableEnergyDensityUnits<out TCompositeUnit> :
            EnergyUnit.IPrefixableBaseEnergyUnits<CompositeEnergyDensityUnitBuilder>,
            MassUnit.IPrefixableBaseMassUnits<CompositeEnergyDensityUnitFromMassBuilder>
        {
        }
    }
}
