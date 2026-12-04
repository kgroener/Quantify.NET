using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using static Quantify.NET.Quantities.Units.MassUnit;

using CompositeWeightUnitBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.MassUnit, Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.TimeUnit, Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
            Quantify.NET.Quantities.Units.MassUnit,
            Quantify.NET.Quantities.Units.LengthUnit>, Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
                Quantify.NET.Quantities.Units.MassUnit,
                Quantify.NET.Quantities.Units.LengthUnit>,
            Quantify.NET.Quantities.Units.TimeUnit,
            Quantify.NET.Quantities.Units.WeightUnit>>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Weight is the force exerted on an object due to gravity. Not to be confused with mass, which is the amount of matter in an object.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record WeightUnit :
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit>,
        ICompositeUnit<MassUnit, AccelerationUnit>,
        IStaticMassUnits<CompositeWeightUnitBuilder>
    {
        /// <inheritdoc />
        public static CompositeWeightUnitBuilder Gram { get; } = MassUnit.Gram;
        /// <inheritdoc />
        public static CompositeWeightUnitBuilder Ounce { get; } = MassUnit.Ounce;
        /// <inheritdoc />
        public static CompositeWeightUnitBuilder Pound { get; } = MassUnit.Pound;
        /// <inheritdoc />
        public static CompositeWeightUnitBuilder Ton { get; } = MassUnit.Ton;

        /// <summary>
        /// The dyne is a unit of force equal to 0.00001 newtons.
        /// </summary>
        [Prefixable]
        public static WeightUnit Dyne { get; } = new("dyn", "dyne", new Rational128(1, 100000), true);

        /// <summary>
        /// The gram-force is a unit of force equal to 0.00980665 newtons.
        /// </summary>
        [Prefixable]
        public static WeightUnit GramWeight { get; } = new("gf", "gram-force", new Rational128(196133, 20000000), true);

        /// <summary>
        /// The kip is a unit of force equal to 1000 pounds-force.
        /// </summary>
        public static WeightUnit Kip { get; } = new("kip", "kip", new Rational128(8896443230521, 2000000000), false);

        /// <summary>
        /// The newton is the SI unit of force, where 1 newton is equal to 1 kilogram metre per second squared.
        /// </summary>
        [Prefixable]
        public static WeightUnit Newton { get; } = new("N", "newton", 1, true);

        /// <summary>
        /// The pond is a unit of force equal to 0.00980665 newtons.
        /// </summary>
        [Prefixable]
        public static WeightUnit Pond { get; } = new("p", "pond", new Rational128(196133, 20000000), true);

        /// <summary>
        /// The poundal is a unit of force equal to 0.138254954376 newtons.
        /// </summary>
        public static WeightUnit Poundal { get; } = new("pdl", "poundal", new Rational128(17281869297, 125000000000), false);

        /// <summary>
        /// The pound-force is a unit of force equal to 4.4482216152605 newtons.
        /// </summary>
        public static WeightUnit PoundWeight { get; } = new("lbf", "pound-force", new Rational128(8896443230521, 2000000000000), false);

        /// <summary>
        /// The sthène is a unit of force equal to 1000 newtons.
        /// </summary>
        [Prefixable]
        public static WeightUnit Sthène { get; } = new("sn", "sthène", 1000, true);

        /// <summary>
        /// The ton-force is a unit of force equal to 9806.65 newtons.
        /// </summary>
        [Prefixable]
        public static WeightUnit TonWeight { get; } = new("tf", "ton-force", new Rational128(196133, 20), true);

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 1, time: -2);

        /// <inheritdoc />
        public static WeightUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Per.Second.Squared;

        /// <inheritdoc />
        public static WeightUnit BaseUnit { get; } = Newton;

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
        /// Creates a new instance of <see cref="WeightUnit"/> from the given mass, length and time units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static WeightUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(mass, length, time, static (component1, component2, component3) =>
            {
                return CreateFrom(component1, AccelerationUnit.CreateFrom(component2, component3));
            });
        }

        /// <summary>
        /// Creates a new instance of <see cref="WeightUnit"/> from the given mass and acceleration units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="acceleration"></param>
        /// <returns></returns>
        public static WeightUnit CreateFrom(MassUnit mass, AccelerationUnit acceleration)
        {
            return GetOrAddComposite(mass, acceleration, static (massUnit, accelerationUnit) =>
            {
                var abbreviation = $"{massUnit.Abbreviation}·{accelerationUnit.Abbreviation}";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(massUnit).And(accelerationUnit).Build(unitName => new WeightUnit(
                        abr,
                        unitName,
                        massUnit.FactorToBase * accelerationUnit.FactorToBase,
                        false)));
            });
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            IBaseMassUnits<CompositeWeightUnitBuilder>
        {
            /// <inheritdoc />
            public CompositeWeightUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeWeightUnitBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeWeightUnitBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeWeightUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);

        }

        public partial interface IPrefixableWeightUnits<out TCompositeUnit> :
            IPrefixableBaseMassUnits<CompositeWeightUnitBuilder>
        {
        }
    }
}
