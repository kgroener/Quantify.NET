using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositeMagneticFluxUnitBuilder = 
    Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.ElectricPotentialUnit,
        Quantify.NET.Quantities.Units.MagneticFluxUnit>;

using CompositeMagneticFluxUnitFromMassUnitBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.MassUnit, Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.LengthUnit, Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
            Quantify.NET.Quantities.Units.MassUnit,
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
                Quantify.NET.Quantities.Units.MassUnit,
                Quantify.NET.Quantities.Units.LengthUnit>, Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
                Quantify.NET.Quantities.Units.MassUnit,
                Quantify.NET.Quantities.Units.LengthUnit,
                Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.ElectricCurrentUnit.CompositeUnitBuilder<
                    Quantify.NET.Quantities.Units.MassUnit,
                    Quantify.NET.Quantities.Units.LengthUnit,
                    Quantify.NET.Quantities.Units.TimeUnit,
                    Quantify.NET.Quantities.Units.MagneticFluxUnit>>>>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Magnetic flux is the measure of the quantity of magnetism, taking into account the strength and the extent of a magnetic field.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record MagneticFluxUnit :
        ICompositeUnit<ElectricPotentialUnit, TimeUnit>,
        ElectricPotentialUnit.IStaticElectricPotentialUnits<CompositeMagneticFluxUnitBuilder>,
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit>, MassUnit.IStaticMassUnits<CompositeMagneticFluxUnitFromMassUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositeMagneticFluxUnitBuilder Volt => ElectricPotentialUnit.Volt;
        /// <inheritdoc/>
        public static CompositeMagneticFluxUnitFromMassUnitBuilder Gram => MassUnit.Gram;

        /// <inheritdoc/>
        public static CompositeMagneticFluxUnitFromMassUnitBuilder Ton => MassUnit.Ton;

        /// <inheritdoc/>
        public static CompositeMagneticFluxUnitFromMassUnitBuilder Pound => MassUnit.Pound;

        /// <inheritdoc/>
        public static CompositeMagneticFluxUnitFromMassUnitBuilder Ounce => MassUnit.Ounce;

        /// <summary>
        /// The weber is the SI (named) unit of magnetic flux.
        /// 1 Wb = 1 V·s
        /// </summary>
        [Prefixable]
        public static MagneticFluxUnit Weber { get; } = new("Wb", "weber", 1, true);

        /// <summary>
        /// Gets the magnetic flux unit representing the maxwell (Mx).
        /// </summary>
        /// <remarks>The maxwell is a CGS (centimeter-gram-second) unit of magnetic flux, commonly used in
        /// older scientific literature. One maxwell is equal to 1 × 10⁻⁸ weber.</remarks>
        public static MagneticFluxUnit Maxwell { get; } = new("Mx", "maxwell", new Rational128(1, 100000000), false);

        /// <inheritdoc/>
        public static MagneticFluxUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Squared.Per.Second.Squared.Ampere;

        /// <inheritdoc/>
        public static MagneticFluxUnit BaseUnit { get; } = Weber;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 2, time: -2, electricCurrent: -1);

        /// <summary>
        /// Creates a new MagneticFluxUnit from an electric potential (volt) and a time unit (second).
        /// </summary>
        /// <param name="electricPotential"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static MagneticFluxUnit CreateFrom(ElectricPotentialUnit electricPotential, TimeUnit time)
        {
            return GetOrAddComposite(electricPotential, time, static (electricPotentialUnit, timeUnit) =>
            {
                var abbreviation = $"{electricPotentialUnit.Abbreviation}·{timeUnit.Abbreviation}";
                return GetOrAdd(abbreviation,
                    abr =>
                    {
                        return UnitName.Of(electricPotentialUnit).And(timeUnit).Build(unitName => new MagneticFluxUnit(
                            abr,
                            unitName,
                            electricPotentialUnit.FactorToBase * timeUnit.FactorToBase,
                            false));
                    });
            });
        }

        /// <summary>
        /// Creates a new instance of <see cref="MagneticFluxUnit"/> based on the specified mass, length, time, and
        /// electric current units.
        /// </summary>
        /// <param name="mass">The unit of mass to use in the magnetic flux unit definition.</param>
        /// <param name="length">The unit of length to use in the magnetic flux unit definition.</param>
        /// <param name="time">The unit of time to use in the magnetic flux unit definition.</param>
        /// <param name="electricCurrent">The unit of electric current to use in the magnetic flux unit definition.</param>
        /// <returns>A <see cref="MagneticFluxUnit"/> representing the combination of the specified mass, length, time, and
        /// electric current units.</returns>
        public static MagneticFluxUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time, ElectricCurrentUnit electricCurrent)
        {
            return GetOrAddComposite(mass, length, time, electricCurrent, static (component1, component2, component3, component4) =>
            {
                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}²·{component3.Abbreviation}⁻²·{component4.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation,
                    abr =>
                    {
                        return UnitName.Of(component1).And(component2, 2).Per(component3, 2).And(component4).Build(unitName => new MagneticFluxUnit(
                            abr,
                            unitName,
                            component1.FactorToBase * component2.FactorToBase * component2.FactorToBase / (component3.FactorToBase * component3.FactorToBase * component4.FactorToBase),
                            false));
                    });
            });
        }

        static ICompositeUnit<ElectricPotentialUnit, TimeUnit> ICompositeUnit<ElectricPotentialUnit, TimeUnit>.CreateFrom(ElectricPotentialUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out ElectricPotentialUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<ElectricPotentialUnit, TimeUnit>(out unit1, out unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3, [NotNullWhen(true)] out ElectricCurrentUnit? unit4)
        {
            return TryGetComponents<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit>(out unit1, out unit2, out unit3, out unit4);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>? unit1, [NotNullWhen(true)] out ElectricCurrentUnit? unit2)
        {
            if (TryGetComponents<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit>(out var massUnit, out var lengthUnit, out var timeUnit, out var electricCurrentUnit))
            {
                unit1 = new IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>(massUnit, lengthUnit, timeUnit);
                unit2 = electricCurrentUnit;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        static ICompositeUnit<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit> ICompositeUnit<MassUnit, LengthUnit, TimeUnit, ElectricCurrentUnit>.CreateFrom(MassUnit unit1, LengthUnit unit2, TimeUnit unit3, ElectricCurrentUnit unit4)
        {
            return CreateFrom(unit1, unit2, unit3, unit4);
        }

        static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>, ElectricCurrentUnit> ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit>, ElectricCurrentUnit>.CreateFrom(IntermediateComposedUnit<MassUnit, LengthUnit, TimeUnit> unit1, ElectricCurrentUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit1.Unit3, unit2);
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            ElectricPotentialUnit.IBaseElectricPotentialUnits<CompositeMagneticFluxUnitBuilder>,
            MassUnit.IBaseMassUnits<CompositeMagneticFluxUnitFromMassUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositeMagneticFluxUnitBuilder Volt => ElectricPotentialUnit.Volt.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeMagneticFluxUnitFromMassUnitBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeMagneticFluxUnitFromMassUnitBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeMagneticFluxUnitFromMassUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeMagneticFluxUnitFromMassUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableMagneticFluxUnits<out TCompositeUnit> :
            ElectricPotentialUnit.IPrefixableBaseElectricPotentialUnits<CompositeMagneticFluxUnitBuilder>,
            MassUnit.IPrefixableBaseMassUnits<CompositeMagneticFluxUnitFromMassUnitBuilder>
        {
        }
    }
}