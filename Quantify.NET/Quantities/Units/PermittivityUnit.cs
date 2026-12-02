using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositePermittivityUnitFromMassUnitBuilder =
    Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
    Quantify.NET.Quantities.Units.ElectricCurrentUnit,
    Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.ElectricCurrentUnit,
        Quantify.NET.Quantities.Units.Base.Composition.FourthPowerUnitBuilder<
            Quantify.NET.Quantities.Units.ElectricCurrentUnit,
            Quantify.NET.Quantities.Units.TimeUnit,
            Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
                Quantify.NET.Quantities.Units.ElectricCurrentUnit,
                Quantify.NET.Quantities.Units.TimeUnit,
                Quantify.NET.Quantities.Units.MassUnit,
                Quantify.NET.Quantities.Units.MassUnit.CompositeUnitBuilder<
                    Quantify.NET.Quantities.Units.ElectricCurrentUnit,
                    Quantify.NET.Quantities.Units.TimeUnit,
                    Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
                        Quantify.NET.Quantities.Units.ElectricCurrentUnit,
                        Quantify.NET.Quantities.Units.TimeUnit,
                        Quantify.NET.Quantities.Units.MassUnit,
                        Quantify.NET.Quantities.Units.Base.Composition.CubedUnitBuilder<
                            Quantify.NET.Quantities.Units.ElectricCurrentUnit,
                            Quantify.NET.Quantities.Units.TimeUnit,
                            Quantify.NET.Quantities.Units.MassUnit,
                            Quantify.NET.Quantities.Units.LengthUnit,
                            Quantify.NET.Quantities.Units.PermittivityUnit>>>>>>>;

using CompositePermittivityUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.CapacitanceUnit,
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.CapacitanceUnit,
        Quantify.NET.Quantities.Units.PermittivityUnit>>;
using Quantify.NET.Quantities.Units.Base.Composition;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Permittivity is a measure of how much electric field is 'permitted' to pass through a material.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record PermittivityUnit :
        ICompositeUnit<CapacitanceUnit, LengthUnit>,
        ICompositeUnit<ElectricCurrentUnit, TimeUnit, MassUnit, LengthUnit>,
        CapacitanceUnit.IStaticCapacitanceUnits<CompositePermittivityUnitBuilder>,
        ElectricCurrentUnit.IStaticElectricCurrentUnits<CompositePermittivityUnitFromMassUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositePermittivityUnitBuilder Farad { get; } = CapacitanceUnit.Farad;
        /// <inheritdoc/>
        public static CompositePermittivityUnitFromMassUnitBuilder Ampere { get; } = ElectricCurrentUnit.Ampere;

        /// <inheritdoc/>
        public static PermittivityUnit SIBaseUnit { get; } = Ampere.Squared.Second.ToTheFourthPower.Per.Kilo.Gram.Meter.Cubed;

        /// <inheritdoc/>
        public static PermittivityUnit BaseUnit { get; } = Farad.Per.Meter;

        /// <inheritdoc/>
        // Dimensions: F/m => A^2·s^4·kg^-1·m^-3
        public static Dimensions Dimensions { get; } = new(mass: -1, length: -3, time: 4, electricCurrent: 2);

        /// <summary>
        /// Creates a PermittivityUnit from a capacitance unit and a length unit (capacitance per length).
        /// </summary>
        public static PermittivityUnit CreateFrom(CapacitanceUnit capacitance, LengthUnit length)
        {
            return GetOrAddComposite(capacitance, length, static (capacitanceUnit, lengthUnit) =>
            {
                if (capacitanceUnit.TryGetComponents(out var current, out var time, out var mass, out var length2))
                {
                    return CreateFrom(current, time, mass, lengthUnit);
                }

                var abbreviation = $"{capacitanceUnit.Abbreviation}.{lengthUnit.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(capacitanceUnit).Per(lengthUnit).Build(unitName => new PermittivityUnit(
                        abr,
                        unitName,
                        capacitanceUnit.FactorToBase / lengthUnit.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        /// Creates a PermittivityUnit from mass, length, time and electric current base units:
        /// </summary>
        public static PermittivityUnit CreateFrom(ElectricCurrentUnit current, TimeUnit time, MassUnit mass, LengthUnit length)
        {
            return GetOrAddComposite(current, time, mass, length, static (component1, component2, component3, component4) =>
            {
                var abbreviation = $"{component1.Abbreviation}².{component2.Abbreviation}⁴.{component3.Abbreviation}⁻¹.{component4.Abbreviation}⁻³";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1, 2).And(component2, 4).Per(component3).And(component4, 3).Build(unitName => new PermittivityUnit(
                        abr,
                        unitName,
                        component1.FactorToBase * component1.FactorToBase * component2.FactorToBase * component2.FactorToBase * component2.FactorToBase * component2.FactorToBase
                        / (component3.FactorToBase * component4.FactorToBase * component4.FactorToBase * component4.FactorToBase),
                        false)));
            });
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out CapacitanceUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<CapacitanceUnit, LengthUnit>(out unit1, out unit2);
        }

        static ICompositeUnit<CapacitanceUnit, LengthUnit> ICompositeUnit<CapacitanceUnit, LengthUnit>.CreateFrom(CapacitanceUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out ElectricCurrentUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2, [NotNullWhen(true)] out MassUnit? unit3, [NotNullWhen(true)] out LengthUnit? unit4)
        {
            return TryGetComponents<ElectricCurrentUnit, TimeUnit, MassUnit, LengthUnit>(out unit1, out unit2, out unit3, out unit4);
        }

        bool ICompositeUnit<IntermediateComposedUnit<ElectricCurrentUnit, TimeUnit, MassUnit>, LengthUnit>.TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<ElectricCurrentUnit, TimeUnit, MassUnit>? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            if (TryGetComponents<ElectricCurrentUnit, TimeUnit, MassUnit, LengthUnit>(out var electricCurrent, out var time, out var mass, out var length))
            {
                unit1 = (IntermediateComposedUnit<ElectricCurrentUnit, TimeUnit, MassUnit>)IntermediateComposedUnit<ElectricCurrentUnit, TimeUnit, MassUnit>.CreateFrom(electricCurrent, time, mass);
                unit2 = length;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        static ICompositeUnit<ElectricCurrentUnit, TimeUnit, MassUnit, LengthUnit> ICompositeUnit<ElectricCurrentUnit, TimeUnit, MassUnit, LengthUnit>.CreateFrom(ElectricCurrentUnit unit1, TimeUnit unit2, MassUnit unit3, LengthUnit unit4)
        {
            return CreateFrom(unit1, unit2, unit3, unit4);
        }

        static ICompositeUnit<IntermediateComposedUnit<ElectricCurrentUnit, TimeUnit, MassUnit>, LengthUnit> ICompositeUnit<IntermediateComposedUnit<ElectricCurrentUnit, TimeUnit, MassUnit>, LengthUnit>.CreateFrom(IntermediateComposedUnit<ElectricCurrentUnit, TimeUnit, MassUnit> unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit1.Unit3, unit2);
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            CapacitanceUnit.IBaseCapacitanceUnits<CompositePermittivityUnitBuilder>,
            ElectricCurrentUnit.IBaseElectricCurrentUnits<CompositePermittivityUnitFromMassUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositePermittivityUnitBuilder Farad => CapacitanceUnit.Farad.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePermittivityUnitFromMassUnitBuilder Ampere => ElectricCurrentUnit.Ampere.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixablePermittivityUnits<out TCompositeUnit> :
            CapacitanceUnit.IPrefixableBaseCapacitanceUnits<CompositePermittivityUnitBuilder>,
            ElectricCurrentUnit.IPrefixableBaseElectricCurrentUnits<CompositePermittivityUnitFromMassUnitBuilder>
        {
        }
    }
}