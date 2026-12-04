using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;
using CompositeTorqueUnitBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.ForceUnit,
    Quantify.NET.Quantities.Units.TorqueUnit>;
using CompositeTorqueUnitFromMassBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.MassUnit,
    Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
            Quantify.NET.Quantities.Units.MassUnit,
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
                Quantify.NET.Quantities.Units.MassUnit,
                Quantify.NET.Quantities.Units.LengthUnit>, Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
                    Quantify.NET.Quantities.Units.MassUnit,
                    Quantify.NET.Quantities.Units.LengthUnit>,
                Quantify.NET.Quantities.Units.TimeUnit,
                Quantify.NET.Quantities.Units.TorqueUnit>>>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Torque is a measure of the force that can cause an object to rotate about an axis.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record TorqueUnit :
        ICompositeUnit<ForceUnit, LengthUnit>,
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit>,
        MassUnit.IStaticMassUnits<CompositeTorqueUnitFromMassBuilder>,
        ForceUnit.IStaticForceUnits<CompositeTorqueUnitBuilder>
    {
        /// <inheritdoc />
        public static CompositeTorqueUnitFromMassBuilder Gram => MassUnit.Gram;

        /// <inheritdoc />
        public static CompositeTorqueUnitFromMassBuilder Ton => MassUnit.Ton;

        /// <inheritdoc />
        public static CompositeTorqueUnitFromMassBuilder Pound => MassUnit.Pound;

        /// <inheritdoc />
        public static CompositeTorqueUnitFromMassBuilder Ounce => MassUnit.Ounce;

        /// <inheritdoc />
        public static CompositeTorqueUnitBuilder Dyne => ForceUnit.Dyne;

        /// <inheritdoc />
        public static CompositeTorqueUnitBuilder GramForce => ForceUnit.GramForce;

        /// <inheritdoc />
        public static CompositeTorqueUnitBuilder Newton => ForceUnit.Newton;

        /// <inheritdoc />
        public static CompositeTorqueUnitBuilder Pond => ForceUnit.Pond;

        /// <inheritdoc />
        public static CompositeTorqueUnitBuilder Sthène => ForceUnit.Sthène;

        /// <inheritdoc />
        public static CompositeTorqueUnitBuilder TonForce => ForceUnit.TonForce;

        /// <inheritdoc />
        public static CompositeTorqueUnitBuilder Kip => ForceUnit.Kip;

        /// <inheritdoc />
        public static CompositeTorqueUnitBuilder Poundal => ForceUnit.Poundal;

        /// <inheritdoc />
        public static CompositeTorqueUnitBuilder PoundForce => ForceUnit.PoundForce;

        /// <inheritdoc />
        public static TorqueUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Squared.Per.Second.Squared;
        /// <inheritdoc />
        public static TorqueUnit BaseUnit { get; } = Newton.Meter;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 2, time: -2);

        /// <summary>
        /// Creates a new torque unit from the specified force and time units.
        /// </summary>
        /// <param name="force"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static TorqueUnit CreateFrom(ForceUnit force, LengthUnit length)
        {
            return GetOrAddComposite(force, length, static (forceUnit, lengthUnit) =>
            {
                var abbreviation = $"{forceUnit.Abbreviation}·{lengthUnit.Abbreviation}";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(forceUnit).And(lengthUnit).Build(unitName => new TorqueUnit(
                        abr,
                        unitName,
                        forceUnit.FactorToBase * lengthUnit.FactorToBase,
                        false)));
            });
        }

        /// <summary>
        /// Creates a new torque unit from the specified mass, length, and time units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static TorqueUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(mass, length, time, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}²·{component3.Abbreviation}⁻²";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).And(component2, 2).Per(component3, 2).Build(unitName => new TorqueUnit(
                        abr,
                        unitName,
                        component1.FactorToBase * (component2.FactorToBase * component2.FactorToBase) / (component3.FactorToBase * component3.FactorToBase),
                        false)));
            });
        }

        static ICompositeUnit<ForceUnit, LengthUnit> ICompositeUnit<ForceUnit, LengthUnit>.CreateFrom(ForceUnit unit1, LengthUnit unit2)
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
        public bool TryGetComponents([NotNullWhen(true)] out ForceUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<ForceUnit, LengthUnit>(out unit1, out unit2);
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
            MassUnit.IBaseMassUnits<CompositeTorqueUnitFromMassBuilder>,
            ForceUnit.IBaseForceUnits<CompositeTorqueUnitBuilder>
        {
            /// <inheritdoc />
            public CompositeTorqueUnitFromMassBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeTorqueUnitFromMassBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeTorqueUnitFromMassBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeTorqueUnitFromMassBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeTorqueUnitBuilder Kip => ForceUnit.Kip.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeTorqueUnitBuilder Poundal => ForceUnit.Poundal.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeTorqueUnitBuilder PoundForce => ForceUnit.PoundForce.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeTorqueUnitBuilder Dyne => ForceUnit.Dyne.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeTorqueUnitBuilder GramForce => ForceUnit.GramForce.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeTorqueUnitBuilder Newton => ForceUnit.Newton.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeTorqueUnitBuilder Pond => ForceUnit.Pond.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeTorqueUnitBuilder Sthène => ForceUnit.Sthène.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeTorqueUnitBuilder TonForce => ForceUnit.TonForce.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableTorqueUnits<out TCompositeUnit> :
            MassUnit.IPrefixableBaseMassUnits<CompositeTorqueUnitFromMassBuilder>,
            ForceUnit.IPrefixableBaseForceUnits<CompositeTorqueUnitBuilder>
        {
        }
    }
}
