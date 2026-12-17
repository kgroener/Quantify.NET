using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using CompositePressureUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.MassUnit,
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
           Quantify.NET.Quantities.Units.MassUnit,
           Quantify.NET.Quantities.Units.LengthUnit,
           Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
               Quantify.NET.Quantities.Units.MassUnit,
               Quantify.NET.Quantities.Units.LengthUnit,
               Quantify.NET.Quantities.Units.TimeUnit,
               Quantify.NET.Quantities.Units.PressureUnit>>>>;
using CompositePressureUnitFromForceBuilder =
    Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.ForceUnit,
    Quantify.NET.Quantities.Units.AreaUnit,
    Quantify.NET.Quantities.Units.AreaUnit.CompositeAreaBuilder<
        Quantify.NET.Quantities.Units.ForceUnit,
        Quantify.NET.Quantities.Units.PressureUnit>>;

namespace Quantify.NET.Quantities.Units
{


    /// <summary>
    /// Pressure is the force applied perpendicular to the surface of an object per unit area over which that force is distributed.
    /// </summary>
    [GeneratedUnit]
    public partial record PressureUnit :
        ICompositeUnit<ForceUnit, AreaUnit>, ICompositeUnit<ForceUnit, LengthUnit>, ForceUnit.IStaticForceUnits<CompositePressureUnitFromForceBuilder>,
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit>, MassUnit.IStaticMassUnits<CompositePressureUnitBuilder>
    {
        /// <summary>
        /// The pascal is the SI unit of pressure, where 1 pascal is equal to 1 newton per square meter.
        /// </summary>
        [Prefixable]
        public static PressureUnit Pascal { get; } = new("Pa", "pascal", 1, true);

        /// <summary>
        /// The torr is a unit of pressure equal to 133.32236842105263 pascals.
        /// </summary>
        public static PressureUnit Torr { get; } = new("torr", "torr", new Rational128(13332236842105263, 100000000000000), false);

        /// <summary>
        /// The atmosphere is a unit of pressure equal to 101,325 pascals. It is the average atmospheric pressure at sea level.
        /// </summary>
        public static PressureUnit Atmosphere { get; } = new("atm", "atmosphere", 101325, false);

        /// <summary>
        /// The bar is a unit of pressure equal to 100,000 pascals.
        /// </summary>
        [Prefixable]
        public static PressureUnit Bar { get; } = new("bar", "bar", 100000, true);

        /// <summary>
        /// The pound-force per square inch is a unit of pressure equal to 6894.757293168361 pascals.
        /// </summary>
        public static PressureUnit PSI { get; } = new("psi", "pound-force per square inch", new Rational128(6894757293168361, 1000000000000), false);

        /// <summary>
        /// The meter of water is a unit of pressure equal to 9,806.65 pascals.
        /// </summary>
        [Prefixable]
        [UnitAlias("mH2O")]
        public static PressureUnit MeterWater { get; } = new("mH₂O", "meter of water", new Rational128(196133, 20), true);

        /// <summary>
        /// The meter of mercury is a unit of pressure equal to 133,322.387415 pascals.
        /// </summary>
        [Prefixable]
        public static PressureUnit MeterMercury { get; } = new("mHg", "meter of mercury", new Rational128(26664477483, 200000), true);

        /// <summary>
        /// The inch of water is a unit of pressure equal to 249.08890833333334 pascals.
        /// </summary>
        [UnitAlias("\"H₂O")]
        [UnitAlias("inH2O")]
        public static PressureUnit InchWater { get; } = new("inH₂O", "inch of water", 249.08890833333334, false);

        /// <summary>
        /// The inch of mercury is a unit of pressure equal to 3,386.388640341 pascals.
        /// </summary>
        [UnitAlias("\"Hg")]
        public static PressureUnit InchMercury { get; } = new("inHg", "inch of mercury", 3386.388640341, false);

        /// <summary>
        /// The foot of water is a unit of pressure equal to 2,989.0669 pascals.
        /// </summary>
        [UnitAlias("'H₂O")]
        [UnitAlias("ftH2O")]
        public static PressureUnit FootWater { get; } = new("ftH₂O", "foot of water", 2989.0669, false);

        /// <summary>
        /// The foot of mercury is a unit of pressure equal to 40,636.663684092 pascals.
        /// </summary>
        [UnitAlias("'Hg")]
        public static PressureUnit FootMercury { get; } = new("ftHg", "foot of mercury", 40636.663684092, false);

        /// <inheritdoc/>
        public static CompositePressureUnitFromForceBuilder Dyne { get; } = ForceUnit.Dyne;

        /// <inheritdoc/>
        public static CompositePressureUnitFromForceBuilder GramForce { get; } = ForceUnit.GramForce;

        /// <inheritdoc/>
        public static CompositePressureUnitFromForceBuilder Newton { get; } = ForceUnit.Newton;

        /// <inheritdoc/>
        public static CompositePressureUnitFromForceBuilder Pond { get; } = ForceUnit.Pond;

        /// <inheritdoc/>
        public static CompositePressureUnitFromForceBuilder Sthène { get; } = ForceUnit.Sthène;

        /// <inheritdoc/>
        public static CompositePressureUnitFromForceBuilder TonForce { get; } = ForceUnit.TonForce;

        /// <inheritdoc/>
        public static CompositePressureUnitFromForceBuilder Kip { get; } = ForceUnit.Kip;

        /// <inheritdoc/>
        public static CompositePressureUnitFromForceBuilder Poundal { get; } = ForceUnit.Poundal;

        /// <inheritdoc/>
        public static CompositePressureUnitFromForceBuilder PoundForce { get; } = ForceUnit.PoundForce;

        /// <inheritdoc/>
        public static CompositePressureUnitBuilder Gram { get; } = MassUnit.Gram;

        /// <inheritdoc/>
        public static CompositePressureUnitBuilder Ton { get; } = MassUnit.Ton;

        /// <inheritdoc/>
        public static CompositePressureUnitBuilder Pound { get; } = MassUnit.Pound;

        /// <inheritdoc/>
        public static CompositePressureUnitBuilder Ounce { get; } = MassUnit.Ounce;

        /// <inheritdoc/>
        public static PressureUnit SIBaseUnit { get; } = Kilo.Gram.Per.Meter.Second.Squared;

        /// <inheritdoc/>
        public static PressureUnit BaseUnit { get; } = Pascal;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(mass: 1, length: -1, time: -2);

        /// <summary>
        /// Creates a new instance of <see cref="PressureUnit"/> from the given force and area units.
        /// </summary>
        /// <param name="force"></param>
        /// <param name="area"></param>
        /// <returns></returns>
        public static PressureUnit CreateFrom(ForceUnit force, AreaUnit area)
        {
            return GetOrAddComposite(force, area, static (forceUnit, areaUnit) =>
            {
                if (areaUnit.TryGetLengthComponent(out LengthUnit? length))
                {
                    return CreateFrom(forceUnit, length);
                }

                var abbreviation = $"{forceUnit.Abbreviation}·{areaUnit.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation,
                        abr => UnitName.Of(forceUnit).Per(areaUnit).Build(unitName => new PressureUnit(
                        abr,
                        unitName,
                        forceUnit.FactorToBase / areaUnit.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        /// Creates a new instance of <see cref="PressureUnit"/> from the given force and length units.
        /// </summary>
        /// <param name="force"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static PressureUnit CreateFrom(ForceUnit force, LengthUnit length)
        {
            return GetOrAddComposite(force, length, static (forceUnit, lengthUnit) =>
            {
                var abbreviation = $"{forceUnit.Abbreviation}·{lengthUnit.Abbreviation}⁻²";
                return GetOrAdd(abbreviation,
                        abr => UnitName.Of(forceUnit).Per(lengthUnit, 2).Build(unitName => new PressureUnit(
                        abr,
                        unitName,
                        forceUnit.FactorToBase / (lengthUnit.FactorToBase * lengthUnit.FactorToBase),
                        false)));
            });
        }

        /// <summary>
        /// Creates a new instance of <see cref="PressureUnit"/> from the given mass and length units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static PressureUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(mass, length, time, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}⁻¹·{component3.Abbreviation}⁻²";
                return GetOrAdd(abbreviation,
                        abr => UnitName.Of(component1).Per(component2).And(component3, 2).Build(unitName => new PressureUnit(
                        abr,
                        unitName,
                        component1.FactorToBase / (component2.FactorToBase * component3.FactorToBase * component3.FactorToBase),
                        false)));
            });
        }

        static ICompositeUnit<ForceUnit, AreaUnit> ICompositeUnit<ForceUnit, AreaUnit>.CreateFrom(ForceUnit unit1, AreaUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static ICompositeUnit<MassUnit, LengthUnit, TimeUnit> ICompositeUnit<MassUnit, LengthUnit, TimeUnit>.CreateFrom(MassUnit unit1, LengthUnit unit2, TimeUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit> ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit>.CreateFrom(IntermediateComposedUnit<MassUnit, LengthUnit> unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        static ICompositeUnit<ForceUnit, LengthUnit> ICompositeUnit<ForceUnit, LengthUnit>.CreateFrom(ForceUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out ForceUnit? unit1, [NotNullWhen(true)] out AreaUnit? unit2)
        {
            if (TryGetComponents<ForceUnit, AreaUnit>(out unit1, out unit2))
            {
                return true;
            }

            // Force per squared length (e.g. gf·cm⁻²) is stored by its length component
            if (TryGetComponents<ForceUnit, LengthUnit>(out unit1, out LengthUnit? length))
            {
                unit2 = AreaUnit.CreateFrom(length);
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3)
        {
            return TryGetComponents<MassUnit, LengthUnit, TimeUnit>(out unit1, out unit2, out unit3);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, LengthUnit>? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            if (TryGetComponents<MassUnit, LengthUnit, TimeUnit>(out var mass, out var length, out var time))
            {
                unit1 = new IntermediateComposedUnit<MassUnit, LengthUnit>(mass, length);
                unit2 = time;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out ForceUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<ForceUnit, LengthUnit>(out unit1, out unit2);
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            ForceUnit.IBaseForceUnits<CompositePressureUnitFromForceBuilder>,
            MassUnit.IBaseMassUnits<CompositePressureUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositePressureUnitFromForceBuilder Kip => ForceUnit.Kip.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePressureUnitFromForceBuilder Poundal => ForceUnit.Poundal.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePressureUnitFromForceBuilder PoundForce => ForceUnit.PoundForce.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePressureUnitFromForceBuilder Dyne => ForceUnit.Dyne.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePressureUnitFromForceBuilder GramForce => ForceUnit.GramForce.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePressureUnitFromForceBuilder Newton => ForceUnit.Newton.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePressureUnitFromForceBuilder Pond => ForceUnit.Pond.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePressureUnitFromForceBuilder Sthène => ForceUnit.Sthène.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePressureUnitFromForceBuilder TonForce => ForceUnit.TonForce.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePressureUnitBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePressureUnitBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePressureUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositePressureUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixablePressureUnits<out TCompositeUnit> :
            ForceUnit.IPrefixableBaseForceUnits<CompositePressureUnitFromForceBuilder>,
            MassUnit.IPrefixableBaseMassUnits<CompositePressureUnitBuilder>
        {
        }
    }

    /// <summary>
    /// Pressure is the force applied perpendicular to the surface of an object per unit area over which that force is distributed.
    /// </summary>
    /// <typeparam name="TReference">The reference pressure offset type</typeparam>
    public record PressureUnit<TReference> :
        Unit<PressureUnit<TReference>>, IUnitMetadata<PressureUnit<TReference>>,
        IDeltaUnit<PressureUnit<Differential>, PressureUnit<TReference>>
        where TReference : IPressureOffset<TReference>
    {
        bool IUnitMetadata<PressureUnit<TReference>>.OmitValueSeparator { get; init; } = false;

        // One wrapper per base unit instance, so the identity-keyed caches of Unit<TUnit> (e.g. LinearConversions) stay bounded.
        // Must be declared before SIBaseUnit and BaseUnit, which are initialized through it.
        private static readonly ConditionalWeakTable<PressureUnit, PressureUnit<TReference>> WrappersByBaseForm = new();

        /// <summary>
        /// Creates a new instance of <see cref="PressureUnit"/>
        /// </summary>
        /// <param name="baseForm"></param>
        public PressureUnit(PressureUnit baseForm) : base($"{baseForm.Abbreviation} {TReference.PostFix}", baseForm.Name, baseForm.FactorToBase, baseForm.IsMetricPrefixAllowed)
        {
            BaseForm = baseForm;
        }

        private PressureUnit(string abbreviation, string name, Rational128 factor, Rational128 offset, PressureUnit<TReference> source, int prefixPower, PressureUnit baseForm)
             : base(abbreviation, name, factor, offset, source.IsMetricPrefixAllowed, source, prefixPower)
         {
             BaseForm = baseForm;
         }

        /// <inheritdoc/>
        public static PressureUnit<TReference> SIBaseUnit { get; } = GetOrCreate(PressureUnit.SIBaseUnit);

        /// <inheritdoc/>
        public static PressureUnit<TReference> BaseUnit { get; } = GetOrCreate(PressureUnit.BaseUnit);

        /// <inheritdoc/>
        public static Dimensions Dimensions => PressureUnit.Dimensions;

        /// <summary>
        /// Gets the base form of this pressure unit, which is the unit without any reference offset.
        /// </summary>
        public PressureUnit BaseForm { get; }

        /// <inheritdoc/>
        public static PressureUnit<Differential> CreateFrom(PressureUnit<TReference> unit)
        {
            return PressureUnit<Differential>.GetOrCreate(unit.BaseForm);
        }

        /// <summary>
        /// Gets the cached <see cref="PressureUnit{TReference}"/> for the given base form, creating it on first use.
        /// </summary>
        internal static PressureUnit<TReference> GetOrCreate(PressureUnit baseForm)
        {
            ArgumentNullException.ThrowIfNull(baseForm);
            return WrappersByBaseForm.GetValue(baseForm, static u => new PressureUnit<TReference>(u));
        }

        static PressureUnit<TReference>[] IUnitMetadata<PressureUnit<TReference>>.GetDeclaredUnits()
        {
            return GetDeclaredUnits<PressureUnit>();
        }

        private static PressureUnit<TReference>[] GetDeclaredUnits<T>() where T : IUnitMetadata<PressureUnit>
        {
            return T.GetDeclaredUnits().Select(GetOrCreate).ToArray();
        }

        /// <inheritdoc/>
        protected override PressureUnit<TReference> Create(string abbreviation, string name, Rational128 factor, Rational128 offset, bool isPrefixAllowed)
        {
            throw new NotSupportedException("Creating a new PressureUnit<TReference> is not supported. Use the PressureUnit.ReferencedTo<TReference>() method to create a new instance.");
        }

        /// <inheritdoc/>
        protected override PressureUnit<TReference> Create(string abbreviation, string name, Rational128 factor, Rational128 offset, PressureUnit<TReference> source, int prefixPower)
        {
             var baseForm = source.BaseForm.GetPrefixedUnit(MetricUnitPrefix.Prefixes.Single(prefix => prefix.Power == prefixPower));
             return new PressureUnit<TReference>(abbreviation, name, factor, offset, source, prefixPower, baseForm);
        }

        /// <inheritdoc/>
        protected override PressureUnit<TReference> Create(string abbreviation, string name, Func<Rational128, Rational128> conversionToSI, Func<Rational128, Rational128> conversionFromSI)
        {
            throw new NotSupportedException("Creating a new PressureUnit<TReference> is not supported. Use the PressureUnit.ReferencedTo<TReference>() method to create a new instance.");
        }
    }

    /// <summary>
    /// Extension methods for <see cref="PressureUnit"/>
    /// </summary>
    public static class PressureUnitExtensions
    {
        /// <summary>
        /// Gets a <see cref="PressureUnit{TOffset}"/> that is referenced to the specified <typeparamref name="TOffset"/>.
        /// </summary>
        public static PressureUnit<TOffset> ReferencedTo<TOffset>(this PressureUnit unit) where TOffset : IPressureOffset<TOffset>
        {
            return PressureUnit<TOffset>.GetOrCreate(unit);
        }

        /// <summary>
        /// Interprets the <see cref="PressureUnit"/> as an absolute pressure unit. (referenced to a perfect vacuum)
        /// </summary>
        /// <param name="unit"></param>
        /// <returns></returns>
        public static PressureUnit<Absolute> Absolute(this PressureUnit unit)
        {
            return PressureUnit<Absolute>.GetOrCreate(unit);
        }

        /// <summary>
        /// Interprets the <see cref="PressureUnit"/> as a gauge pressure unit. (referenced to atmospheric pressure)
        /// </summary>
        /// <param name="unit"></param>
        /// <returns></returns>
        public static PressureUnit<Gauge> Gauge(this PressureUnit unit)
        {
            return PressureUnit<Gauge>.GetOrCreate(unit);
        }

        /// <summary>
        /// Interprets the <see cref="PressureUnit"/> as a differential pressure unit. (referenced to another pressure)
        /// </summary>
        /// <param name="unit"></param>
        /// <returns></returns>
        public static PressureUnit<Differential> Differential(this PressureUnit unit)
        {
            return PressureUnit<Differential>.GetOrCreate(unit);
        }
    }
}
