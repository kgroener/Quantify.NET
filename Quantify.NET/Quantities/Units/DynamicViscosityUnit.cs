using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;

using CompositeDynamicViscosityUnitBuilder = Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.PressureUnit,
    Quantify.NET.Quantities.Units.DynamicViscosityUnit>;

using CompositeDynamicViscosityUnitFromBaseUnitsBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.MassUnit,
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
           Quantify.NET.Quantities.Units.MassUnit,
           Quantify.NET.Quantities.Units.LengthUnit,
           Quantify.NET.Quantities.Units.DynamicViscosityUnit>>>;

using CompositeDynamicViscosityUnitFromForceBuilder =
    Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.ForceUnit,
        Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
            Quantify.NET.Quantities.Units.ForceUnit,
            Quantify.NET.Quantities.Units.TimeUnit,
            Quantify.NET.Quantities.Units.AreaUnit,
            Quantify.NET.Quantities.Units.AreaUnit.CompositeAreaBuilder<
                Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
                    Quantify.NET.Quantities.Units.ForceUnit,
                    Quantify.NET.Quantities.Units.TimeUnit>,
                Quantify.NET.Quantities.Units.DynamicViscosityUnit>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Dynamic viscosity is a measure of a fluid's resistance to deformation.
    /// </summary>
    [GeneratedUnit]
    public partial record DynamicViscosityUnit :
        ICompositeUnit<ForceUnit, TimeUnit, LengthUnit>,
        ICompositeUnit<ForceUnit, TimeUnit, AreaUnit>, ForceUnit.IStaticForceUnits<CompositeDynamicViscosityUnitFromForceBuilder>,
        ICompositeUnit<PressureUnit, TimeUnit>, PressureUnit.IStaticPressureUnits<CompositeDynamicViscosityUnitBuilder>,
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit>, MassUnit.IStaticMassUnits<CompositeDynamicViscosityUnitFromBaseUnitsBuilder>
    {

        /// <summary>
        /// Poise is a unit of dynamic viscosity in the CGS system of units. It is defined as one dyne-second per square centimeter (1 P = 0.1 Pa·s).  It is named after Jean Léonard Marie Poiseuille, known for the Hagen–Poiseuille equation.
        /// </summary>
        [Prefixable]
        public static DynamicViscosityUnit Poise { get; } = new ("P", "poise", 0.1, true);

        /// <inheritdoc/>
        public static CompositeDynamicViscosityUnitFromForceBuilder Dyne { get; } = ForceUnit.Dyne;

        /// <inheritdoc/>
        public static CompositeDynamicViscosityUnitFromForceBuilder GramForce { get; } = ForceUnit.GramForce;

        /// <inheritdoc/>
        public static CompositeDynamicViscosityUnitFromForceBuilder Newton { get; } = ForceUnit.Newton;

        /// <inheritdoc/>
        public static CompositeDynamicViscosityUnitFromForceBuilder Pond { get; } = ForceUnit.Pond;

        /// <inheritdoc/>
        public static CompositeDynamicViscosityUnitFromForceBuilder Sthène { get; } = ForceUnit.Sthène;

        /// <inheritdoc/>
        public static CompositeDynamicViscosityUnitFromForceBuilder TonForce { get; } = ForceUnit.TonForce;

        /// <inheritdoc/>
        public static CompositeDynamicViscosityUnitFromForceBuilder Kip { get; } = ForceUnit.Kip;

        /// <inheritdoc/>
        public static CompositeDynamicViscosityUnitFromForceBuilder Poundal { get; } = ForceUnit.Poundal;

        /// <inheritdoc/>
        public static CompositeDynamicViscosityUnitFromForceBuilder PoundForce { get; } = ForceUnit.PoundForce;

        /// <inheritdoc/>
        public static CompositeDynamicViscosityUnitBuilder Pascal { get; } = PressureUnit.Pascal;

        /// <inheritdoc/>
        public static CompositeDynamicViscosityUnitBuilder Bar { get; } = PressureUnit.Bar;

        /// <inheritdoc/>
        public static CompositeDynamicViscosityUnitBuilder MeterWater { get; } = PressureUnit.MeterWater;

        /// <inheritdoc/>
        public static CompositeDynamicViscosityUnitBuilder MeterMercury { get; } = PressureUnit.MeterMercury;

        /// <inheritdoc/>
        public static CompositeDynamicViscosityUnitBuilder Torr { get; } = PressureUnit.Torr;

        /// <inheritdoc/>
        public static CompositeDynamicViscosityUnitBuilder Atmosphere { get; } = PressureUnit.Atmosphere;

        /// <inheritdoc/>
        public static CompositeDynamicViscosityUnitBuilder PSI { get; } = PressureUnit.PSI;

        /// <inheritdoc/>
        public static CompositeDynamicViscosityUnitBuilder InchWater { get; } = PressureUnit.InchWater;

        /// <inheritdoc/>
        public static CompositeDynamicViscosityUnitBuilder InchMercury { get; } = PressureUnit.InchMercury;

        /// <inheritdoc/>
        public static CompositeDynamicViscosityUnitBuilder FootWater { get; } = PressureUnit.FootWater;

        /// <inheritdoc/>
        public static CompositeDynamicViscosityUnitBuilder FootMercury { get; } = PressureUnit.FootMercury;

        /// <inheritdoc/>
        public static CompositeDynamicViscosityUnitFromBaseUnitsBuilder Gram { get; } = MassUnit.Gram;

        /// <inheritdoc/>
        public static CompositeDynamicViscosityUnitFromBaseUnitsBuilder Ton { get; } = MassUnit.Ton;

        /// <inheritdoc/>
        public static CompositeDynamicViscosityUnitFromBaseUnitsBuilder Pound { get; } = MassUnit.Pound;

        /// <inheritdoc/>
        public static CompositeDynamicViscosityUnitFromBaseUnitsBuilder Ounce { get; } = MassUnit.Ounce;

        /// <inheritdoc/>
        public static DynamicViscosityUnit SIBaseUnit { get; } = Kilo.Gram.Per.Meter.Second;

        /// <inheritdoc/>
        public static DynamicViscosityUnit BaseUnit { get; } = Pascal.Second;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(mass: 1, length: -1, time: -1);

        /// <summary>
        /// Creates a new dynamic viscosity unit from the given pressure and time units.
        /// </summary>
        /// <param name="pressure"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static DynamicViscosityUnit CreateFrom(PressureUnit pressure, TimeUnit time)
        {
            return GetOrAddComposite(pressure, time, static (pressureUnit, timeUnit) =>
            {
                if (pressureUnit.TryGetComponents(out ForceUnit? force, out AreaUnit? area))
                {
                    return CreateFrom(force, timeUnit, area);
                }

                if (pressureUnit.TryGetComponents(out MassUnit? mass, out LengthUnit? length, out _))
                {
                    return CreateFrom(mass, length, timeUnit);
                }

                var abbreviation = $"{pressureUnit.Abbreviation}·{timeUnit.Abbreviation}";
                return GetOrAdd(abbreviation, abr => UnitName.Of(pressureUnit).And(timeUnit).Build(unitName => new DynamicViscosityUnit(
                    abr,
                    unitName,
                    pressureUnit.FactorToBase * timeUnit.FactorToBase,
                    false)));
            });
        }

        /// <summary>
        /// Creates a new dynamic viscosity unit from the given mass, length and time units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static DynamicViscosityUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(mass, length, time, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}⁻¹·{component3.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation, abr => UnitName.Of(component1).Per(component2).And(component3).Build(unitName => new DynamicViscosityUnit(
                    abr,
                    unitName,
                    component1.FactorToBase / (component2.FactorToBase * component3.FactorToBase),
                    false)));
            });
        }

        /// <summary>
        /// Creates a new dynamic viscosity unit from the given force, time and area units.
        /// </summary>
        /// <param name="force"></param>
        /// <param name="time"></param>
        /// <param name="area"></param>
        /// <returns></returns>
        public static DynamicViscosityUnit CreateFrom(ForceUnit force, TimeUnit time, AreaUnit area)
        {
            return GetOrAddComposite(force, time, area, static (component1, component2, component3) =>
            {
                if (component3.TryGetLengthComponent(out LengthUnit? length))
                {
                    return CreateFrom(component1, component2, length);
                }

                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}·{component3.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation, abr => UnitName.Of(component1).And(component2).Per(component3).Build(unitName => new DynamicViscosityUnit(
                    abr,
                    unitName,
                    component1.FactorToBase * component2.FactorToBase / component3.FactorToBase,
                    false)));
            });
        }

        /// <summary>
        /// Creates a new dynamic viscosity unit from the given force, time and length units.
        /// </summary>
        /// <param name="force"></param>
        /// <param name="time"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static DynamicViscosityUnit CreateFrom(ForceUnit force, TimeUnit time, LengthUnit length)
        {
            return GetOrAddComposite(force, time, length, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}·{component3.Abbreviation}⁻²";
                return GetOrAdd(abbreviation, abr => UnitName.Of(component1).And(component2).Per(component3, 2).Build(unitName => new DynamicViscosityUnit(
                    abr,
                    unitName,
                    component1.FactorToBase * component2.FactorToBase / (component3.FactorToBase * component3.FactorToBase),
                    false)));
            });
        }

        static ICompositeUnit<PressureUnit, TimeUnit> ICompositeUnit<PressureUnit, TimeUnit>.CreateFrom(PressureUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static ICompositeUnit<MassUnit, LengthUnit, TimeUnit> ICompositeUnit<MassUnit, LengthUnit, TimeUnit>.CreateFrom(MassUnit unit1, LengthUnit unit2, TimeUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        static ICompositeUnit<ForceUnit, TimeUnit, AreaUnit> ICompositeUnit<ForceUnit, TimeUnit, AreaUnit>.CreateFrom(ForceUnit unit1, TimeUnit unit2, AreaUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }
        static ICompositeUnit<ForceUnit, TimeUnit, LengthUnit> ICompositeUnit<ForceUnit, TimeUnit, LengthUnit>.CreateFrom(ForceUnit unit1, TimeUnit unit2, LengthUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }
        static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit> ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit>.CreateFrom(IntermediateComposedUnit<MassUnit, LengthUnit> unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }
        static ICompositeUnit<IntermediateComposedUnit<ForceUnit, TimeUnit>, AreaUnit> ICompositeUnit<IntermediateComposedUnit<ForceUnit, TimeUnit>, AreaUnit>.CreateFrom(IntermediateComposedUnit<ForceUnit, TimeUnit> unit1, AreaUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }
        static ICompositeUnit<IntermediateComposedUnit<ForceUnit, TimeUnit>, LengthUnit> ICompositeUnit<IntermediateComposedUnit<ForceUnit, TimeUnit>, LengthUnit>.CreateFrom(IntermediateComposedUnit<ForceUnit, TimeUnit> unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out PressureUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<PressureUnit, TimeUnit>(out unit1, out unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3)
        {
            return TryGetComponents<MassUnit, LengthUnit, TimeUnit>(out unit1, out unit2, out unit3);
        }

        bool ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit>.TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, LengthUnit>? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            if (TryGetComponents(out MassUnit? massUnit, out LengthUnit? lengthUnit, out unit2))
            {
                unit1 = new IntermediateComposedUnit<MassUnit, LengthUnit>(massUnit, lengthUnit);
                return true;
            }

            unit1 = null;
            return false;
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out ForceUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2, [NotNullWhen(true)] out AreaUnit? unit3)
        {
            if (TryGetComponents<ForceUnit, TimeUnit, AreaUnit>(out unit1, out unit2, out unit3))
            {
                return true;
            }

            // Force-time per squared length (e.g. gf·s·cm⁻²) is stored by its length component
            if (TryGetComponents<ForceUnit, TimeUnit, LengthUnit>(out unit1, out unit2, out LengthUnit? length))
            {
                unit3 = AreaUnit.CreateFrom(length);
                return true;
            }

            unit1 = null;
            unit2 = null;
            unit3 = null;
            return false;
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<ForceUnit, TimeUnit>? unit1, [NotNullWhen(true)] out AreaUnit? unit2)
        {
            if (TryGetComponents(out ForceUnit? forceUnit, out TimeUnit? timeUnit, out unit2))
            {
                unit1 = new IntermediateComposedUnit<ForceUnit, TimeUnit>(forceUnit, timeUnit);
                return true;
            }

            unit1 = null;
            return false;
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out ForceUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2, [NotNullWhen(true)] out LengthUnit? unit3)
        {
            return TryGetComponents<ForceUnit, TimeUnit, LengthUnit>(out unit1, out unit2, out unit3);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<ForceUnit, TimeUnit>? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            if (TryGetComponents<ForceUnit, TimeUnit, LengthUnit>(out ForceUnit? forceUnit, out TimeUnit? timeUnit, out unit2))
            {
                unit1 = new IntermediateComposedUnit<ForceUnit, TimeUnit>(forceUnit, timeUnit);
                return true;
            }

            unit1 = null;
            return false;
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            ForceUnit.IBaseForceUnits<CompositeDynamicViscosityUnitFromForceBuilder>,
            PressureUnit.IBasePressureUnits<CompositeDynamicViscosityUnitBuilder>,
            MassUnit.IBaseMassUnits<CompositeDynamicViscosityUnitFromBaseUnitsBuilder>
        {
            /// <inheritdoc/>
            public CompositeDynamicViscosityUnitBuilder Torr => PressureUnit.Torr.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDynamicViscosityUnitBuilder Atmosphere => PressureUnit.Atmosphere.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDynamicViscosityUnitBuilder PSI => PressureUnit.PSI.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDynamicViscosityUnitBuilder InchWater => PressureUnit.InchWater.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDynamicViscosityUnitBuilder InchMercury => PressureUnit.InchMercury.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDynamicViscosityUnitBuilder Pascal => PressureUnit.Pascal.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDynamicViscosityUnitBuilder Bar => PressureUnit.Bar.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDynamicViscosityUnitBuilder MeterWater => PressureUnit.MeterWater.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDynamicViscosityUnitBuilder MeterMercury => PressureUnit.MeterMercury.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDynamicViscosityUnitBuilder FootWater => PressureUnit.FootWater.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDynamicViscosityUnitBuilder FootMercury => PressureUnit.FootMercury.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDynamicViscosityUnitFromBaseUnitsBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDynamicViscosityUnitFromBaseUnitsBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDynamicViscosityUnitFromBaseUnitsBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDynamicViscosityUnitFromBaseUnitsBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDynamicViscosityUnitFromForceBuilder Kip => ForceUnit.Kip.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDynamicViscosityUnitFromForceBuilder Poundal => ForceUnit.Poundal.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDynamicViscosityUnitFromForceBuilder PoundForce => ForceUnit.PoundForce.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDynamicViscosityUnitFromForceBuilder Dyne => ForceUnit.Dyne.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDynamicViscosityUnitFromForceBuilder GramForce => ForceUnit.GramForce.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDynamicViscosityUnitFromForceBuilder Newton => ForceUnit.Newton.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDynamicViscosityUnitFromForceBuilder Pond => ForceUnit.Pond.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDynamicViscosityUnitFromForceBuilder Sthène => ForceUnit.Sthène.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeDynamicViscosityUnitFromForceBuilder TonForce => ForceUnit.TonForce.GetPrefixedUnit(_prefix);

        }

        partial interface IPrefixableDynamicViscosityUnits<out TCompositeUnit> :
            ForceUnit.IPrefixableBaseForceUnits<CompositeDynamicViscosityUnitFromForceBuilder>,
            PressureUnit.IPrefixableBasePressureUnits<CompositeDynamicViscosityUnitBuilder>,
            MassUnit.IPrefixableBaseMassUnits<CompositeDynamicViscosityUnitFromBaseUnitsBuilder>
        {
        }
    }
}
