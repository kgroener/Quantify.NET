using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using static Quantify.NET.Quantities.Units.ForceUnit;
using static Quantify.NET.Quantities.Units.MassUnit;

using CompositeWorkUnitFromForceUnitBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.ForceUnit,
    Quantify.NET.Quantities.Units.WorkUnit>;

using CompositeWorkUnitBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.MassUnit,
    Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
            Quantify.NET.Quantities.Units.MassUnit,
            Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.TimeUnit,
            Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
                Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
                Quantify.NET.Quantities.Units.MassUnit,
                Quantify.NET.Quantities.Units.LengthUnit>,
                Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
                    Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
                    Quantify.NET.Quantities.Units.MassUnit,
                    Quantify.NET.Quantities.Units.LengthUnit>,
                Quantify.NET.Quantities.Units.TimeUnit,
                Quantify.NET.Quantities.Units.WorkUnit>>>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    ///    Work is a measure of energy transfer that occurs when an object is moved over a distance by an external force.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record WorkUnit :
                                      ICompositeUnit<MassUnit, LengthUnit, TimeUnit>, IStaticMassUnits<CompositeWorkUnitBuilder>,
                                      ICompositeUnit<ForceUnit, LengthUnit>, IStaticForceUnits<CompositeWorkUnitFromForceUnitBuilder>
    {
        /// <inheritdoc />
        public static CompositeWorkUnitBuilder Gram { get; } = MassUnit.Gram;
        /// <inheritdoc />
        public static CompositeWorkUnitBuilder Ounce { get; } = MassUnit.Ounce;
        /// <inheritdoc />
        public static CompositeWorkUnitBuilder Pound { get; } = MassUnit.Pound;
        /// <inheritdoc />
        public static CompositeWorkUnitBuilder Ton { get; } = MassUnit.Ton;
        /// <inheritdoc />
        public static CompositeWorkUnitFromForceUnitBuilder Dyne { get; } = ForceUnit.Dyne;
        /// <inheritdoc />
        public static CompositeWorkUnitFromForceUnitBuilder GramForce { get; } = ForceUnit.GramForce;
        /// <inheritdoc />
        public static CompositeWorkUnitFromForceUnitBuilder Kip { get; } = ForceUnit.Kip;
        /// <inheritdoc />
        public static CompositeWorkUnitFromForceUnitBuilder Newton { get; } = ForceUnit.Newton;
        /// <inheritdoc />
        public static CompositeWorkUnitFromForceUnitBuilder Pond { get; } = ForceUnit.Pond;
        /// <inheritdoc />
        public static CompositeWorkUnitFromForceUnitBuilder Poundal { get; } = ForceUnit.Poundal;
        /// <inheritdoc />
        public static CompositeWorkUnitFromForceUnitBuilder PoundForce { get; } = ForceUnit.PoundForce;
        /// <inheritdoc />
        public static CompositeWorkUnitFromForceUnitBuilder Sthène { get; } = ForceUnit.Sthène;
        /// <inheritdoc />
        public static CompositeWorkUnitFromForceUnitBuilder TonForce { get; } = ForceUnit.TonForce;

        /// <summary>
        ///    The British thermal unit (Btu) is a traditional unit of heat energy equal to about 1055.05585 joules.
        /// </summary>
        [UnitAlias("BTU")]
        [Prefixable]
        public static WorkUnit Btu { get; } = new("Btu", "British thermal unit", new Rational128(21101117, 20000), true);

        /// <summary>
        ///   The calorie is a unit of energy, equal to approximately 4.184 joules.
        /// </summary>
        [Prefixable]
        public static WorkUnit Calorie { get; } = new("cal", "calorie", new Rational128(523, 125), true);

        /// <summary>
        ///   The electronvolt (eV) is a unit of energy, equal to approximately 1.602176634 × 10^-19 joules.
        /// </summary>
        [Prefixable]
        public static WorkUnit ElectronVolt { get; } = new("eV", "electronvolt", 1.602176634e-19m, true);


        /// <summary>
        ///  The erg is a unit of energy, equal to 10^-7 joules.
        /// </summary>
        public static WorkUnit Erg { get; } = new("erg", "erg", new Rational128(1, 10000000), false);

        /// <summary>
        ///     Foe is an acronym of 'Fifty-one-ergs', also called a 'Bethe (B)', and is used to express the large amount of energy
        ///     released by a supernova.
        /// </summary>
        [UnitAlias("B", "bethe")]
        public static WorkUnit Foe { get; } = new("foe", "foe", 1E-44, false);

        /// <summary>
        ///   The foot-pound is a unit of energy, equal to 1.3558179483314004 joules.
        /// </summary>
        public static WorkUnit FootPound { get; } = new("ft·lbf", "foot-pound", new Rational128(3389544870828501, 2500000000000000), false);

        /// <summary>
        ///  The joule is the SI unit of energy, where 1 joule is equal to the energy transferred to an object when a force of 1 newton acts on that object in the direction of the force's motion through a distance of 1 metre.
        /// </summary>
        [Prefixable]
        public static WorkUnit Joule { get; } = new("J", "joule", 1, true);

        /// <inheritdoc />
        public static WorkUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Squared.Per.Second.Squared;
        /// <inheritdoc />
        public static WorkUnit BaseUnit { get; } = Joule;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 2, time: -2);

        static ICompositeUnit<ForceUnit, LengthUnit> ICompositeUnit<ForceUnit, LengthUnit>.CreateFrom(ForceUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out ForceUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<ForceUnit, LengthUnit>(out unit1, out unit2);
        }

        static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit> ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit>.CreateFrom(
            IntermediateComposedUnit<MassUnit, LengthUnit> unit1,
            TimeUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, LengthUnit>? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            if (TryGetComponents<MassUnit, LengthUnit, TimeUnit>(out var unit11, out var unit12, out unit2))
            {
                unit1 = (IntermediateComposedUnit<MassUnit, LengthUnit>?)IntermediateComposedUnit<MassUnit, LengthUnit>.CreateFrom(unit11, unit12)!;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        static ICompositeUnit<MassUnit, LengthUnit, TimeUnit> ICompositeUnit<MassUnit, LengthUnit, TimeUnit>.CreateFrom(MassUnit unit1, LengthUnit unit2, TimeUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3)
        {
            return TryGetComponents<MassUnit, LengthUnit, TimeUnit>(out unit1, out unit2, out unit3);
        }

        

        /// <summary>
        /// Creates a new instance of <see cref="WorkUnit"/> from the given mass, length and time units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static WorkUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(mass, length, time, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}·{component2.Abbreviation}²·{component3.Abbreviation}⁻²";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).And(component2, 2).Per(component3, 2).Build(unitName => new WorkUnit(
                        abr,
                        unitName,
                        component1.FactorToBase * component2.FactorToBase * component2.FactorToBase / (component3.FactorToBase * component3.FactorToBase),
                        false)));
            });
        }

        /// <summary>
        /// Creates a new instance of <see cref="WorkUnit"/> from the given force and length units.
        /// </summary>
        /// <param name="force"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static WorkUnit CreateFrom(ForceUnit force, LengthUnit length)
        {
            return GetOrAddComposite(force, length, static (forceUnit, lengthUnit) =>
            {
                var abbreviation = $"{forceUnit.Abbreviation}·{lengthUnit.Abbreviation}";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(forceUnit).And(lengthUnit).Build(unitName => new WorkUnit(
                        abr,
                        unitName,
                        forceUnit.FactorToBase * lengthUnit.FactorToBase,
                        false)));
            });
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            IBaseForceUnits<CompositeWorkUnitFromForceUnitBuilder>,
            IMassUnits<CompositeWorkUnitBuilder>
        {
            /// <inheritdoc />
            public CompositeWorkUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeWorkUnitBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeWorkUnitBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeWorkUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeWorkUnitFromForceUnitBuilder Kip => ForceUnit.Kip.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeWorkUnitFromForceUnitBuilder Poundal => ForceUnit.Poundal.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeWorkUnitFromForceUnitBuilder PoundForce => ForceUnit.PoundForce.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeWorkUnitFromForceUnitBuilder Dyne => ForceUnit.Dyne.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeWorkUnitFromForceUnitBuilder GramForce => ForceUnit.GramForce.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeWorkUnitFromForceUnitBuilder Newton => ForceUnit.Newton.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeWorkUnitFromForceUnitBuilder Pond => ForceUnit.Pond.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeWorkUnitFromForceUnitBuilder Sthène => ForceUnit.Sthène.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeWorkUnitFromForceUnitBuilder TonForce => ForceUnit.TonForce.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableWorkUnits<out TCompositeUnit> :
            IPrefixableBaseMassUnits<CompositeWorkUnitBuilder>,
            IPrefixableBaseForceUnits<CompositeWorkUnitFromForceUnitBuilder>
        {


        }
    }
}