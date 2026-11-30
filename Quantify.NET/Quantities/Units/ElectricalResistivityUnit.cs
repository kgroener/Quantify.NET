using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;
using CompositeElectricalResistivityUnitFromMassUnitBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.MassUnit,
    Quantify.NET.Quantities.Units.Base.Composition.CubedUnitBuilder<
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
                Quantify.NET.Quantities.Units.Base.Composition.CubedUnitBuilder<
                Quantify.NET.Quantities.Units.MassUnit,
                Quantify.NET.Quantities.Units.LengthUnit,
                Quantify.NET.Quantities.Units.TimeUnit,
                Quantify.NET.Quantities.Units.ElectricCurrentUnit.CompositeUnitBuilder<
                    Quantify.NET.Quantities.Units.MassUnit,
                    Quantify.NET.Quantities.Units.LengthUnit,
                    Quantify.NET.Quantities.Units.TimeUnit,
                    Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
                        Quantify.NET.Quantities.Units.MassUnit,
                        Quantify.NET.Quantities.Units.LengthUnit,
                        Quantify.NET.Quantities.Units.TimeUnit,
                        Quantify.NET.Quantities.Units.ElectricCurrentUnit,
                        Quantify.NET.Quantities.Units.ElectricalResistivityUnit>>>>>>>;

using CompositeElectricResistivityUnitBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.ElectricalResistanceUnit, 
    Quantify.NET.Quantities.Units.ElectricalResistivityUnit>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// The electrical resistivity of a material is a measure of how strongly it resists the flow of electric current per unit of length.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record ElectricalResistivityUnit :
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit>, MassUnit.IStaticMassUnits<CompositeElectricalResistivityUnitFromMassUnitBuilder>,
        ICompositeUnit<ElectricalResistanceUnit, LengthUnit>, ElectricalResistanceUnit.IStaticElectricalResistanceUnits<CompositeElectricResistivityUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositeElectricalResistivityUnitFromMassUnitBuilder Gram { get; } = MassUnit.Gram;

        /// <inheritdoc/>
        public static CompositeElectricalResistivityUnitFromMassUnitBuilder Ton { get; } = MassUnit.Ton;

        /// <inheritdoc/>
        public static CompositeElectricalResistivityUnitFromMassUnitBuilder Pound { get; } = MassUnit.Pound;

        /// <inheritdoc/>
        public static CompositeElectricalResistivityUnitFromMassUnitBuilder Ounce { get; } = MassUnit.Ounce;

        /// <inheritdoc/>
        public static CompositeElectricResistivityUnitBuilder Ohm { get; } = ElectricalResistanceUnit.Ohm;

        /// <inheritdoc />
        public static ElectricalResistivityUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Cubed.Per.Second.Cubed.Ampere.Squared;

        /// <inheritdoc />
        public static ElectricalResistivityUnit BaseUnit { get; } = Ohm.Meter;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 3, time: -3, electricCurrent: -2);


        /// <summary>
        ///     Creates a new <see cref="ElectricalResistivityUnit" /> from the given mass, length, time and electric current units
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <param name="electricCurrent"></param>
        /// <returns></returns>
        public static ElectricalResistivityUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time, ElectricCurrentUnit electricCurrent)
        {
            return GetOrAddComposite(mass, length, time, electricCurrent, static (component1, component2, component3, component4) =>
            {
                var abbreviation = $"{component1.Abbreviation}.{component2.Abbreviation}³.{component3.Abbreviation}⁻³.{component4.Abbreviation}⁻²";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).And(component2, 3).Per(component3, 3).And(component4, 2).Build(unitName => new ElectricalResistivityUnit(
                        abr,
                        unitName,
                        component1.FactorToBase * component2.FactorToBase * component2.FactorToBase * component2.FactorToBase / (component3.FactorToBase * component3.FactorToBase * component3.FactorToBase * component4.FactorToBase * component4.FactorToBase),
                        false)));
            });
        }

        /// <summary>
        /// Creates a new <see cref="ElectricalResistivityUnit"/> from the given electrical resistance and length units
        /// </summary>
        /// <param name="electricalResistance"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static ElectricalResistivityUnit CreateFrom(ElectricalResistanceUnit electricalResistance, LengthUnit length)
        {
            return GetOrAddComposite(electricalResistance, length, static (electricalResistanceUnit, lengthUnit) =>
            {
                var abbreviation = $"{electricalResistanceUnit.Abbreviation}.{lengthUnit.Abbreviation}";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(electricalResistanceUnit).And(lengthUnit).Build(unitName => new ElectricalResistivityUnit(
                        abr,
                        unitName,
                        electricalResistanceUnit.FactorToBase * lengthUnit.FactorToBase,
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

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3, [NotNullWhen(true)] out ElectricCurrentUnit? unit4)
        {
            return TryGetComponents<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit>(out unit1, out unit2, out unit3, out unit4);
        }

        bool ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>, ElectricCurrentUnit>.TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>? unit1, [NotNullWhen(true)] out ElectricCurrentUnit? unit2)
        {
            if (TryGetComponents(out var mass, out var length, out var time, out var electricCurrent))
            {
                unit1 = new IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>(mass, length, time);
                unit2 = electricCurrent;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out ElectricalResistanceUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<ElectricalResistanceUnit, LengthUnit>(out unit1, out unit2);
        }

        static ICompositeUnit<ElectricalResistanceUnit, LengthUnit> ICompositeUnit<ElectricalResistanceUnit, LengthUnit>.CreateFrom(ElectricalResistanceUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            MassUnit.IBaseMassUnits<CompositeElectricalResistivityUnitFromMassUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositeElectricalResistivityUnitFromMassUnitBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricalResistivityUnitFromMassUnitBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricalResistivityUnitFromMassUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeElectricalResistivityUnitFromMassUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);
        }


        partial interface IPrefixableElectricalResistivityUnits<out TCompositeUnit> :
            MassUnit.IPrefixableBaseMassUnits<CompositeElectricalResistivityUnitFromMassUnitBuilder>
        {
        }

    }
}
