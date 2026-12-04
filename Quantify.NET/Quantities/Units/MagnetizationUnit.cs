using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

using CompositeMagnetizationUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.ElectricCurrentUnit,
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.ElectricCurrentUnit,
        Quantify.NET.Quantities.Units.MagnetizationUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Magnetization (A·m⁻¹)
    /// </summary>
    [GeneratedUnit]
    public sealed partial record MagnetizationUnit :
        ICompositeUnit<ElectricCurrentUnit, LengthUnit>,
        ElectricCurrentUnit.IStaticElectricCurrentUnits<CompositeMagnetizationUnitBuilder>
    {
        /// <inheritdoc/>
        public static CompositeMagnetizationUnitBuilder Ampere { get; } = ElectricCurrentUnit.Ampere;

        

        /// <inheritdoc/>
        public static MagnetizationUnit SIBaseUnit { get; } = Ampere.Per.Meter;

        /// <inheritdoc/>
        public static MagnetizationUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc/>
        public static Dimensions Dimensions { get; } = new(electricCurrent: 1, length: -1);

        /// <summary>
        /// Creates a custom magnetization unit from an electric current unit and a length unit (per length).
        /// </summary>
        /// <param name="electricCurrent"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static MagnetizationUnit CreateFrom(ElectricCurrentUnit electricCurrent, LengthUnit length)
        {
            return GetOrAddComposite(electricCurrent, length, static (electricCurrentUnit, lengthUnit) =>
            {
                var abbreviation = $"{electricCurrentUnit.Abbreviation}·{lengthUnit.Abbreviation}⁻¹";
                return GetOrAdd(abbreviation, abr => UnitName.Of(electricCurrentUnit).Per(lengthUnit).Build(unitName => new MagnetizationUnit(
                    abr,
                    unitName,
                    electricCurrentUnit.FactorToBase / lengthUnit.FactorToBase,
                    false)));
            });
        }

        static ICompositeUnit<ElectricCurrentUnit, LengthUnit> ICompositeUnit<ElectricCurrentUnit, LengthUnit>.CreateFrom(ElectricCurrentUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out ElectricCurrentUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<ElectricCurrentUnit, LengthUnit>(out unit1, out unit2);
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            ElectricCurrentUnit.IBaseElectricCurrentUnits<CompositeMagnetizationUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositeMagnetizationUnitBuilder Ampere => ElectricCurrentUnit.Ampere.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableMagnetizationUnits<out TCompositeUnit> :
            ElectricCurrentUnit.IPrefixableBaseElectricCurrentUnits<CompositeMagnetizationUnitBuilder>
        {
        }
    }
}