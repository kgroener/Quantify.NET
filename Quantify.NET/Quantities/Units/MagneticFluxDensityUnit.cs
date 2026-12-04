using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositeMagneticFluxDensityUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.MagneticFluxUnit,
    Quantify.NET.Quantities.Units.AreaUnit,
    Quantify.NET.Quantities.Units.AreaUnit.CompositeAreaBuilder<
        Quantify.NET.Quantities.Units.MagneticFluxUnit,
        Quantify.NET.Quantities.Units.MagneticFluxDensityUnit>>;

using CompositeMagneticFluxDensityUnitBuilderFromMass = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.MassUnit,
    Quantify.NET.Quantities.Units.TimeUnit,
    Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
            Quantify.NET.Quantities.Units.MassUnit,
            Quantify.NET.Quantities.Units.TimeUnit,
        Quantify.NET.Quantities.Units.ElectricCurrentUnit.CompositeUnitBuilder<
            Quantify.NET.Quantities.Units.MassUnit,
            Quantify.NET.Quantities.Units.TimeUnit,
            Quantify.NET.Quantities.Units.MagneticFluxDensityUnit>>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Magnetic flux density is a measure of the strength of a magnetic field over a given area.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record MagneticFluxDensityUnit :
        ICompositeUnit<MagneticFluxUnit, AreaUnit>, MagneticFluxUnit.IStaticMagneticFluxUnits<CompositeMagneticFluxDensityUnitBuilder>,
        ICompositeUnit<MagneticFluxUnit, LengthUnit>,
        ICompositeUnit<MassUnit, TimeUnit, ElectricCurrentUnit>, MassUnit.IStaticMassUnits<CompositeMagneticFluxDensityUnitBuilderFromMass>
    {
        /// <inheritdoc/>
        public static CompositeMagneticFluxDensityUnitBuilder Weber { get; } = MagneticFluxUnit.Weber;
        /// <inheritdoc/>
        public static CompositeMagneticFluxDensityUnitBuilder Maxwell { get; } = MagneticFluxUnit.Maxwell;
        /// <inheritdoc/>
        public static CompositeMagneticFluxDensityUnitBuilderFromMass Gram { get; } = MassUnit.Gram;

        /// <inheritdoc/>
        public static CompositeMagneticFluxDensityUnitBuilderFromMass Ton { get; } = MassUnit.Ton;

        /// <inheritdoc/>
        public static CompositeMagneticFluxDensityUnitBuilderFromMass Pound { get; } = MassUnit.Pound;

        /// <inheritdoc/>
        public static CompositeMagneticFluxDensityUnitBuilderFromMass Ounce { get; } = MassUnit.Ounce;


        /// <summary>
        /// The tesla is the SI derived unit of magnetic flux density (weber per square meter).
        /// </summary>
        [Prefixable]
        public static MagneticFluxDensityUnit Tesla { get; } = new("T", "tesla", 1, true);

        /// <summary>
        /// The gauss is a non-SI unit of magnetic flux density (maxwell per square centimeter).
        /// </summary>
        public static MagneticFluxDensityUnit Gauss { get; } = new("G", "gauss", new Rational128(1, 10000), false);

        /// <inheritdoc/>
        public static MagneticFluxDensityUnit SIBaseUnit { get; } = Kilo.Gram.Per.Second.Squared.Ampere;

        /// <inheritdoc/>
        public static MagneticFluxDensityUnit BaseUnit { get; } = Tesla;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(mass: 1, time: -2, electricCurrent: -1);

        /// <summary>
        /// Creates a MagneticFluxDensityUnit from a MagneticFluxUnit and an AreaUnit.
        /// </summary>
        /// <param name="magneticFlux"></param>
        /// <param name="area"></param>
        /// <returns></returns>
        public static MagneticFluxDensityUnit CreateFrom(MagneticFluxUnit magneticFlux, AreaUnit area)
        {
            return GetOrAddComposite(magneticFlux, area, static (magneticFluxUnit, areaUnit) =>
            {
                if (areaUnit.TryGetLengthComponent(out var length))
                {
                    return CreateFrom(magneticFluxUnit, length);
                }

                var abbreviation = $"{magneticFluxUnit.Abbreviation}·{areaUnit.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(magneticFluxUnit).Per(areaUnit).Build(unitName => new MagneticFluxDensityUnit(
                        abr,
                        unitName,
                        magneticFluxUnit.FactorToBase / areaUnit.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        /// Creates a MagneticFluxDensityUnit from a MagneticFluxUnit and a LengthUnit (interpreted as per length squared).
        /// </summary>
        /// <param name="magneticFlux"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static MagneticFluxDensityUnit CreateFrom(MagneticFluxUnit magneticFlux, LengthUnit length)
        {
            return GetOrAddComposite(magneticFlux, length, static (magneticFluxUnit, lengthUnit) =>
            {
                var abbreviation = $"{magneticFluxUnit.Abbreviation}·{lengthUnit.Abbreviation}⁻²";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(magneticFluxUnit).Per(lengthUnit, 2).Build(unitName => new MagneticFluxDensityUnit(
                        abr,
                        unitName,
                        magneticFluxUnit.FactorToBase / (lengthUnit.FactorToBase * lengthUnit.FactorToBase),
                        false)));
            });
        }

        static ICompositeUnit<MagneticFluxUnit, AreaUnit> ICompositeUnit<MagneticFluxUnit, AreaUnit>.CreateFrom(MagneticFluxUnit unit1, AreaUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out MagneticFluxUnit? unit1, [NotNullWhen(true)] out AreaUnit? unit2)
        {
            return TryGetComponents<MagneticFluxUnit, AreaUnit>(out unit1, out unit2);
        }

        /// <summary>
        /// Creates a MagneticFluxDensityUnit from mass, time and electric current units
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="time"></param>
        /// <param name="electricCurrent"></param>
        /// <returns></returns>
        public static MagneticFluxDensityUnit CreateFrom(MassUnit mass, TimeUnit time, ElectricCurrentUnit electricCurrent)
        {
            return GetOrAddComposite(mass, time, electricCurrent, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}⁻²·{component3.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).Per(component2, 2).And(component3).Build(unitName => new MagneticFluxDensityUnit(
                        abr,
                        unitName,
                        component1.FactorToBase / (component2.FactorToBase * component2.FactorToBase * component3.FactorToBase),
                        false)));
            });
        }

        static ICompositeUnit<MassUnit, TimeUnit, ElectricCurrentUnit> ICompositeUnit<MassUnit, TimeUnit, ElectricCurrentUnit>.CreateFrom(MassUnit unit1, TimeUnit unit2, ElectricCurrentUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2, [NotNullWhen(true)] out ElectricCurrentUnit? unit3)
        {
            return TryGetComponents<MassUnit, TimeUnit, ElectricCurrentUnit>(out unit1, out unit2, out unit3);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out MagneticFluxUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<MagneticFluxUnit, LengthUnit>(out unit1, out unit2);
        }

        static ICompositeUnit<MagneticFluxUnit, LengthUnit> ICompositeUnit<MagneticFluxUnit, LengthUnit>.CreateFrom(MagneticFluxUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, TimeUnit>? unit1, [NotNullWhen(true)] out ElectricCurrentUnit? unit2)
        {
            if (TryGetComponents<MassUnit, TimeUnit, ElectricCurrentUnit>(out var massUnit, out var timeUnit, out var electricCurrentUnit))
            {
                unit1 = new IntermediateComposedUnit<MassUnit, TimeUnit>(massUnit, timeUnit);
                unit2 = electricCurrentUnit;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        static ICompositeUnit<IntermediateComposedUnit<MassUnit, TimeUnit>, ElectricCurrentUnit> ICompositeUnit<IntermediateComposedUnit<MassUnit, TimeUnit>, ElectricCurrentUnit>.CreateFrom(IntermediateComposedUnit<MassUnit, TimeUnit> unit1, ElectricCurrentUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            MagneticFluxUnit.IBaseMagneticFluxUnits<CompositeMagneticFluxDensityUnitBuilder>,
            MassUnit.IBaseMassUnits<CompositeMagneticFluxDensityUnitBuilderFromMass>
        {
            /// <inheritdoc/>
            public CompositeMagneticFluxDensityUnitBuilder Weber => MagneticFluxUnit.Weber.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeMagneticFluxDensityUnitBuilder Maxwell => MagneticFluxUnit.Maxwell.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeMagneticFluxDensityUnitBuilderFromMass Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeMagneticFluxDensityUnitBuilderFromMass Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeMagneticFluxDensityUnitBuilderFromMass Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeMagneticFluxDensityUnitBuilderFromMass Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);

        }

        partial interface IPrefixableMagneticFluxDensityUnits<out TCompositeUnit> :
            MagneticFluxUnit.IPrefixableBaseMagneticFluxUnits<CompositeMagneticFluxDensityUnitBuilder>,
            MassUnit.IPrefixableBaseMassUnits<CompositeMagneticFluxDensityUnitBuilderFromMass>
        {
        }
    }
}