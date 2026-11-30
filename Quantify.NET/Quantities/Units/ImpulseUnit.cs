using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;
using CompositeImpulseUnitBuilder = Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.ForceUnit,
    Quantify.NET.Quantities.Units.ImpulseUnit>;
using CompositeImpulseUnitFromMassBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.MassUnit,
    Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.TimeUnit,
        Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
            Quantify.NET.Quantities.Units.MassUnit,
            Quantify.NET.Quantities.Units.LengthUnit>,
            Quantify.NET.Quantities.Units.ImpulseUnit>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Impulse is the integral of force with respect to time, representing the change in momentum of an object.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record ImpulseUnit :
        ICompositeUnit<ForceUnit, TimeUnit>,
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit>,
        MassUnit.IStaticMassUnits<CompositeImpulseUnitFromMassBuilder>,
        ForceUnit.IStaticForceUnits<CompositeImpulseUnitBuilder>
    {
        /// <inheritdoc />
        public static CompositeImpulseUnitFromMassBuilder Gram => MassUnit.Gram;

        /// <inheritdoc />
        public static CompositeImpulseUnitFromMassBuilder Ton => MassUnit.Ton;

        /// <inheritdoc />
        public static CompositeImpulseUnitFromMassBuilder Pound => MassUnit.Pound;

        /// <inheritdoc />
        public static CompositeImpulseUnitFromMassBuilder Ounce => MassUnit.Ounce;

        /// <inheritdoc />
        public static CompositeImpulseUnitBuilder Dyne => ForceUnit.Dyne;

        /// <inheritdoc />
        public static CompositeImpulseUnitBuilder GramForce => ForceUnit.GramForce;

        /// <inheritdoc />
        public static CompositeImpulseUnitBuilder Newton => ForceUnit.Newton;

        /// <inheritdoc />
        public static CompositeImpulseUnitBuilder Pond => ForceUnit.Pond;

        /// <inheritdoc />
        public static CompositeImpulseUnitBuilder Sthène => ForceUnit.Sthène;

        /// <inheritdoc />
        public static CompositeImpulseUnitBuilder TonForce => ForceUnit.TonForce;

        /// <inheritdoc />
        public static CompositeImpulseUnitBuilder Kip => ForceUnit.Kip;

        /// <inheritdoc />
        public static CompositeImpulseUnitBuilder Poundal => ForceUnit.Poundal;

        /// <inheritdoc />
        public static CompositeImpulseUnitBuilder PoundForce => ForceUnit.PoundForce;

        /// <inheritdoc />
        public static ImpulseUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Per.Second;
        /// <inheritdoc />
        public static ImpulseUnit BaseUnit { get; } = Newton.Second;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 1, time: -1);

        /// <summary>
        /// Creates a new impulse unit from the specified force and time units.
        /// </summary>
        /// <param name="force"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static ImpulseUnit CreateFrom(ForceUnit force, TimeUnit time)
        {
            return GetOrAddComposite(force, time, static (forceUnit, timeUnit) =>
            {
                var abbreviation = $"{forceUnit.Abbreviation}.{timeUnit.Abbreviation}";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(forceUnit).And(timeUnit).Build(unitName => new ImpulseUnit(
                        abr,
                        unitName,
                        forceUnit.FactorToBase * timeUnit.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        /// Cretes a new impulse unit from the specified mass, length, and time units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static ImpulseUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(mass, length, time, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}.{component2.Abbreviation}.{component3.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).And(component2).Per(component3).Build(unitName => new ImpulseUnit(
                        abr,
                        unitName,
                        component1.FactorToBase * component2.FactorToBase / component3.FactorToBase,
                        false)));
            });
        }

        static ICompositeUnit<ForceUnit, TimeUnit> ICompositeUnit<ForceUnit, TimeUnit>.CreateFrom(ForceUnit unit1, TimeUnit unit2)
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

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out ForceUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<ForceUnit, TimeUnit>(out unit1, out unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3)
        {
            return TryGetComponents<MassUnit, LengthUnit, TimeUnit>(out unit1, out unit2, out unit3);
        }

        /// <inheritdoc />
        bool ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit>.TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, LengthUnit>? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            if (TryGetComponents(out MassUnit? mass, out LengthUnit? length, out TimeUnit? time))
            {
                unit1 = new IntermediateComposedUnit<MassUnit, LengthUnit>(mass, length);
                unit2 = time;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            MassUnit.IBaseMassUnits<CompositeImpulseUnitFromMassBuilder>,
            ForceUnit.IBaseForceUnits<CompositeImpulseUnitBuilder>
        {
            /// <inheritdoc />
            public CompositeImpulseUnitFromMassBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeImpulseUnitFromMassBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeImpulseUnitFromMassBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeImpulseUnitFromMassBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeImpulseUnitBuilder Kip => ForceUnit.Kip.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeImpulseUnitBuilder Poundal => ForceUnit.Poundal.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeImpulseUnitBuilder PoundForce => ForceUnit.PoundForce.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeImpulseUnitBuilder Dyne => ForceUnit.Dyne.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeImpulseUnitBuilder GramForce => ForceUnit.GramForce.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeImpulseUnitBuilder Newton => ForceUnit.Newton.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeImpulseUnitBuilder Pond => ForceUnit.Pond.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeImpulseUnitBuilder Sthène => ForceUnit.Sthène.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeImpulseUnitBuilder TonForce => ForceUnit.TonForce.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableImpulseUnits<out TCompositeUnit> :
            MassUnit.IPrefixableBaseMassUnits<CompositeImpulseUnitFromMassBuilder>,
            ForceUnit.IPrefixableBaseForceUnits<CompositeImpulseUnitBuilder>
        {
        }
    }
}
