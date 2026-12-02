using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositePermeabilityUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.InductanceUnit,
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.InductanceUnit,
        Quantify.NET.Quantities.Units.PermeabilityUnit>>;

using CompositePermeabilityUnitFromMassUnitBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
            Quantify.NET.Quantities.Units.MassUnit,
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.TimeUnit,
            Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
                Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
                Quantify.NET.Quantities.Units.MassUnit,
                Quantify.NET.Quantities.Units.LengthUnit>,
                Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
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
                        Quantify.NET.Quantities.Units.PermeabilityUnit>>>>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Permeability is a measure of how easily a material allows magnetic field lines to pass through it.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record PermeabilityUnit :
        ICompositeUnit<InductanceUnit, LengthUnit>,
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit>,
        InductanceUnit.IStaticInductanceUnits<CompositePermeabilityUnitBuilder>,
        MassUnit.IStaticMassUnits<CompositePermeabilityUnitFromMassUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositePermeabilityUnitBuilder Henry { get; } = InductanceUnit.Henry;

        /// <inheritdoc/>
        public static CompositePermeabilityUnitFromMassUnitBuilder Gram { get; } = MassUnit.Gram;

        /// <inheritdoc/>
        public static CompositePermeabilityUnitFromMassUnitBuilder Ton { get; } = MassUnit.Ton;

        /// <inheritdoc/>
        public static CompositePermeabilityUnitFromMassUnitBuilder Pound { get; } = MassUnit.Pound;

        /// <inheritdoc/>
        public static CompositePermeabilityUnitFromMassUnitBuilder Ounce { get; } = MassUnit.Ounce;

        /// <inheritdoc/>
        public static PermeabilityUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Per.Second.Squared.Ampere.Squared;

        /// <inheritdoc/>
        public static PermeabilityUnit BaseUnit { get; } = Henry.Per.Meter;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 1, time: -2, electricCurrent: -2);

        /// <summary>
        /// Creates a PermeabilityUnit from an inductance unit and a length unit (inductance per length).
        /// </summary>
        public static PermeabilityUnit CreateFrom(InductanceUnit inductance, LengthUnit length)
        {
            return GetOrAddComposite(inductance, length, static (inductanceUnit, lengthUnit) =>
            {
                var abbreviation = $"{inductanceUnit.Abbreviation}.{lengthUnit.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(inductanceUnit).Per(lengthUnit).Build(unitName => new PermeabilityUnit(
                        abr,
                        unitName,
                        inductanceUnit.FactorToBase / lengthUnit.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        /// Creates a PermeabilityUnit from mass, length and time and electric current base units
        /// </summary>
        public static PermeabilityUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time, ElectricCurrentUnit current)
        {
            return GetOrAddComposite(mass, length, time, current, static (component1, component2, component3, component4) =>
            {
                var abbreviation = $"{component1.Abbreviation}.{component2.Abbreviation}.{component3.Abbreviation}⁻².{component4.Abbreviation}⁻²";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).And(component2).Per(component3, 2).Per(component4, 2).Build(unitName => new PermeabilityUnit(
                        abr,
                        unitName,
                        component1.FactorToBase * component2.FactorToBase / (component3.FactorToBase * component3.FactorToBase * component4.FactorToBase * component4.FactorToBase),
                        false)));
            });
        }

        static ICompositeUnit<InductanceUnit, LengthUnit> ICompositeUnit<InductanceUnit, LengthUnit>.CreateFrom(InductanceUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static ICompositeUnit<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit> ICompositeUnit<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit>.CreateFrom(MassUnit u1, LengthUnit u2, TimeUnit u3, ElectricCurrentUnit u4)
        {
            return CreateFrom(u1, u2, u3, u4);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out InductanceUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<InductanceUnit, LengthUnit>(out unit1, out unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3, [NotNullWhen(true)] out ElectricCurrentUnit? unit4)
        {
            return TryGetComponents<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit>(out unit1, out unit2, out unit3, out unit4);
        }

        static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>, ElectricCurrentUnit> ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>, ElectricCurrentUnit>.CreateFrom(IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit> unit1, ElectricCurrentUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit1.Unit3, unit2);
        }

        /// <inheritdoc/>
        bool ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>, ElectricCurrentUnit>.TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>? unit1, [NotNullWhen(true)] out ElectricCurrentUnit? unit2)
        {
            if (TryGetComponents(out MassUnit? mass, out LengthUnit? length, out TimeUnit? time, out ElectricCurrentUnit? current))
            {
                if (mass is not null && length is not null && time is not null && current is not null)
                {
                    unit1 = (IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>)IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>.CreateFrom(mass, length, time);
                    unit2 = current;
                    return true;
                }
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            InductanceUnit.IBaseInductanceUnits<CompositePermeabilityUnitBuilder>,
            MassUnit.IBaseMassUnits<CompositePermeabilityUnitFromMassUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositePermeabilityUnitBuilder Henry => InductanceUnit.Henry.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePermeabilityUnitFromMassUnitBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePermeabilityUnitFromMassUnitBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePermeabilityUnitFromMassUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePermeabilityUnitFromMassUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixablePermeabilityUnits<out TCompositeUnit> :
            InductanceUnit.IPrefixableBaseInductanceUnits<CompositePermeabilityUnitBuilder>,
            MassUnit.IPrefixableBaseMassUnits<CompositePermeabilityUnitFromMassUnitBuilder>
        {
        }
    }
}