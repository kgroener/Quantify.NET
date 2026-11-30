using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;
using CompositeCompressibilityUnitFromAreaBuilder =
    Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.AreaUnit,
    Quantify.NET.Quantities.Units.ForceUnit,
    Quantify.NET.Quantities.Units.ForceUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.AreaUnit,
        Quantify.NET.Quantities.Units.CompressibilityUnit>>;

using CompositeCompressibilityUnitBuilder = Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.TimeUnit,
            Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
                Quantify.NET.Quantities.Units.LengthUnit,
                Quantify.NET.Quantities.Units.TimeUnit,
                Quantify.NET.Quantities.Units.MassUnit,
                Quantify.NET.Quantities.Units.MassUnit.CompositeUnitBuilder<
                    Quantify.NET.Quantities.Units.LengthUnit,
                    Quantify.NET.Quantities.Units.TimeUnit,
                    Quantify.NET.Quantities.Units.CompressibilityUnit>>>>;

using Quantify.NET.Quantities.Units.Base;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Compressibility is a measure of the relative volume change of a fluid or solid as a response to a pressure change.
    /// </summary>
    [GeneratedUnit]
    public partial record CompressibilityUnit :
        ICompositeUnit<AreaUnit, ForceUnit>, ICompositeUnit<LengthUnit, ForceUnit>, AreaUnit.IStaticAreaUnits<CompositeCompressibilityUnitFromAreaBuilder>,
        ICompositeUnit<LengthUnit, TimeUnit, MassUnit>, LengthUnit.IStaticLengthUnits<CompositeCompressibilityUnitBuilder>,
        ICompositeUnit<None, PressureUnit>
    {
        /// <summary>
        /// Starts creating a new compressibility unit
        /// </summary>
        public static PressureUnit.CompositeUnitBuilder<None, CompressibilityUnit> Per { get; } = PressureUnit.CompositeUnitBuilder<None, CompressibilityUnit>.Create(None.SIBaseUnit);

        /// <inheritdoc />
        public static CompositeCompressibilityUnitFromAreaBuilder Are { get; } = AreaUnit.Are;

        /// <inheritdoc />
        public static CompositeCompressibilityUnitFromAreaBuilder Barn { get; } = AreaUnit.Barn;

        /// <inheritdoc />
        public static CompositeCompressibilityUnitFromAreaBuilder Acre { get; } = AreaUnit.Acre;

        /// <inheritdoc />
        public static CompositeCompressibilityUnitFromAreaBuilder Decare { get; } = AreaUnit.Decare;

        /// <inheritdoc />
        public static CompositeCompressibilityUnitFromAreaBuilder Hectare { get; } = AreaUnit.Hectare;

        /// <inheritdoc />
        public static CompositeCompressibilityUnitBuilder Meter { get; } = LengthUnit.Meter;

        /// <inheritdoc />
        public static CompositeCompressibilityUnitBuilder Parsec { get; } = LengthUnit.Parsec;

        /// <inheritdoc />
        public static CompositeCompressibilityUnitBuilder Angstrom { get; } = LengthUnit.Angstrom;

        /// <inheritdoc />
        public static CompositeCompressibilityUnitBuilder Mile { get; } = LengthUnit.Mile;

        /// <inheritdoc />
        public static CompositeCompressibilityUnitBuilder Furlong { get; } = LengthUnit.Furlong;

        /// <inheritdoc />
        public static CompositeCompressibilityUnitBuilder Chain { get; } = LengthUnit.Chain;

        /// <inheritdoc />
        public static CompositeCompressibilityUnitBuilder Rod { get; } = LengthUnit.Rod;

        /// <inheritdoc />
        public static CompositeCompressibilityUnitBuilder Pole { get; } = LengthUnit.Pole;

        /// <inheritdoc />
        public static CompositeCompressibilityUnitBuilder Perch { get; } = LengthUnit.Perch;

        /// <inheritdoc />
        public static CompositeCompressibilityUnitBuilder Fathom { get; } = LengthUnit.Fathom;

        /// <inheritdoc />
        public static CompositeCompressibilityUnitBuilder League { get; } = LengthUnit.League;

        /// <inheritdoc />
        public static CompositeCompressibilityUnitBuilder Yard { get; } = LengthUnit.Yard;

        /// <inheritdoc />
        public static CompositeCompressibilityUnitBuilder Foot { get; } = LengthUnit.Foot;

        /// <inheritdoc />
        public static CompositeCompressibilityUnitBuilder Hand { get; } = LengthUnit.Hand;

        /// <inheritdoc />
        public static CompositeCompressibilityUnitBuilder Inch { get; } = LengthUnit.Inch;

        /// <inheritdoc />
        public static CompositeCompressibilityUnitBuilder NauticalMile { get; } = LengthUnit.NauticalMile;

        /// <inheritdoc />
        public static CompositeCompressibilityUnitBuilder LightYear { get; } = LengthUnit.LightYear;

        /// <inheritdoc />
        public static CompositeCompressibilityUnitBuilder AstronomicalUnit { get; } = LengthUnit.AstronomicalUnit;

        /// <inheritdoc />
        public static CompressibilityUnit SIBaseUnit { get; } = Meter.Second.Squared.Per.Kilo.Gram;
        /// <inheritdoc />
        public static CompressibilityUnit BaseUnit { get; } = Per.Pascal;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: -1, length: 1, time: 2);

        /// <summary>
        /// Creates a new compressibility unit from the specified pressure unit
        /// </summary>
        /// <param name="pressure"></param>
        /// <returns></returns>
        public static CompressibilityUnit CreateFrom(PressureUnit pressure)
        {
            if (pressure.TryGetComponents(out ForceUnit? force, out AreaUnit? area))
            {
                return CreateFrom(area, force);
            }

            if (pressure.TryGetComponents(out MassUnit? mass, out LengthUnit? length, out TimeUnit? time))
            {
                return CreateFrom(length, time, mass);
            }

            var abbreviation = $"{pressure.Abbreviation}⁻¹";

            return GetOrAdd(abbreviation,
                abr => UnitName.Per(pressure).Build(unitName => new CompressibilityUnit(
                    abr,
                    unitName,
                    1 / pressure.FactorToBase,
                    false)));
        }

        /// <summary>
        /// Creates a new compressibility unit from the specified area and force units
        /// </summary>
        /// <param name="area"></param>
        /// <param name="force"></param>
        /// <returns></returns>
        public static CompressibilityUnit CreateFrom(AreaUnit area, ForceUnit force)
        {
            return GetOrAddComposite(area, force, static (areaUnit, forceUnit) =>
            {
                var abbreviation = $"{areaUnit.Abbreviation}.{forceUnit.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation,
                        abr => UnitName.Of(areaUnit).Per(forceUnit).Build(unitName => new CompressibilityUnit(
                        abr,
                        unitName,
                        areaUnit.FactorToBase / forceUnit.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        /// Creates a new compressibility unit from the specified length and force units
        /// </summary>
        /// <param name="length"></param>
        /// <param name="force"></param>
        /// <returns></returns>
        public static CompressibilityUnit CreateFrom(LengthUnit length, ForceUnit force)
        {
            return GetOrAddComposite(length, force, static (lengthUnit, forceUnit) => CreateFrom(AreaUnit.CreateFrom(lengthUnit), forceUnit));
        }

        /// <summary>
        /// Creates a new compressibility unit from the specified length, time and mass units
        /// </summary>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <param name="mass"></param>
        /// <returns></returns>
        public static CompressibilityUnit CreateFrom(LengthUnit length, TimeUnit time, MassUnit mass)
        {
            return GetOrAddComposite(length, time, mass, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}.{component2.Abbreviation}².{component3.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation,
                    abr => UnitName.Of(component1).And(component2, 2).Per(component3).Build(unitName => new CompressibilityUnit(
                        abr,
                        unitName,
                        component1.FactorToBase * component2.FactorToBase * component2.FactorToBase / component3.FactorToBase,
                        false)));
            });
        }

        static ICompositeUnit<LengthUnit, ForceUnit> ICompositeUnit<LengthUnit, ForceUnit>.CreateFrom(LengthUnit unit1, ForceUnit unit2)
        {
            return CreateFrom(AreaUnit.CreateFrom(unit1), unit2);
        }

        static ICompositeUnit<AreaUnit, ForceUnit> ICompositeUnit<AreaUnit, ForceUnit>.CreateFrom(AreaUnit unit1, ForceUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static ICompositeUnit<LengthUnit, TimeUnit, MassUnit> ICompositeUnit<LengthUnit, TimeUnit, MassUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2, MassUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        static ICompositeUnit<IntermediateComposedUnit<LengthUnit, TimeUnit>, MassUnit> ICompositeUnit<IntermediateComposedUnit<LengthUnit, TimeUnit>, MassUnit>.CreateFrom(IntermediateComposedUnit<LengthUnit, TimeUnit> unit1, MassUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        static ICompositeUnit<None, PressureUnit> ICompositeUnit<None, PressureUnit>.CreateFrom(None unit1, PressureUnit unit2)
        {
            return CreateFrom(unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out LengthUnit? unit1, [NotNullWhen(true)] out ForceUnit? unit2)
        {
            return TryGetComponents<LengthUnit, ForceUnit>(out unit1, out unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out AreaUnit? unit1, [NotNullWhen(true)] out ForceUnit? unit2)
        {
            return TryGetComponents<AreaUnit, ForceUnit>(out unit1, out unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out LengthUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2, [NotNullWhen(true)] out MassUnit? unit3)
        {
            return TryGetComponents<LengthUnit, TimeUnit, MassUnit>(out unit1, out unit2, out unit3);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<LengthUnit, TimeUnit>? unit1, [NotNullWhen(true)] out MassUnit? unit2)
        {
            if (TryGetComponents<LengthUnit, TimeUnit, MassUnit>(out var length, out var time, out unit2))
            {
                unit1 = new IntermediateComposedUnit<LengthUnit, TimeUnit>(length, time);
                return true;
            }

            unit1 = null;
            return false;
        }

        /// <summary>
        /// Tries to get the pressure component of this compressibility unit
        /// </summary>
        /// <param name="unit1"></param>
        /// <returns></returns>
        public bool TryGetPressureComponent([NotNullWhen(true)] out PressureUnit? unit1)
        {
            return TryGetComponents<None, PressureUnit>(out _, out unit1);
        }

        bool ICompositeUnit<None, PressureUnit>.TryGetComponents([NotNullWhen(true)] out None? unit1, [NotNullWhen(true)] out PressureUnit? unit2)
        {
            return TryGetComponents(out unit1, out unit2);
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            LengthUnit.IBaseLengthUnits<CompositeCompressibilityUnitBuilder>,
            AreaUnit.IBaseAreaUnits<CompositeCompressibilityUnitFromAreaBuilder>
        {
            /// <inheritdoc />
            public CompositeCompressibilityUnitFromAreaBuilder Acre => AreaUnit.Acre.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeCompressibilityUnitFromAreaBuilder Decare => AreaUnit.Decare.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeCompressibilityUnitFromAreaBuilder Hectare => AreaUnit.Hectare.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeCompressibilityUnitFromAreaBuilder Are => AreaUnit.Are.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeCompressibilityUnitFromAreaBuilder Barn => AreaUnit.Barn.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeCompressibilityUnitBuilder Angstrom => LengthUnit.Angstrom.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeCompressibilityUnitBuilder Mile => LengthUnit.Mile.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeCompressibilityUnitBuilder Furlong => LengthUnit.Furlong.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeCompressibilityUnitBuilder Chain => LengthUnit.Chain.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeCompressibilityUnitBuilder Rod => LengthUnit.Rod.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeCompressibilityUnitBuilder Pole => LengthUnit.Pole.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeCompressibilityUnitBuilder Perch => LengthUnit.Perch.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeCompressibilityUnitBuilder Fathom => LengthUnit.Fathom.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeCompressibilityUnitBuilder League => LengthUnit.League.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeCompressibilityUnitBuilder Yard => LengthUnit.Yard.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeCompressibilityUnitBuilder Foot => LengthUnit.Foot.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeCompressibilityUnitBuilder Hand => LengthUnit.Hand.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeCompressibilityUnitBuilder Inch => LengthUnit.Inch.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeCompressibilityUnitBuilder NauticalMile => LengthUnit.NauticalMile.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeCompressibilityUnitBuilder LightYear => LengthUnit.LightYear.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeCompressibilityUnitBuilder AstronomicalUnit => LengthUnit.AstronomicalUnit.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeCompressibilityUnitBuilder Meter => LengthUnit.Meter.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeCompressibilityUnitBuilder Parsec => LengthUnit.Parsec.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixableCompressibilityUnits<out TCompositeUnit> :
            LengthUnit.IPrefixableBaseLengthUnits<CompositeCompressibilityUnitBuilder>,
            AreaUnit.IPrefixableBaseAreaUnits<CompositeCompressibilityUnitFromAreaBuilder>

        {

        }
    }
}
