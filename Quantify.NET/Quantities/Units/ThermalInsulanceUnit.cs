using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositeThermalInsulanceUnitFromAreaBuilder = Quantify.NET.Quantities.Units.TemperatureDifferenceUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.AreaUnit,
    Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
        Quantify.NET.Quantities.Units.AreaUnit,
        Quantify.NET.Quantities.Units.TemperatureDifferenceUnit,
        Quantify.NET.Quantities.Units.PowerUnit,
        Quantify.NET.Quantities.Units.PowerUnit.CompositeUnitBuilder<
            Quantify.NET.Quantities.Units.AreaUnit,
            Quantify.NET.Quantities.Units.TemperatureDifferenceUnit,
            Quantify.NET.Quantities.Units.ThermalInsulanceUnit>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Thermal insulance is the temperature difference required to drive one unit of heat flux.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record ThermalInsulanceUnit :
        ICompositeUnit<LengthUnit, TemperatureDifferenceUnit, PowerUnit>,
        ICompositeUnit<AreaUnit, TemperatureDifferenceUnit, PowerUnit>, AreaUnit.IStaticAreaUnits<CompositeThermalInsulanceUnitFromAreaBuilder>
    {
        /// <inheritdoc/>
        public static CompositeThermalInsulanceUnitFromAreaBuilder Acre { get; } = AreaUnit.Acre;

        /// <inheritdoc/>
        public static CompositeThermalInsulanceUnitFromAreaBuilder Are { get; } = AreaUnit.Are;

        /// <inheritdoc/>
        public static CompositeThermalInsulanceUnitFromAreaBuilder Barn { get; } = AreaUnit.Barn;

        /// <inheritdoc/>
        public static CompositeThermalInsulanceUnitFromAreaBuilder Decare { get; } = AreaUnit.Decare;

        /// <inheritdoc/>
        public static CompositeThermalInsulanceUnitFromAreaBuilder Hectare { get; } = AreaUnit.Hectare;

        /// <summary>Meter, to be followed by Squared.</summary>
        public static LengthSquaredBuilder Meter { get; } = new(LengthUnit.Meter);

        /// <summary>Parsec, to be followed by Squared.</summary>
        public static LengthSquaredBuilder Parsec { get; } = new(LengthUnit.Parsec);

        /// <summary>Angstrom, to be followed by Squared.</summary>
        public static LengthSquaredBuilder Angstrom { get; } = new(LengthUnit.Angstrom);

        /// <summary>Mile, to be followed by Squared.</summary>
        public static LengthSquaredBuilder Mile { get; } = new(LengthUnit.Mile);

        /// <summary>Furlong, to be followed by Squared.</summary>
        public static LengthSquaredBuilder Furlong { get; } = new(LengthUnit.Furlong);

        /// <summary>Chain, to be followed by Squared.</summary>
        public static LengthSquaredBuilder Chain { get; } = new(LengthUnit.Chain);

        /// <summary>Rod, to be followed by Squared.</summary>
        public static LengthSquaredBuilder Rod { get; } = new(LengthUnit.Rod);

        /// <summary>Pole, to be followed by Squared.</summary>
        public static LengthSquaredBuilder Pole { get; } = new(LengthUnit.Pole);

        /// <summary>Perch, to be followed by Squared.</summary>
        public static LengthSquaredBuilder Perch { get; } = new(LengthUnit.Perch);

        /// <summary>Fathom, to be followed by Squared.</summary>
        public static LengthSquaredBuilder Fathom { get; } = new(LengthUnit.Fathom);

        /// <summary>League, to be followed by Squared.</summary>
        public static LengthSquaredBuilder League { get; } = new(LengthUnit.League);

        /// <summary>Yard, to be followed by Squared.</summary>
        public static LengthSquaredBuilder Yard { get; } = new(LengthUnit.Yard);

        /// <summary>Foot, to be followed by Squared.</summary>
        public static LengthSquaredBuilder Foot { get; } = new(LengthUnit.Foot);

        /// <summary>Hand, to be followed by Squared.</summary>
        public static LengthSquaredBuilder Hand { get; } = new(LengthUnit.Hand);

        /// <summary>Inch, to be followed by Squared.</summary>
        public static LengthSquaredBuilder Inch { get; } = new(LengthUnit.Inch);

        /// <summary>NauticalMile, to be followed by Squared.</summary>
        public static LengthSquaredBuilder NauticalMile { get; } = new(LengthUnit.NauticalMile);

        /// <summary>LightYear, to be followed by Squared.</summary>
        public static LengthSquaredBuilder LightYear { get; } = new(LengthUnit.LightYear);

        /// <summary>AstronomicalUnit, to be followed by Squared.</summary>
        public static LengthSquaredBuilder AstronomicalUnit { get; } = new(LengthUnit.AstronomicalUnit);

        /// <summary>
        /// A builder step that turns a length unit into an area unit through Squared.
        /// </summary>
        public sealed class LengthSquaredBuilder
        {
            private readonly LengthUnit _length;

            internal LengthSquaredBuilder(LengthUnit length)
            {
                _length = length;
            }

            /// <summary>
            /// Squares the length unit, continuing the thermal insulance unit chain.
            /// </summary>
            public CompositeThermalInsulanceUnitFromAreaBuilder Squared => AreaUnit.CreateFrom(_length);

            /// <summary>
            /// Creates a squared-length builder from a length unit.
            /// </summary>
            /// <param name="unit">The length unit used to initialize the squared-length builder.</param>
            public static implicit operator LengthSquaredBuilder(LengthUnit unit)
            {
                return new LengthSquaredBuilder(unit);
            }
        }

        /// <inheritdoc />
        public static ThermalInsulanceUnit SIBaseUnit { get; } = Meter.Squared.Kelvin.Per.Watt;

        /// <inheritdoc />
        public static ThermalInsulanceUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: -1, time: 3, temperature: 1);

        /// <summary>
        /// Creates a new thermal insulance unit from the given length (interpreted as length squared), temperature difference and power units.
        /// </summary>
        public static ThermalInsulanceUnit CreateFrom(LengthUnit length, TemperatureDifferenceUnit temperature, PowerUnit power)
        {
            return GetOrAddComposite(length, temperature, power, static (component1, component2, component3) =>
            {
                return CreateFrom(AreaUnit.CreateFrom(component1), component2, component3);
            });
        }

        /// <summary>
        /// Creates a new thermal insulance unit from the given area, temperature difference and power units.
        /// </summary>
        public static ThermalInsulanceUnit CreateFrom(AreaUnit area, TemperatureDifferenceUnit temperature, PowerUnit power)
        {
            return GetOrAddComposite(area, temperature, power, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}.{component2.Abbreviation}.{component3.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).And(component2).Per(component3).Build(unitName => new ThermalInsulanceUnit(
                        abr,
                        unitName,
                        component1.FactorToBase * component2.FactorToBase / component3.FactorToBase,
                        false)));
            });
        }

        static ICompositeUnit<AreaUnit, TemperatureDifferenceUnit, PowerUnit> ICompositeUnit<AreaUnit, TemperatureDifferenceUnit, PowerUnit>.CreateFrom(AreaUnit unit1, TemperatureDifferenceUnit unit2, PowerUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        static ICompositeUnit<IntermediateComposedUnit<AreaUnit, TemperatureDifferenceUnit>, PowerUnit> ICompositeUnit<IntermediateComposedUnit<AreaUnit, TemperatureDifferenceUnit>, PowerUnit>.CreateFrom(IntermediateComposedUnit<AreaUnit, TemperatureDifferenceUnit> unit1, PowerUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out AreaUnit? unit1, [NotNullWhen(true)] out TemperatureDifferenceUnit? unit2, [NotNullWhen(true)] out PowerUnit? unit3)
        {
            return TryGetComponents<AreaUnit, TemperatureDifferenceUnit, PowerUnit>(out unit1, out unit2, out unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<AreaUnit, TemperatureDifferenceUnit>? unit1, [NotNullWhen(true)] out PowerUnit? unit2)
        {
            if (TryGetComponents<AreaUnit, TemperatureDifferenceUnit, PowerUnit>(out var area, out var temperature, out unit2))
            {
                unit1 = new IntermediateComposedUnit<AreaUnit, TemperatureDifferenceUnit>(area, temperature);
                return true;
            }

            unit1 = null;
            return false;
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            AreaUnit.IBaseAreaUnits<CompositeThermalInsulanceUnitFromAreaBuilder>,
            LengthUnit.IBaseLengthUnits<LengthSquaredBuilder>
        {
            /// <inheritdoc/>
            public CompositeThermalInsulanceUnitFromAreaBuilder Acre => AreaUnit.Acre.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeThermalInsulanceUnitFromAreaBuilder Are => AreaUnit.Are.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeThermalInsulanceUnitFromAreaBuilder Barn => AreaUnit.Barn.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeThermalInsulanceUnitFromAreaBuilder Decare => AreaUnit.Decare.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeThermalInsulanceUnitFromAreaBuilder Hectare => AreaUnit.Hectare.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public LengthSquaredBuilder Angstrom => LengthUnit.Angstrom.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public LengthSquaredBuilder Mile => LengthUnit.Mile.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public LengthSquaredBuilder Furlong => LengthUnit.Furlong.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public LengthSquaredBuilder Chain => LengthUnit.Chain.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public LengthSquaredBuilder Rod => LengthUnit.Rod.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public LengthSquaredBuilder Pole => LengthUnit.Pole.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public LengthSquaredBuilder Perch => LengthUnit.Perch.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public LengthSquaredBuilder Fathom => LengthUnit.Fathom.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public LengthSquaredBuilder League => LengthUnit.League.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public LengthSquaredBuilder Yard => LengthUnit.Yard.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public LengthSquaredBuilder Foot => LengthUnit.Foot.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public LengthSquaredBuilder Hand => LengthUnit.Hand.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public LengthSquaredBuilder Inch => LengthUnit.Inch.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public LengthSquaredBuilder NauticalMile => LengthUnit.NauticalMile.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public LengthSquaredBuilder LightYear => LengthUnit.LightYear.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public LengthSquaredBuilder AstronomicalUnit => LengthUnit.AstronomicalUnit.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public LengthSquaredBuilder Meter => LengthUnit.Meter.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public LengthSquaredBuilder Parsec => LengthUnit.Parsec.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixableThermalInsulanceUnits<out TCompositeUnit> :
            LengthUnit.IPrefixableBaseLengthUnits<LengthSquaredBuilder>,
            AreaUnit.IPrefixableBaseAreaUnits<CompositeThermalInsulanceUnitFromAreaBuilder>
        {
        }

        static ICompositeUnit<IntermediateComposedUnit<LengthUnit, TemperatureDifferenceUnit>, PowerUnit> ICompositeUnit<IntermediateComposedUnit<LengthUnit, TemperatureDifferenceUnit>, PowerUnit>.CreateFrom(
            IntermediateComposedUnit<LengthUnit, TemperatureDifferenceUnit> unit1,
            PowerUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        static ICompositeUnit<LengthUnit, TemperatureDifferenceUnit, PowerUnit> ICompositeUnit<LengthUnit, TemperatureDifferenceUnit, PowerUnit>.CreateFrom(LengthUnit unit1, TemperatureDifferenceUnit unit2, PowerUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out LengthUnit? unit1, [NotNullWhen(true)] out TemperatureDifferenceUnit? unit2, [NotNullWhen(true)] out PowerUnit? unit3)
        {
            return TryGetComponents<LengthUnit, TemperatureDifferenceUnit, PowerUnit>(out unit1, out unit2, out unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<LengthUnit, TemperatureDifferenceUnit>? unit1, [NotNullWhen(true)] out PowerUnit? unit2)
        {
            if (TryGetComponents<LengthUnit, TemperatureDifferenceUnit, PowerUnit>(out var unit11, out var unit12, out unit2))
            {
                unit1 = (IntermediateComposedUnit<LengthUnit, TemperatureDifferenceUnit>?)IntermediateComposedUnit<LengthUnit, TemperatureDifferenceUnit>.CreateFrom(unit11, unit12)!;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }
    }
}
