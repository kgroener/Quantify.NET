using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Diagnostics.CodeAnalysis;

using CompositeCapacitanceUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.ElectricChargeUnit,
    Quantify.NET.Quantities.Units.ElectricPotentialUnit, Quantify.NET.Quantities.Units.ElectricPotentialUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.ElectricChargeUnit,
        Quantify.NET.Quantities.Units.CapacitanceUnit>>;

using CompositeCapacitanceUnitFromBaseUnitsBuilder =     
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
                        Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
                            Quantify.NET.Quantities.Units.ElectricCurrentUnit,
                            Quantify.NET.Quantities.Units.TimeUnit,
                            Quantify.NET.Quantities.Units.MassUnit,
                            Quantify.NET.Quantities.Units.LengthUnit,
                            Quantify.NET.Quantities.Units.CapacitanceUnit>>>>>>>;


namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Capacitance is the ability of a body to store an electrical charge.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record CapacitanceUnit :
        IUnitMetadata<CapacitanceUnit>,
        ICompositeUnit<ElectricChargeUnit, ElectricPotentialUnit>,
        ICompositeUnit<ElectricCurrentUnit, TimeUnit, MassUnit, LengthUnit>,
        ElectricChargeUnit.IStaticElectricChargeUnits<CompositeCapacitanceUnitBuilder>,
        ElectricCurrentUnit.IStaticElectricCurrentUnits<CompositeCapacitanceUnitFromBaseUnitsBuilder>
    {

        /// <summary>
        /// The farad is the base unit of capacitance in the International System of Units.
        /// </summary>
        public static CapacitanceUnit Farad { get; } = new CapacitanceUnit("F", "farad", 1, true);

        /// <inheritdoc/>
        public static CompositeCapacitanceUnitBuilder Coulomb { get; } = ElectricChargeUnit.Coulomb;

        /// <inheritdoc/>
        public static CompositeCapacitanceUnitBuilder Statcoulomb { get; } = ElectricChargeUnit.Statcoulomb;

        /// <inheritdoc/>
        public static CompositeCapacitanceUnitBuilder Franklin { get; } = ElectricChargeUnit.Franklin;

        /// <inheritdoc/>
        public static CompositeCapacitanceUnitBuilder ElementaryCharge { get; } = ElectricChargeUnit.ElementaryCharge;

        /// <inheritdoc/>
        public static CompositeCapacitanceUnitFromBaseUnitsBuilder Ampere { get; } = ElectricCurrentUnit.Ampere;

        /// <inheritdoc/>
        public static CapacitanceUnit SIBaseUnit { get; } = Ampere.Squared.Second.ToTheFourthPower.Per.Kilo.Gram.Meter.Squared;

        /// <summary>
        /// The base unit of capacitance in the International System of Units is the Farad.
        /// </summary>
        public static CapacitanceUnit BaseUnit { get; } = Farad;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(electricCurrent: 2, time: 4, mass: -1, length: -2);

        /// <summary>
        /// Creates a new instance of <see cref="CapacitanceUnit"/> using the given electric charge and electric potential.
        /// </summary>
        /// <param name="electricCharge"></param>
        /// <param name="electricPotential"></param>
        /// <returns></returns>
        public static CapacitanceUnit CreateFrom(ElectricChargeUnit electricCharge, ElectricPotentialUnit electricPotential)
        {
            var abbreviation = $"{electricCharge.Abbreviation}.{electricPotential.Abbreviation}⁻¹";
            return GetOrAdd(
                abbreviation,
                abr => new CapacitanceUnit(
                    abr,
                    $"{electricCharge.Name} per {electricPotential.Name}",
                    electricCharge.FactorToBase / electricPotential.FactorToBase,
                    false));
        }

        /// <summary>
        /// Creates a new instance of <see cref="CapacitanceUnit"/> using the given electric current, time, mass, and length.
        /// </summary>
        /// <param name="electricCurrent"></param>
        /// <param name="time"></param>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static CapacitanceUnit CreateFrom(ElectricCurrentUnit electricCurrent, TimeUnit time, MassUnit mass, LengthUnit length)
        {
            var abbreviation = $"{electricCurrent.Abbreviation}².{time.Abbreviation}⁴.{mass.Abbreviation}⁻¹.{length.Abbreviation}⁻²";
            return GetOrAdd(
                abbreviation,
                abr => new CapacitanceUnit(
                    abr,
                    $"{electricCurrent.Name} squared {time.Name} to the fourth power per {mass.Name} {length.Name} squared",
                    electricCurrent.FactorToBase * electricCurrent.FactorToBase * time.FactorToBase * time.FactorToBase * time.FactorToBase * time.FactorToBase
                    / (mass.FactorToBase * length.FactorToBase * length.FactorToBase),
                    false));
        }


        /// <inheritdoc/>
        static ICompositeUnit<ElectricChargeUnit, ElectricPotentialUnit> ICompositeUnit<ElectricChargeUnit, ElectricPotentialUnit>.CreateFrom(ElectricChargeUnit unit1, ElectricPotentialUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static ICompositeUnit<ElectricCurrentUnit, TimeUnit, MassUnit, LengthUnit> ICompositeUnit<ElectricCurrentUnit, TimeUnit, MassUnit, LengthUnit>.CreateFrom(ElectricCurrentUnit unit1, TimeUnit unit2, MassUnit unit3, LengthUnit unit4)
        {
            return CreateFrom(unit1, unit2, unit3, unit4);
        }

        static ICompositeUnit<IntermediateComposedUnit<ElectricCurrentUnit, TimeUnit, MassUnit>, LengthUnit> ICompositeUnit<IntermediateComposedUnit<ElectricCurrentUnit, TimeUnit, MassUnit>, LengthUnit>.CreateFrom(IntermediateComposedUnit<ElectricCurrentUnit, TimeUnit, MassUnit> unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit1.Unit3, unit2);
        }

        
        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out ElectricChargeUnit? unit1, [NotNullWhen(true)] out ElectricPotentialUnit? unit2)
        {
            return TryGetComponents<ElectricChargeUnit, ElectricPotentialUnit>(out unit1, out unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out ElectricCurrentUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2, [NotNullWhen(true)] out MassUnit? unit3, [NotNullWhen(true)] out LengthUnit? unit4)
        {
            return TryGetComponents<ElectricCurrentUnit, TimeUnit, MassUnit, LengthUnit>(out unit1, out unit2, out unit3, out unit4);
        }

        bool ICompositeUnit<IntermediateComposedUnit<ElectricCurrentUnit, TimeUnit, MassUnit>, LengthUnit>.TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<ElectricCurrentUnit, TimeUnit, MassUnit>? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            if (TryGetComponents<ElectricCurrentUnit, TimeUnit, MassUnit, LengthUnit>(out var unit11, out var unit12, out var unit13, out unit2))
            {
                unit1 = new IntermediateComposedUnit<ElectricCurrentUnit, TimeUnit, MassUnit>(unit11, unit12, unit13);
                return true;
            }

            unit1 = null;
            return false;
        }
    }
}
