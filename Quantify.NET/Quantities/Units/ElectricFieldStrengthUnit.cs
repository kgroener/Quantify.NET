using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositeElectricFieldStrengthUnitFromMassUnitBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.MassUnit,
    Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.TimeUnit,
        Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
            Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
            Quantify.NET.Quantities.Units.MassUnit,
            Quantify.NET.Quantities.Units.LengthUnit>,
            Quantify.NET.Quantities.Units.Base.Composition.CubedUnitBuilder<
            Quantify.NET.Quantities.Units.MassUnit,
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.TimeUnit,
            Quantify.NET.Quantities.Units.ElectricCurrentUnit.CompositeUnitBuilder<
                Quantify.NET.Quantities.Units.MassUnit,
                Quantify.NET.Quantities.Units.LengthUnit,
                Quantify.NET.Quantities.Units.TimeUnit,
                Quantify.NET.Quantities.Units.ElectricFieldStrengthUnit>>>>>;

using CompositeElectricFieldStrengthUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.ElectricPotentialDifferenceUnit,
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.ElectricPotentialDifferenceUnit,
        Quantify.NET.Quantities.Units.ElectricFieldStrengthUnit>>;

using CompositeElectricFieldStrengthFromForceUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.ForceUnit,
    Quantify.NET.Quantities.Units.ElectricChargeUnit,
    Quantify.NET.Quantities.Units.ElectricChargeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.ForceUnit,
        Quantify.NET.Quantities.Units.ElectricFieldStrengthUnit>>;

using Quantify.NET.Quantities.Units.Base;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// The electric field strength is a measure of the electric force per unit charge.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record ElectricFieldStrengthUnit :
        ICompositeUnit<ElectricPotentialDifferenceUnit, LengthUnit>, ElectricPotentialDifferenceUnit.IStaticElectricPotentialDifferenceUnits<CompositeElectricFieldStrengthUnitBuilder>,
        ICompositeUnit<ForceUnit, ElectricChargeUnit>, ForceUnit.IStaticForceUnits<CompositeElectricFieldStrengthFromForceUnitBuilder>,
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit>, MassUnit.IStaticMassUnits<CompositeElectricFieldStrengthUnitFromMassUnitBuilder>

    {

        /// <inheritdoc />
        public static CompositeElectricFieldStrengthUnitBuilder Volt { get; } = ElectricPotentialDifferenceUnit.Volt;

        /// <inheritdoc />
        public static CompositeElectricFieldStrengthUnitBuilder Statvolt { get; } = ElectricPotentialDifferenceUnit.Statvolt;

        /// <inheritdoc />
        public static CompositeElectricFieldStrengthUnitFromMassUnitBuilder Gram { get; } = MassUnit.Gram;

        /// <inheritdoc />
        public static CompositeElectricFieldStrengthUnitFromMassUnitBuilder Ton { get; } = MassUnit.Ton;

        /// <inheritdoc />
        public static CompositeElectricFieldStrengthUnitFromMassUnitBuilder Pound { get; } = MassUnit.Pound;

        /// <inheritdoc />
        public static CompositeElectricFieldStrengthUnitFromMassUnitBuilder Ounce { get; } = MassUnit.Ounce;

        /// <inheritdoc />
        public static CompositeElectricFieldStrengthFromForceUnitBuilder Dyne { get; } = ForceUnit.Dyne;

        /// <inheritdoc />
        public static CompositeElectricFieldStrengthFromForceUnitBuilder GramForce { get; } = ForceUnit.GramForce;

        /// <inheritdoc />
        public static CompositeElectricFieldStrengthFromForceUnitBuilder Newton { get; } = ForceUnit.Newton;

        /// <inheritdoc />
        public static CompositeElectricFieldStrengthFromForceUnitBuilder Pond { get; } = ForceUnit.Pond;

        /// <inheritdoc />
        public static CompositeElectricFieldStrengthFromForceUnitBuilder Sthène { get; } = ForceUnit.Sthène;

        /// <inheritdoc />
        public static CompositeElectricFieldStrengthFromForceUnitBuilder TonForce { get; } = ForceUnit.TonForce;

        /// <inheritdoc />
        public static CompositeElectricFieldStrengthFromForceUnitBuilder Kip { get; } = ForceUnit.Kip;

        /// <inheritdoc />
        public static CompositeElectricFieldStrengthFromForceUnitBuilder Poundal { get; } = ForceUnit.Poundal;

        /// <inheritdoc />
        public static CompositeElectricFieldStrengthFromForceUnitBuilder PoundForce { get; } = ForceUnit.PoundForce;

        /// <inheritdoc />
        public static ElectricFieldStrengthUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Per.Second.Cubed.Ampere;

        /// <inheritdoc />
        public static ElectricFieldStrengthUnit BaseUnit { get; } = Volt.Per.Meter;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 1, time: -3, electricCurrent: -1);

        /// <summary>
        /// Creates a new <see cref="ElectricFieldStrengthUnit"/> from the given electric potential difference and length units.
        /// </summary>
        /// <param name="electricPotentialDifference"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static ElectricFieldStrengthUnit CreateFrom(ElectricPotentialDifferenceUnit electricPotentialDifference, LengthUnit length)
        {
            return GetOrAddComposite(electricPotentialDifference, length, static (electricPotentialDifferenceUnit, lengthUnit) =>
            {
                var abbreviation = $"{electricPotentialDifferenceUnit.Abbreviation}·{lengthUnit.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(electricPotentialDifferenceUnit).Per(lengthUnit).Build(unitName => new ElectricFieldStrengthUnit(
                        abr,
                        unitName,
                        electricPotentialDifferenceUnit.FactorToBase / lengthUnit.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        /// Creates a new <see cref="ElectricFieldStrengthUnit"/> from the given mass, length, time and electric current units
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <param name="electricCurrent"></param>
        /// <returns></returns>
        public static ElectricFieldStrengthUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time, ElectricCurrentUnit electricCurrent)
        {
            return GetOrAddComposite(mass, length, time, electricCurrent, static (component1, component2, component3, component4) =>
            {
                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}·{component3.Abbreviation}⁻³·{component4.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).And(component2).Per(component3, 3).And(component4).Build(unitName => new ElectricFieldStrengthUnit(
                        abr,
                        unitName,
                        component1.FactorToBase * component2.FactorToBase / (component3.FactorToBase * component3.FactorToBase * component3.FactorToBase * component4.FactorToBase),
                        false)));
            });
        }

        /// <summary>
        /// Creates a new <see cref="ElectricFieldStrengthUnit"/> from the given force and electric charge units.
        /// </summary>
        /// <param name="force"></param>
        /// <param name="electricCharge"></param>
        /// <returns></returns>
        public static ElectricFieldStrengthUnit CreateFrom(ForceUnit force, ElectricChargeUnit electricCharge)
        {
            return GetOrAddComposite(force, electricCharge, static (forceUnit, electricChargeUnit) =>
            {
                var abbreviation = $"{forceUnit.Abbreviation}·{electricChargeUnit.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(forceUnit).Per(electricChargeUnit).Build(unitName => new ElectricFieldStrengthUnit(
                        abr,
                        unitName,
                        forceUnit.FactorToBase / electricChargeUnit.FactorToBase,
                        false)));
            });
        }

        static ICompositeUnit<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit> ICompositeUnit<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit>.CreateFrom(MassUnit unit1, LengthUnit unit2, TimeUnit unit3, ElectricCurrentUnit unit4)
        {
            return CreateFrom(unit1, unit2, unit3, unit4);
        }

        static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>, ElectricCurrentUnit> ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>, ElectricCurrentUnit>.CreateFrom(IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit> unit1, ElectricCurrentUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit1.Unit3, unit2);
        }

        static ICompositeUnit<ElectricPotentialDifferenceUnit, LengthUnit> ICompositeUnit<ElectricPotentialDifferenceUnit, LengthUnit>.CreateFrom(ElectricPotentialDifferenceUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static ICompositeUnit<ForceUnit, ElectricChargeUnit> ICompositeUnit<ForceUnit, ElectricChargeUnit>.CreateFrom(ForceUnit unit1, ElectricChargeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3, [NotNullWhen(true)] out ElectricCurrentUnit? unit4)
        {
            return TryGetComponents<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit>(out unit1, out unit2, out unit3, out unit4);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>? unit1, [NotNullWhen(true)] out ElectricCurrentUnit? unit2)
        {
            if (TryGetComponents(out var mass, out var length, out var time, out var current))
            {
                unit1 = new IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>(mass, length, time);
                unit2 = current;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out ElectricPotentialDifferenceUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<ElectricPotentialDifferenceUnit, LengthUnit>(out unit1, out unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out ForceUnit? unit1, [NotNullWhen(true)] out ElectricChargeUnit? unit2)
        {
            return TryGetComponents<ForceUnit, ElectricChargeUnit>(out unit1, out unit2);
        }


        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            ElectricPotentialDifferenceUnit.IBaseElectricPotentialDifferenceUnits<CompositeElectricFieldStrengthUnitBuilder>,
            ForceUnit.IBaseForceUnits<CompositeElectricFieldStrengthFromForceUnitBuilder>,
            MassUnit.IBaseMassUnits<CompositeElectricFieldStrengthUnitFromMassUnitBuilder>
        {
            /// <inheritdoc />
            public CompositeElectricFieldStrengthUnitBuilder Volt => ElectricPotentialDifferenceUnit.Volt.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricFieldStrengthUnitBuilder Statvolt => ElectricPotentialDifferenceUnit.Statvolt.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricFieldStrengthUnitFromMassUnitBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricFieldStrengthUnitFromMassUnitBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricFieldStrengthUnitFromMassUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricFieldStrengthUnitFromMassUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricFieldStrengthFromForceUnitBuilder Kip => ForceUnit.Kip.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricFieldStrengthFromForceUnitBuilder Poundal => ForceUnit.Poundal.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricFieldStrengthFromForceUnitBuilder PoundForce => ForceUnit.PoundForce.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricFieldStrengthFromForceUnitBuilder Dyne => ForceUnit.Dyne.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricFieldStrengthFromForceUnitBuilder GramForce => ForceUnit.GramForce.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricFieldStrengthFromForceUnitBuilder Newton => ForceUnit.Newton.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricFieldStrengthFromForceUnitBuilder Pond => ForceUnit.Pond.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricFieldStrengthFromForceUnitBuilder Sthène => ForceUnit.Sthène.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeElectricFieldStrengthFromForceUnitBuilder TonForce => ForceUnit.TonForce.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixableElectricFieldStrengthUnits<out TCompositeUnit> :
            ElectricPotentialDifferenceUnit.IPrefixableBaseElectricPotentialDifferenceUnits<CompositeElectricFieldStrengthUnitBuilder>,
            ForceUnit.IPrefixableBaseForceUnits<CompositeElectricFieldStrengthFromForceUnitBuilder>,
            MassUnit.IPrefixableBaseMassUnits<CompositeElectricFieldStrengthUnitFromMassUnitBuilder>
        { }

    }
}
