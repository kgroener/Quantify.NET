using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;

using CompositeIlluminanceUnitBuilder = Quantify.NET.Quantities.Units.SolidAngleUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.LuminousIntensityUnit,
    Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
        Quantify.NET.Quantities.Units.LuminousIntensityUnit,
        Quantify.NET.Quantities.Units.SolidAngleUnit,
        Quantify.NET.Quantities.Units.AreaUnit,
        Quantify.NET.Quantities.Units.AreaUnit.CompositeAreaBuilder<
            Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
            Quantify.NET.Quantities.Units.LuminousIntensityUnit,
            Quantify.NET.Quantities.Units.SolidAngleUnit>,
            Quantify.NET.Quantities.Units.IlluminanceUnit>>>;

using CompositeIlluminanceUnitFromLuminousFluxBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.LuminousFluxUnit,
    Quantify.NET.Quantities.Units.AreaUnit,
    Quantify.NET.Quantities.Units.AreaUnit.CompositeAreaBuilder<
        Quantify.NET.Quantities.Units.LuminousFluxUnit,
        Quantify.NET.Quantities.Units.IlluminanceUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Illuminance is the total luminous flux incident on a surface, per unit area
    /// </summary>
    [GeneratedUnit]
    public sealed partial record IlluminanceUnit :
        ICompositeUnit<LuminousIntensityUnit, SolidAngleUnit, LengthUnit>, LuminousIntensityUnit.IStaticLuminousIntensityUnits<CompositeIlluminanceUnitBuilder>,
        ICompositeUnit<LuminousIntensityUnit, SolidAngleUnit, AreaUnit>,
        ICompositeUnit<LuminousFluxUnit, AreaUnit>, ICompositeUnit<LuminousFluxUnit, LengthUnit>, LuminousFluxUnit.IStaticLuminousFluxUnits<CompositeIlluminanceUnitFromLuminousFluxBuilder>
    {
        /// <inheritdoc />
        public static CompositeIlluminanceUnitBuilder Candela => LuminousIntensityUnit.Candela;

        /// <inheritdoc />
        public static CompositeIlluminanceUnitBuilder Candlepower => LuminousIntensityUnit.Candlepower;

        /// <inheritdoc />
        public static CompositeIlluminanceUnitBuilder Hefnerkerze => LuminousIntensityUnit.Hefnerkerze;

        /// <inheritdoc />
        public static CompositeIlluminanceUnitFromLuminousFluxBuilder Lumen => LuminousFluxUnit.Lumen;

        /// <summary>
        /// Lux is the SI unit of illuminance
        /// </summary>
        [Prefixable]
        public static IlluminanceUnit Lux { get; } = new IlluminanceUnit("lx", "lux", 1, true);

        /// <summary>
        /// A phot (ph) is a photometric unit of illuminance, or luminous flux through an area. It is equal to 10000 lux.
        /// </summary>
        [Prefixable]
        public static IlluminanceUnit Phot { get; } = new IlluminanceUnit("ph", "phot", 10000, true);

        /// <summary>
        /// The foot-candle is defined as one lumen per square foot
        /// </summary>
        public static IlluminanceUnit FootCandle { get; } = new IlluminanceUnit("fc", "foot-candle", new Rational128(2691, 250), false);

        /// <inheritdoc />
        public static IlluminanceUnit SIBaseUnit { get; } = Candela.Steradian.Per.Meter.Squared;

        /// <inheritdoc />
        public static IlluminanceUnit BaseUnit { get; } = Lux;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new Dimensions(luminousIntensity: 1, other: 1, length: -2);


        /// <summary>
        /// Creates a new Illuminance unit based on the given luminous intensity, solid angle and length units.
        /// </summary>
        /// <param name="luminousIntensity"></param>
        /// <param name="solidAngle"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static IlluminanceUnit CreateFrom(LuminousIntensityUnit luminousIntensity, SolidAngleUnit solidAngle, LengthUnit length)
        {
            return GetOrAddComposite(luminousIntensity, solidAngle, length, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}·{component3.Abbreviation}⁻²";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).And(component2).Per(component3, 2).Build(unitName => new IlluminanceUnit(
                        abr,
                        unitName,
                        component1.FactorToBase * component2.FactorToBase / (component3.FactorToBase * component3.FactorToBase),
                        false)));
            });
        }

        /// <summary>
        /// Creates a new Illuminance unit based on the given luminous intensity, solid angle and area units.
        /// </summary>
        /// <param name="luminousIntensity"></param>
        /// <param name="solidAngle"></param>
        /// <param name="area"></param>
        /// <returns></returns>
        public static IlluminanceUnit CreateFrom(LuminousIntensityUnit luminousIntensity, SolidAngleUnit solidAngle, AreaUnit area)
        {
            return GetOrAddComposite(luminousIntensity, solidAngle, area, static (component1, component2, component3) =>
            {
                if (component3.TryGetLengthComponent(out var length))
                {
                    return CreateFrom(component1, component2, length);
                }

                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}·{component3.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).And(component2).Per(component3).Build(unitName => new IlluminanceUnit(
                        abr,
                        unitName,
                        component1.FactorToBase * component2.FactorToBase / component3.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        /// Creates a new Illuminance unit based on the given luminous flux and area units.
        /// </summary>
        /// <param name="luminousFlux"></param>
        /// <param name="area"></param>
        /// <returns></returns>
        public static IlluminanceUnit CreateFrom(LuminousFluxUnit luminousFlux, AreaUnit area)
        {
            return GetOrAddComposite(luminousFlux, area, static (component1, component2) =>
            {
                if (component2.TryGetLengthComponent(out var length))
                {
                    return CreateFrom(component1, length);
                }

                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).Per(component2).Build(unitName => new IlluminanceUnit(
                        abr,
                        unitName,
                        component1.FactorToBase / component2.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        /// Creates a new Illuminance unit based on the given luminous flux and length units.
        /// </summary>
        /// <param name="luminousFlux"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static IlluminanceUnit CreateFrom(LuminousFluxUnit luminousFlux, LengthUnit length)
        {
            return GetOrAddComposite(luminousFlux, length, static (component1, component2) =>
            {
                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}⁻²";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).Per(component2, 2).Build(unitName => new IlluminanceUnit(
                        abr,
                        unitName,
                        component1.FactorToBase / (component2.FactorToBase * component2.FactorToBase),
                        false)));
            });
        }

        static ICompositeUnit<LuminousIntensityUnit, SolidAngleUnit, LengthUnit> ICompositeUnit<LuminousIntensityUnit, SolidAngleUnit, LengthUnit>.CreateFrom(LuminousIntensityUnit unit1, SolidAngleUnit unit2, LengthUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        static ICompositeUnit<IntermediateComposedUnit<LuminousIntensityUnit, SolidAngleUnit>, LengthUnit> ICompositeUnit<IntermediateComposedUnit<LuminousIntensityUnit, SolidAngleUnit>, LengthUnit>.CreateFrom(IntermediateComposedUnit<LuminousIntensityUnit, SolidAngleUnit> unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        static ICompositeUnit<LuminousIntensityUnit, SolidAngleUnit, AreaUnit> ICompositeUnit<LuminousIntensityUnit, SolidAngleUnit, AreaUnit>.CreateFrom(LuminousIntensityUnit unit1, SolidAngleUnit unit2, AreaUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        static ICompositeUnit<IntermediateComposedUnit<LuminousIntensityUnit, SolidAngleUnit>, AreaUnit> ICompositeUnit<IntermediateComposedUnit<LuminousIntensityUnit, SolidAngleUnit>, AreaUnit>.CreateFrom(IntermediateComposedUnit<LuminousIntensityUnit, SolidAngleUnit> unit1, AreaUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        static ICompositeUnit<LuminousFluxUnit, AreaUnit> ICompositeUnit<LuminousFluxUnit, AreaUnit>.CreateFrom(LuminousFluxUnit unit1, AreaUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static ICompositeUnit<LuminousFluxUnit, LengthUnit> ICompositeUnit<LuminousFluxUnit, LengthUnit>.CreateFrom(LuminousFluxUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out LuminousIntensityUnit? unit1, [NotNullWhen(true)] out SolidAngleUnit? unit2, [NotNullWhen(true)] out LengthUnit? unit3)
        {
            return TryGetComponents<LuminousIntensityUnit, SolidAngleUnit, LengthUnit>(out unit1, out unit2, out unit3);
        }

        bool ICompositeUnit<IntermediateComposedUnit<LuminousIntensityUnit, SolidAngleUnit>, LengthUnit>.TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<LuminousIntensityUnit, SolidAngleUnit>? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            if (TryGetComponents<LuminousIntensityUnit, SolidAngleUnit, LengthUnit>(out var unit11, out var unit12, out unit2))
            {
                unit1 = new IntermediateComposedUnit<LuminousIntensityUnit, SolidAngleUnit>(unit11, unit12)!;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out LuminousIntensityUnit? unit1, [NotNullWhen(true)] out SolidAngleUnit? unit2, [NotNullWhen(true)] out AreaUnit? unit3)
        {
            return TryGetComponents<LuminousIntensityUnit, SolidAngleUnit, AreaUnit>(out unit1, out unit2, out unit3);
        }

        bool ICompositeUnit<IntermediateComposedUnit<LuminousIntensityUnit, SolidAngleUnit>, AreaUnit>.TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<LuminousIntensityUnit, SolidAngleUnit>? unit1, [NotNullWhen(true)] out AreaUnit? unit2)
        {
            if (TryGetComponents<LuminousIntensityUnit, SolidAngleUnit, AreaUnit>(out var unit11, out var unit12, out unit2))
            {
                unit1 = new IntermediateComposedUnit<LuminousIntensityUnit, SolidAngleUnit>(unit11, unit12)!;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out LuminousFluxUnit? unit1, [NotNullWhen(true)] out AreaUnit? unit2)
        {
            if (TryGetComponents<LuminousFluxUnit, AreaUnit>(out unit1, out unit2))
            {
                return true;
            }

            // Luminous flux per squared length (e.g. lm·m⁻²) is stored by its length component
            if (TryGetComponents<LuminousFluxUnit, LengthUnit>(out unit1, out LengthUnit? length))
            {
                unit2 = AreaUnit.CreateFrom(length);
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out LuminousFluxUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<LuminousFluxUnit, LengthUnit>(out unit1, out unit2);
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            LuminousIntensityUnit.IBaseLuminousIntensityUnits<CompositeIlluminanceUnitBuilder>,
            LuminousFluxUnit.IBaseLuminousFluxUnits<CompositeIlluminanceUnitFromLuminousFluxBuilder>
        {
            /// <inheritdoc />
            public CompositeIlluminanceUnitBuilder Candela => LuminousIntensityUnit.Candela.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeIlluminanceUnitBuilder Candlepower => LuminousIntensityUnit.Candlepower.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeIlluminanceUnitBuilder Hefnerkerze => LuminousIntensityUnit.Hefnerkerze.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeIlluminanceUnitFromLuminousFluxBuilder Lumen => LuminousFluxUnit.Lumen.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableIlluminanceUnits<out TCompositeUnit> :
            LuminousIntensityUnit.IPrefixableBaseLuminousIntensityUnits<CompositeIlluminanceUnitBuilder>,
            LuminousFluxUnit.IPrefixableBaseLuminousFluxUnits<CompositeIlluminanceUnitFromLuminousFluxBuilder>
        {

        }
    }
}
