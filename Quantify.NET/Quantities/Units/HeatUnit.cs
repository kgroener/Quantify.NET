using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using static Quantify.NET.Quantities.Units.MassUnit;

using CompositeHeatUnitBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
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
                Quantify.NET.Quantities.Units.HeatUnit>>>>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    ///   Heat is a form of energy that is transferred between systems or objects with different temperatures (or energy states) and is often referred to as thermal energy.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record HeatUnit :
                                      ICompositeUnit<MassUnit, LengthUnit, TimeUnit>, IStaticMassUnits<CompositeHeatUnitBuilder>
    {
        /// <inheritdoc />
        public static CompositeHeatUnitBuilder Gram { get; } = MassUnit.Gram;
        /// <inheritdoc />
        public static CompositeHeatUnitBuilder Ounce { get; } = MassUnit.Ounce;
        /// <inheritdoc />
        public static CompositeHeatUnitBuilder Pound { get; } = MassUnit.Pound;
        /// <inheritdoc />
        public static CompositeHeatUnitBuilder Ton { get; } = MassUnit.Ton;

        /// <summary>
        ///    The British thermal unit (Btu) is a traditional unit of heat energy equal to about 1055.05585 joules.
        /// </summary>
        [UnitAlias("BTU")]
        [Prefixable]
        public static HeatUnit Btu { get; } = new("Btu", "British thermal unit", new Rational128(21101117, 20000), true);

        /// <summary>
        ///   The calorie is a unit of energy, equal to approximately 4.184 joules.
        /// </summary>
        [Prefixable]
        public static HeatUnit Calorie { get; } = new("cal", "calorie", new Rational128(523, 125), true);

        /// <summary>
        ///  The erg is a unit of energy, equal to 10^-7 joules.
        /// </summary>
        public static HeatUnit Erg { get; } = new("erg", "erg", new Rational128(1, 10000000), false);

        /// <summary>
        ///     Foe is an acronym of 'Fifty-one-ergs', also called a 'Bethe (B)', and is used to express the large amount of energy
        ///     released by a supernova.
        /// </summary>
        [UnitAlias("B", "bethe")]
        public static HeatUnit Foe { get; } = new("foe", "foe", 1E-44, false);

        /// <summary>
        ///  The joule is the SI unit of energy, where 1 joule is equal to the energy transferred to an object when a force of 1 newton acts on that object in the direction of the force's motion through a distance of 1 metre.
        /// </summary>
        [Prefixable]
        public static HeatUnit Joule { get; } = new("J", "joule", 1, true);

        /// <inheritdoc />
        public static HeatUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Squared.Per.Second.Squared;
        /// <inheritdoc />
        public static HeatUnit BaseUnit { get; } = Joule;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 2, time: -2);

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
        /// Creates a new instance of <see cref="HeatUnit"/> from the given mass, length and time units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static HeatUnit CreateFrom(MassUnit mass, LengthUnit length, TimeUnit time)
        {
            return GetOrAddComposite(mass, length, time, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}.{component2.Abbreviation}².{component3.Abbreviation}⁻²";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(component1).And(component2, 2).Per(component3, 2).Build(unitName => new HeatUnit(
                        abr,
                        unitName,
                        component1.FactorToBase * component2.FactorToBase * component2.FactorToBase / (component3.FactorToBase * component3.FactorToBase),
                        false)));
            });
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            IMassUnits<CompositeHeatUnitBuilder>
        {
            /// <inheritdoc />
            public CompositeHeatUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeHeatUnitBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeHeatUnitBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);
            /// <inheritdoc />
            public CompositeHeatUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableHeatUnits<out TCompositeUnit> :
            IPrefixableBaseMassUnits<CompositeHeatUnitBuilder>
        {


        }
    }
}