using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositePressureGradientUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.PressureUnit,
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.PressureUnit,
        Quantify.NET.Quantities.Units.PressureGradientUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Pressure gradient is the change of pressure per unit of length.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record PressureGradientUnit :
        ICompositeUnit<PressureUnit, LengthUnit>, PressureUnit.IStaticPressureUnits<CompositePressureGradientUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositePressureGradientUnitBuilder Pascal { get; } = PressureUnit.Pascal;

        /// <inheritdoc/>
        public static CompositePressureGradientUnitBuilder Bar { get; } = PressureUnit.Bar;

        /// <inheritdoc/>
        public static CompositePressureGradientUnitBuilder MeterWater { get; } = PressureUnit.MeterWater;

        /// <inheritdoc/>
        public static CompositePressureGradientUnitBuilder MeterMercury { get; } = PressureUnit.MeterMercury;

        /// <inheritdoc/>
        public static CompositePressureGradientUnitBuilder Torr { get; } = PressureUnit.Torr;

        /// <inheritdoc/>
        public static CompositePressureGradientUnitBuilder Atmosphere { get; } = PressureUnit.Atmosphere;

        /// <inheritdoc/>
        public static CompositePressureGradientUnitBuilder PSI { get; } = PressureUnit.PSI;

        /// <inheritdoc/>
        public static CompositePressureGradientUnitBuilder InchWater { get; } = PressureUnit.InchWater;

        /// <inheritdoc/>
        public static CompositePressureGradientUnitBuilder InchMercury { get; } = PressureUnit.InchMercury;

        /// <inheritdoc/>
        public static CompositePressureGradientUnitBuilder FootWater { get; } = PressureUnit.FootWater;

        /// <inheritdoc/>
        public static CompositePressureGradientUnitBuilder FootMercury { get; } = PressureUnit.FootMercury;
        /// <inheritdoc />
        public static PressureGradientUnit SIBaseUnit { get; } = Pascal.Per.Meter;

        /// <inheritdoc />
        public static PressureGradientUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, length: -2, time: -2);


        /// <summary>
        /// Creates a new pressure gradient unit from the given pressure and length units.
        /// </summary>
        public static PressureGradientUnit CreateFrom(PressureUnit pressure, LengthUnit length)
        {
            return GetOrAddComposite(pressure, length, static (pressureUnit, lengthUnit) =>
            {
                var abbreviation = $"{pressureUnit.Abbreviation}·{lengthUnit.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(pressureUnit).Per(lengthUnit).Build(unitName => new PressureGradientUnit(
                        abr,
                        unitName,
                        pressureUnit.FactorToBase / lengthUnit.FactorToBase,
                        false)));
            });
        }

        static ICompositeUnit<PressureUnit, LengthUnit> ICompositeUnit<PressureUnit, LengthUnit>.CreateFrom(PressureUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out PressureUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<PressureUnit, LengthUnit>(out unit1, out unit2);
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            PressureUnit.IBasePressureUnits<CompositePressureGradientUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositePressureGradientUnitBuilder Torr => PressureUnit.Torr.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePressureGradientUnitBuilder Atmosphere => PressureUnit.Atmosphere.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePressureGradientUnitBuilder PSI => PressureUnit.PSI.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePressureGradientUnitBuilder InchWater => PressureUnit.InchWater.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePressureGradientUnitBuilder InchMercury => PressureUnit.InchMercury.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePressureGradientUnitBuilder Pascal => PressureUnit.Pascal.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePressureGradientUnitBuilder Bar => PressureUnit.Bar.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePressureGradientUnitBuilder MeterWater => PressureUnit.MeterWater.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePressureGradientUnitBuilder MeterMercury => PressureUnit.MeterMercury.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePressureGradientUnitBuilder FootWater => PressureUnit.FootWater.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePressureGradientUnitBuilder FootMercury => PressureUnit.FootMercury.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixablePressureGradientUnits<out TCompositeUnit> :
            PressureUnit.IPrefixableBasePressureUnits<CompositePressureGradientUnitBuilder>
        {
        }
    }
}
