using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using static Quantify.NET.Quantities.Units.ForceUnit;
using static Quantify.NET.Quantities.Units.MassUnit;
using static Quantify.NET.Quantities.Units.PowerUnit;

using CompositeEnergyUnitFromForceUnitBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.ForceUnit,
    Quantify.NET.Quantities.Units.EnergyUnit>;

using CompositeEnergyUnitBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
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
                Quantify.NET.Quantities.Units.EnergyUnit>>>>>;

using CompositeEnergyUnitBuilderFromPower = Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.PowerUnit,
        Quantify.NET.Quantities.Units.EnergyUnit>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    ///    Energy is the capacity to do work, where work is the action of a force through a distance.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record EnergyUnit :
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit>, IStaticMassUnits<CompositeEnergyUnitBuilder>,
        // (Power, Time) is declared before (Force, Length): composite parsing tries compositions in declaration order,
        // so ambiguous abbreviations such as hp·h and hp·m resolve to horsepower hour/minute instead of hectopond hand/meter.
        ICompositeUnit<PowerUnit, TimeUnit>, IStaticPowerUnits<CompositeEnergyUnitBuilderFromPower>,
        ICompositeUnit<ForceUnit, LengthUnit>, IStaticForceUnits<CompositeEnergyUnitFromForceUnitBuilder>
    {
        /// <inheritdoc />
        public static CompositeEnergyUnitBuilder Gram { get; } = MassUnit.Gram;
        /// <inheritdoc />
        public static CompositeEnergyUnitBuilder Ounce { get; } = MassUnit.Ounce;
        /// <inheritdoc />
        public static CompositeEnergyUnitBuilder Pound { get; } = MassUnit.Pound;
        /// <inheritdoc />
        public static CompositeEnergyUnitBuilder Ton { get; } = MassUnit.Ton;
        /// <inheritdoc />
        public static CompositeEnergyUnitFromForceUnitBuilder Dyne { get; } = ForceUnit.Dyne;
        /// <inheritdoc />
        public static CompositeEnergyUnitFromForceUnitBuilder GramForce { get; } = ForceUnit.GramForce;
        /// <inheritdoc />
        public static CompositeEnergyUnitFromForceUnitBuilder Kip { get; } = ForceUnit.Kip;
        /// <inheritdoc />
        public static CompositeEnergyUnitFromForceUnitBuilder Newton { get; } = ForceUnit.Newton;
        /// <inheritdoc />
        public static CompositeEnergyUnitFromForceUnitBuilder Pond { get; } = ForceUnit.Pond;
        /// <inheritdoc />
        public static CompositeEnergyUnitFromForceUnitBuilder Poundal { get; } = ForceUnit.Poundal;
        /// <inheritdoc />
        public static CompositeEnergyUnitFromForceUnitBuilder PoundForce { get; } = ForceUnit.PoundForce;
        /// <inheritdoc />
        public static CompositeEnergyUnitFromForceUnitBuilder Sthène { get; } = ForceUnit.Sthène;
        /// <inheritdoc />
        public static CompositeEnergyUnitFromForceUnitBuilder TonForce { get; } = ForceUnit.TonForce;

        // Expression-bodied to avoid a circular static initialization with PowerUnit, which references EnergyUnit in its own builders
        /// <inheritdoc />
        public static CompositeEnergyUnitBuilderFromPower Watt => PowerUnit.Watt;

        /// <inheritdoc />
        public static CompositeEnergyUnitBuilderFromPower ElectricHorsepower => PowerUnit.ElectricHorsepower;

        /// <inheritdoc />
        public static CompositeEnergyUnitBuilderFromPower Horsepower => PowerUnit.Horsepower;

        /// <inheritdoc />
        public static CompositeEnergyUnitBuilderFromPower MetricHorsepower => PowerUnit.MetricHorsepower;

        /// <summary>
        ///    The British thermal unit (Btu) is a traditional unit of heat energy equal to about 1055.05585 joules.
        /// </summary>
        [UnitAlias("BTU")]
        [Prefixable]
        public static EnergyUnit Btu { get; } = new("Btu", "British thermal unit", new Rational128(21101117, 20000), true);

        /// <summary>
        /// The watt-hour (Wh) is a unit of energy equal to the energy transferred or expended when one watt of power is applied for one hour. It is equivalent to 3600 joules.
        /// </summary>
        [Prefixable]
        public static EnergyUnit WattHour { get; } = new("Wh", "watt-hour", new Rational128(3600, 1), true);

        /// <summary>
        ///   The calorie is a unit of energy, equal to approximately 4.184 joules.
        /// </summary>
        [Prefixable]
        public static EnergyUnit Calorie { get; } = new("cal", "calorie", new Rational128(523, 125), true);

        /// <summary>
        ///   The electronvolt (eV) is a unit of energy, equal to approximately 1.602176634 × 10^-19 joules.
        /// </summary>
        [Prefixable]
        public static EnergyUnit ElectronVolt { get; } = new("eV", "electronvolt", 1.602176634e-19m, true);

        /// <summary>
        ///  The erg is a unit of energy, equal to 10^-7 joules.
        /// </summary>
        public static EnergyUnit Erg { get; } = new("erg", "erg", new Rational128(1, 10000000), false);

        /// <summary>
        ///     Foe is an acronym of 'Fifty-one-ergs', also called a 'Bethe (B)', and is used to express the large amount of energy
        ///     released by a supernova.
        /// </summary>
        [UnitAlias("B", "bethe")]
        public static EnergyUnit Foe { get; } = new("foe", "foe", 1E-44, false);

        /// <summary>
        ///   The foot-pound is a unit of energy, equal to 1.3558179483314004 joules.
        /// </summary>
        public static EnergyUnit FootPound { get; } = new("ft·lbf", "foot-pound", new Rational128(3389544870828501, 2500000000000000), false);

        /// <summary>
        ///  The joule is the SI unit of energy, where 1 joule is equal to the energy transferred to an object when a force of 1 newton acts on that object in the direction of the force's motion through a distance of 1 metre.
        /// </summary>
        [Prefixable]
        public static EnergyUnit Joule { get; } = new("J", "joule", 1, true);

        /// <inheritdoc />
        public static EnergyUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Squared.Per.Second.Squared;
        /// <inheritdoc />
        public static EnergyUnit BaseUnit { get; } = Joule;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 2, time: -2);

        static ICompositeUnit<ForceUnit, LengthUnit> ICompositeUnit<ForceUnit, LengthUnit>.CreateFrom(ForceUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out ForceUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<ForceUnit, LengthUnit>(out unit1, out unit2);
        }

        static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit> ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit>.CreateFrom(
            IntermediateComposedUnit<MassUnit, LengthUnit> unit1,
            TimeUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, LengthUnit>? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            if (TryGetComponents<MassUnit, LengthUnit, TimeUnit>(out var unit11, out var unit12, out unit2))
            {
                unit1 = (IntermediateComposedUnit<MassUnit, LengthUnit>?)IntermediateComposedUnit<MassUnit, LengthUnit>.CreateFrom(unit11, unit12)!;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        static ICompositeUnit<MassUnit, LengthUnit, TimeUnit> ICompositeUnit<MassUnit, LengthUnit, TimeUnit>.CreateFrom(MassUnit unit1, LengthUnit unit2, TimeUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3)
        {
            return TryGetComponents<MassUnit, LengthUnit, TimeUnit>(out unit1, out unit2, out unit3);
        }



        /// <summary>
        /// Creates a new instance of <see cref="EnergyUnit"/> from the given mass, length and time units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static EnergyUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(mass, length, time, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}²·{component3.Abbreviation}⁻²";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).And(component2, 2).Per(component3, 2).Build(unitName => new EnergyUnit(
                        abr,
                        unitName,
                        component1.FactorToBase * component2.FactorToBase * component2.FactorToBase / (component3.FactorToBase * component3.FactorToBase),
                        false)));
            });
        }

        /// <summary>
        /// Creates a new instance of <see cref="EnergyUnit"/> from the given force and length units.
        /// </summary>
        /// <param name="force"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static EnergyUnit CreateFrom(ForceUnit force, LengthUnit length)
        {
            return GetOrAddComposite(force, length, static (forceUnit, lengthUnit) =>
            {
                var abbreviation = $"{forceUnit.Abbreviation}·{lengthUnit.Abbreviation}";
                var factor = forceUnit.FactorToBase * lengthUnit.FactorToBase;

                // Can share its abbreviation with a power-time unit, e.g. hp·h is both hectopond hand and horsepower hour
                return GetOrAdd(
                    abbreviation,
                    factor,
                    abr => UnitName.Of(forceUnit).And(lengthUnit).Build(unitName => new EnergyUnit(
                        abr,
                        unitName,
                        factor,
                        false)));
            });
        }

        /// <summary>
        /// Creates a new instance of <see cref="EnergyUnit"/> from the given power and time units.
        /// </summary>
        /// <param name="power"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static EnergyUnit CreateFrom(PowerUnit power, TimeUnit time)
        {
            return GetOrAddComposite(power, time, static (powerUnit, timeUnit) =>
            {
                var abbreviation = $"{powerUnit.Abbreviation}·{timeUnit.Abbreviation}";
                var factor = powerUnit.FactorToBase * timeUnit.FactorToBase;

                // Can share its abbreviation with a force-length unit, e.g. hp·h is both horsepower hour and hectopond hand
                return GetOrAdd(
                    abbreviation,
                    factor,
                    abr => UnitName.Of(powerUnit).And(timeUnit).Build(unitName => new EnergyUnit(
                        abr,
                        unitName,
                        factor,
                        false)));
            });
        }

        /// <inheritdoc />
        static ICompositeUnit<PowerUnit, TimeUnit> ICompositeUnit<PowerUnit, TimeUnit>.CreateFrom(PowerUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out PowerUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<PowerUnit, TimeUnit>(out unit1, out unit2);
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            IBaseForceUnits<CompositeEnergyUnitFromForceUnitBuilder>,
            IMassUnits<CompositeEnergyUnitBuilder>,
            IBasePowerUnits<CompositeEnergyUnitBuilderFromPower>
        {
            /// <inheritdoc />
            public CompositeEnergyUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeEnergyUnitBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeEnergyUnitBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeEnergyUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeEnergyUnitFromForceUnitBuilder Kip => ForceUnit.Kip.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeEnergyUnitFromForceUnitBuilder Poundal => ForceUnit.Poundal.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeEnergyUnitFromForceUnitBuilder PoundForce => ForceUnit.PoundForce.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeEnergyUnitFromForceUnitBuilder Dyne => ForceUnit.Dyne.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeEnergyUnitFromForceUnitBuilder GramForce => ForceUnit.GramForce.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeEnergyUnitFromForceUnitBuilder Newton => ForceUnit.Newton.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeEnergyUnitFromForceUnitBuilder Pond => ForceUnit.Pond.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeEnergyUnitFromForceUnitBuilder Sthène => ForceUnit.Sthène.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeEnergyUnitFromForceUnitBuilder TonForce => ForceUnit.TonForce.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeEnergyUnitBuilderFromPower ElectricHorsepower => PowerUnit.ElectricHorsepower.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeEnergyUnitBuilderFromPower Horsepower => PowerUnit.Horsepower.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeEnergyUnitBuilderFromPower MetricHorsepower => PowerUnit.MetricHorsepower.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeEnergyUnitBuilderFromPower Watt => PowerUnit.Watt.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableEnergyUnits<out TCompositeUnit> :
            IPrefixableBaseMassUnits<CompositeEnergyUnitBuilder>,
            IPrefixableBaseForceUnits<CompositeEnergyUnitFromForceUnitBuilder>,
            IPrefixableBasePowerUnits<CompositeEnergyUnitBuilderFromPower>
        {


        }
    }
}