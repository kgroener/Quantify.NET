using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using static Quantify.NET.Quantities.Units.MassUnit;

using CompositeForceUnitBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.MassUnit, Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
            Quantify.NET.Quantities.Units.MassUnit,
            Quantify.NET.Quantities.Units.LengthUnit>, Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
                Quantify.NET.Quantities.Units.MassUnit,
                Quantify.NET.Quantities.Units.LengthUnit>,
            Quantify.NET.Quantities.Units.TimeUnit,
            Quantify.NET.Quantities.Units.ForceUnit>>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Force is the push or pull exerted on an object to change its motion.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record ForceUnit :
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit>,
        ICompositeUnit<MassUnit, AccelerationUnit>,
        IStaticMassUnits<CompositeForceUnitBuilder>
    {
        /// <inheritdoc />
        public static CompositeForceUnitBuilder Gram { get; } = MassUnit.Gram;
        /// <inheritdoc />
        public static CompositeForceUnitBuilder Ounce { get; } = MassUnit.Ounce;
        /// <inheritdoc />
        public static CompositeForceUnitBuilder Pound { get; } = MassUnit.Pound;
        /// <inheritdoc />
        public static CompositeForceUnitBuilder Ton { get; } = MassUnit.Ton;

        /// <summary>
        /// The dyne is a unit of force equal to 0.00001 newtons.
        /// </summary>
        [Prefixable]
        public static ForceUnit Dyne { get; } = new("dyn", "dyne", new Rational128(1, 100000), true);

        /// <summary>
        /// The gram-force is a unit of force equal to 0.00980665 newtons.
        /// </summary>
        [Prefixable]
        public static ForceUnit GramForce { get; } = new("gf", "gram-force", new Rational128(196133, 20000000), true);

        /// <summary>
        /// The kip is a unit of force equal to 1000 pounds-force.
        /// </summary>
        public static ForceUnit Kip { get; } = new("kip", "kip", new Rational128(8896443230521, 2000000000), false);

        /// <summary>
        /// The newton is the SI unit of force, where 1 newton is equal to 1 kilogram metre per second squared.
        /// </summary>
        [Prefixable]
        public static ForceUnit Newton { get; } = new("N", "newton", 1, true);

        /// <summary>
        /// The pond is a unit of force equal to 0.00980665 newtons.
        /// </summary>
        [Prefixable]
        public static ForceUnit Pond { get; } = new("p", "pond", new Rational128(196133, 20000000), true);

        /// <summary>
        /// The poundal is a unit of force equal to 0.138254954376 newtons.
        /// </summary>
        public static ForceUnit Poundal { get; } = new("pdl", "poundal", new Rational128(17281869297, 125000000000), false);

        /// <summary>
        /// The pound-force is a unit of force equal to 4.4482216152605 newtons.
        /// </summary>
        public static ForceUnit PoundForce { get; } = new("lbf", "pound-force", new Rational128(8896443230521, 2000000000000), false);

        /// <summary>
        /// The sthène is a unit of force equal to 1000 newtons.
        /// </summary>
        [Prefixable]
        public static ForceUnit Sthène { get; } = new("sn", "sthène", 1000, true);

        /// <summary>
        /// The ton-force is a unit of force equal to 9806.65 newtons.
        /// </summary>
        [Prefixable]
        public static ForceUnit TonForce { get; } = new("tf", "ton-force", new Rational128(196133, 20), true);

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 1, time: -2);

        /// <inheritdoc />
        public static ForceUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Per.Second.Squared;

        /// <inheritdoc />
        public static ForceUnit BaseUnit { get; } = Newton;

        /// <inheritdoc />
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

        static ICompositeUnit<MassUnit, AccelerationUnit> ICompositeUnit<MassUnit, AccelerationUnit>.CreateFrom(MassUnit mass, AccelerationUnit acceleration)
        {
            return CreateFrom(mass, acceleration);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out AccelerationUnit? unit2)
        {
            return TryGetComponents<MassUnit, AccelerationUnit>(out unit1, out unit2);
        }

        /// <inheritdoc />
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
        /// Creates a new instance of <see cref="ForceUnit"/> from the given mass, length and time units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static ForceUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(mass, length, time, static (component1, component2, component3) =>
            {
                return CreateFrom(component1, AccelerationUnit.CreateFrom(component2, component3));
            });
        }

        /// <summary>
        /// Creates a new instance of <see cref="ForceUnit"/> from the given mass and acceleration units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="acceleration"></param>
        /// <returns></returns>
        public static ForceUnit CreateFrom(MassUnit mass, AccelerationUnit acceleration)
        {
            return GetOrAddComposite(mass, acceleration, static (massUnit, accelerationUnit) =>
            {
                var abbreviation = $"{massUnit.Abbreviation}·{accelerationUnit.Abbreviation}";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(massUnit).And(accelerationUnit).Build(unitName => new ForceUnit(
                        abr,
                        unitName,
                        massUnit.FactorToBase * accelerationUnit.FactorToBase,
                        false)));
            });
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            IBaseMassUnits<CompositeForceUnitBuilder>
        {
            /// <inheritdoc />
            public CompositeForceUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeForceUnitBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeForceUnitBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeForceUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);

        }

        public partial interface IPrefixableForceUnits<out TCompositeUnit> :
            IPrefixableBaseMassUnits<CompositeForceUnitBuilder>
        {
        }
    }
}