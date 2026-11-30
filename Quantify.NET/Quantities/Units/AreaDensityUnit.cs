using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;
using static Quantify.NET.Quantities.Units.MassUnit;

using CompositeAreaDensityUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.MassUnit,
    Quantify.NET.Quantities.Units.AreaUnit, 
    Quantify.NET.Quantities.Units.AreaUnit.CompositeAreaBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.AreaDensityUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Area density is the mass per unit area.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record AreaDensityUnit :
        ICompositeUnit<MassUnit, LengthUnit>,
        ICompositeUnit<MassUnit, AreaUnit>,
        IStaticMassUnits<CompositeAreaDensityUnitBuilder>
    {
        /// <inheritdoc />
        public static CompositeAreaDensityUnitBuilder Gram { get; } = MassUnit.Gram;

        /// <inheritdoc />
        public static CompositeAreaDensityUnitBuilder Ton { get; } = MassUnit.Ton;

        /// <inheritdoc />
        public static CompositeAreaDensityUnitBuilder Pound { get; } = MassUnit.Pound;

        /// <inheritdoc />
        public static CompositeAreaDensityUnitBuilder Ounce { get; } = MassUnit.Ounce;

        /// <summary>
        /// Creates a new instance of <see cref="AreaDensityUnit"/> from the given mass and length units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static AreaDensityUnit CreateFrom(MassUnit mass, LengthUnit length)
        {
            return GetOrAddComposite(mass, length, static (massUnit, lengthUnit) =>
            {
                var abbreviation = $"{massUnit.Abbreviation}.{lengthUnit.Abbreviation}⁻²";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(massUnit).Per(lengthUnit, 2).Build(unitName => new AreaDensityUnit(
                        abr,
                        unitName,
                        massUnit.FactorToBase / (lengthUnit.FactorToBase * lengthUnit.FactorToBase),
                        false)));
            });
        }

        /// <summary>
        /// Creates a new instance of <see cref="AreaDensityUnit"/> from the given mass and area units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="area"></param>
        /// <returns></returns>
        public static AreaDensityUnit CreateFrom(MassUnit mass, AreaUnit area)
        {
            return GetOrAddComposite(mass, area, static (massUnit, areaUnit) =>
            {
                if (areaUnit.TryGetLengthComponent(out LengthUnit? length))
                {
                    return CreateFrom(massUnit, length);
                }

                var abbreviation = $"{massUnit.Abbreviation}.{areaUnit.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(massUnit).Per(areaUnit).Build(unitName => new AreaDensityUnit(
                        abr,
                        unitName,
                        massUnit.FactorToBase / areaUnit.FactorToBase,
                        false)));
            });
        }

        static ICompositeUnit<MassUnit, LengthUnit> ICompositeUnit<MassUnit, LengthUnit>.CreateFrom(MassUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<MassUnit, LengthUnit>(out unit1, out unit2);
        }

        static ICompositeUnit<MassUnit, AreaUnit> ICompositeUnit<MassUnit, AreaUnit>.CreateFrom(MassUnit unit1, AreaUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc />
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out AreaUnit? unit2)
        {
            return TryGetComponents<MassUnit, AreaUnit>(out unit1, out unit2);
        }

        /// <inheritdoc />
        public static AreaDensityUnit SIBaseUnit { get; } = Kilo.Gram.Per.Meter.Squared;

        /// <inheritdoc />
        public static AreaDensityUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, length: -2);



        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit>
            : IBaseMassUnits<CompositeAreaDensityUnitBuilder>
        {
            /// <inheritdoc />
            public CompositeAreaDensityUnitBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAreaDensityUnitBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAreaDensityUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeAreaDensityUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableAreaDensityUnits<out TCompositeUnit> :
            IPrefixableBaseMassUnits<CompositeAreaDensityUnitBuilder>
        {
        }
    }
}
