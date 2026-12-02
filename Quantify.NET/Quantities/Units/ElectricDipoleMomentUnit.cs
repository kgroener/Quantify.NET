using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;
using ElectricDipoleMomentUnitBuilder = Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.ElectricChargeUnit,
    Quantify.NET.Quantities.Units.ElectricDipoleMomentUnit>;

using ElectricDipoleMomentUnitFromLengthBuilder = Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.LengthUnit,
    Quantify.NET.Quantities.Units.ElectricCurrentUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.LengthUnit,
        Quantify.NET.Quantities.Units.TimeUnit,
        Quantify.NET.Quantities.Units.ElectricDipoleMomentUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// The electric dipole moment is a measure of the separation of positive and negative electrical charges within a system: that is, a measure of the system's overall polarity.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record ElectricDipoleMomentUnit :
        ICompositeUnit<ElectricChargeUnit, LengthUnit>, ElectricChargeUnit.IStaticElectricChargeUnits<ElectricDipoleMomentUnitBuilder>,
        ICompositeUnit<LengthUnit, TimeUnit, ElectricCurrentUnit>, LengthUnit.IStaticLengthUnits<ElectricDipoleMomentUnitFromLengthBuilder>
    {
        /// <summary>
        /// The debye is a non-SI unit of electric dipole moment. It is defined as 1E-18 statcoulomb-centimeter.
        /// </summary>
        public static ElectricDipoleMomentUnit Debye { get; } = new("D", "debye", 3.33564095198152E-30, true);

        /// <inheritdoc/>
        public static ElectricDipoleMomentUnitBuilder Coulomb { get; } = ElectricChargeUnit.Coulomb;

        /// <inheritdoc/>
        public static ElectricDipoleMomentUnitBuilder Statcoulomb { get; } = ElectricChargeUnit.Statcoulomb;

        /// <inheritdoc/>
        public static ElectricDipoleMomentUnitBuilder Franklin { get; } = ElectricChargeUnit.Franklin;

        /// <inheritdoc/>
        public static ElectricDipoleMomentUnitBuilder ElementaryCharge { get; } = ElectricChargeUnit.ElementaryCharge;

        /// <inheritdoc/>
        public static ElectricDipoleMomentUnitFromLengthBuilder Meter { get; } = LengthUnit.Meter;

        /// <inheritdoc/>
        public static ElectricDipoleMomentUnitFromLengthBuilder Parsec { get; } = LengthUnit.Parsec;

        /// <inheritdoc/>
        public static ElectricDipoleMomentUnitFromLengthBuilder Angstrom { get; } = LengthUnit.Angstrom;

        /// <inheritdoc/>
        public static ElectricDipoleMomentUnitFromLengthBuilder Mile { get; } = LengthUnit.Mile;

        /// <inheritdoc/>
        public static ElectricDipoleMomentUnitFromLengthBuilder Furlong { get; } = LengthUnit.Furlong;

        /// <inheritdoc/>
        public static ElectricDipoleMomentUnitFromLengthBuilder Chain { get; } = LengthUnit.Chain;

        /// <inheritdoc/>
        public static ElectricDipoleMomentUnitFromLengthBuilder Rod { get; } = LengthUnit.Rod;

        /// <inheritdoc/>
        public static ElectricDipoleMomentUnitFromLengthBuilder Pole { get; } = LengthUnit.Pole;

        /// <inheritdoc/>
        public static ElectricDipoleMomentUnitFromLengthBuilder Perch { get; } = LengthUnit.Perch;

        /// <inheritdoc/>
        public static ElectricDipoleMomentUnitFromLengthBuilder Fathom { get; } = LengthUnit.Fathom;

        /// <inheritdoc/>
        public static ElectricDipoleMomentUnitFromLengthBuilder League { get; } = LengthUnit.League;

        /// <inheritdoc/>
        public static ElectricDipoleMomentUnitFromLengthBuilder Yard { get; } = LengthUnit.Yard;

        /// <inheritdoc/>
        public static ElectricDipoleMomentUnitFromLengthBuilder Foot { get; } = LengthUnit.Foot;

        /// <inheritdoc/>
        public static ElectricDipoleMomentUnitFromLengthBuilder Hand { get; } = LengthUnit.Hand;

        /// <inheritdoc/>
        public static ElectricDipoleMomentUnitFromLengthBuilder Inch { get; } = LengthUnit.Inch;

        /// <inheritdoc/>
        public static ElectricDipoleMomentUnitFromLengthBuilder NauticalMile { get; } = LengthUnit.NauticalMile;

        /// <inheritdoc/>
        public static ElectricDipoleMomentUnitFromLengthBuilder LightYear { get; } = LengthUnit.LightYear;

        /// <inheritdoc/>
        public static ElectricDipoleMomentUnitFromLengthBuilder AstronomicalUnit { get; } = LengthUnit.AstronomicalUnit;

        /// <inheritdoc />
        public static ElectricDipoleMomentUnit SIBaseUnit { get; } = Meter.Second.Ampere;

        /// <inheritdoc />
        public static ElectricDipoleMomentUnit BaseUnit { get; } = Coulomb.Meter;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(length: 1, time: 1, electricCurrent: 1);

        /// <summary>
        /// Create a new ElectricDipoleMomentUnit from an ElectricChargeUnit and a LengthUnit.
        /// </summary>
        /// <param name="electricCharge"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static ElectricDipoleMomentUnit CreateFrom(ElectricChargeUnit electricCharge, LengthUnit length)
        {
            return GetOrAddComposite(electricCharge, length, static (electricChargeUnit, lengthUnit) =>
            {
                var abbreviation = $"{electricChargeUnit.Abbreviation}.{lengthUnit.Abbreviation}";
                return GetOrAdd(abbreviation,
                    abr => UnitName.Of(electricChargeUnit).And(lengthUnit).Build(unitName => new ElectricDipoleMomentUnit(
                    abr,
                    unitName,
                    electricChargeUnit.FactorToBase * lengthUnit.FactorToBase,
                    false)));
            });
        }

        /// <summary>
        /// Create a new ElectricDipoleMomentUnit from a LengthUnit, a TimeUnit, and an ElectricCurrentUnit.
        /// </summary>
        /// <param name="length"></param>
        /// <param name="time"></param>
        /// <param name="electricCurrent"></param>
        /// <returns></returns>
        public static ElectricDipoleMomentUnit CreateFrom(LengthUnit length, TimeUnit time, ElectricCurrentUnit electricCurrent)
        {
            return GetOrAddComposite(length, time, electricCurrent, static (component1, component2, component3) =>
            {
                var abbreviation = $"{component1.Abbreviation}.{component2.Abbreviation}.{component3.Abbreviation}";
                return GetOrAdd(abbreviation,
                    abr => UnitName.Of(component1).And(component2).And(component3).Build(unitName => new ElectricDipoleMomentUnit(
                    abr,
                    unitName,
                    component1.FactorToBase * component2.FactorToBase * component3.FactorToBase,
                    false)));
            });
        }

        static ICompositeUnit<ElectricChargeUnit, LengthUnit> ICompositeUnit<ElectricChargeUnit, LengthUnit>.CreateFrom(ElectricChargeUnit unit1, LengthUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        static ICompositeUnit<LengthUnit, TimeUnit, ElectricCurrentUnit> ICompositeUnit<LengthUnit, TimeUnit, ElectricCurrentUnit>.CreateFrom(LengthUnit unit1, TimeUnit unit2, ElectricCurrentUnit unit3)
        {
            return CreateFrom(unit1, unit2, unit3);
        }

        static ICompositeUnit<IntermediateComposedUnit<LengthUnit, TimeUnit>, ElectricCurrentUnit> ICompositeUnit<IntermediateComposedUnit<LengthUnit, TimeUnit>, ElectricCurrentUnit>.CreateFrom(IntermediateComposedUnit<LengthUnit, TimeUnit> unit1, ElectricCurrentUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out ElectricChargeUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents<ElectricChargeUnit, LengthUnit>(out unit1, out unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out LengthUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2, [NotNullWhen(true)] out ElectricCurrentUnit? unit3)
        {
            return TryGetComponents<LengthUnit, TimeUnit, ElectricCurrentUnit>(out unit1, out unit2, out unit3);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<LengthUnit, TimeUnit>? unit1, [NotNullWhen(true)] out ElectricCurrentUnit? unit2)
        {
            if (TryGetComponents(out var length, out var time, out var electricCurrent))
            {
                unit1 = new IntermediateComposedUnit<LengthUnit, TimeUnit>(length, time);
                unit2 = electricCurrent;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            ElectricChargeUnit.IBaseElectricChargeUnits<ElectricDipoleMomentUnitBuilder>,
            LengthUnit.IBaseLengthUnits<ElectricDipoleMomentUnitFromLengthBuilder>
        {
            /// <inheritdoc/>
            public ElectricDipoleMomentUnitFromLengthBuilder Angstrom => LengthUnit.Angstrom.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public ElectricDipoleMomentUnitFromLengthBuilder Mile => LengthUnit.Mile.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public ElectricDipoleMomentUnitFromLengthBuilder Furlong => LengthUnit.Furlong.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public ElectricDipoleMomentUnitFromLengthBuilder Chain => LengthUnit.Chain.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public ElectricDipoleMomentUnitFromLengthBuilder Rod => LengthUnit.Rod.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public ElectricDipoleMomentUnitFromLengthBuilder Pole => LengthUnit.Pole.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public ElectricDipoleMomentUnitFromLengthBuilder Perch => LengthUnit.Perch.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public ElectricDipoleMomentUnitFromLengthBuilder Fathom => LengthUnit.Fathom.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public ElectricDipoleMomentUnitFromLengthBuilder League => LengthUnit.League.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public ElectricDipoleMomentUnitFromLengthBuilder Yard => LengthUnit.Yard.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public ElectricDipoleMomentUnitFromLengthBuilder Foot => LengthUnit.Foot.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public ElectricDipoleMomentUnitFromLengthBuilder Hand => LengthUnit.Hand.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public ElectricDipoleMomentUnitFromLengthBuilder Inch => LengthUnit.Inch.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public ElectricDipoleMomentUnitFromLengthBuilder NauticalMile => LengthUnit.NauticalMile.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public ElectricDipoleMomentUnitFromLengthBuilder LightYear => LengthUnit.LightYear.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public ElectricDipoleMomentUnitFromLengthBuilder AstronomicalUnit => LengthUnit.AstronomicalUnit.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public ElectricDipoleMomentUnitFromLengthBuilder Meter => LengthUnit.Meter.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public ElectricDipoleMomentUnitFromLengthBuilder Parsec => LengthUnit.Parsec.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public ElectricDipoleMomentUnitBuilder Coulomb => ElectricChargeUnit.Coulomb.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public ElectricDipoleMomentUnitBuilder Statcoulomb => ElectricChargeUnit.Statcoulomb.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public ElectricDipoleMomentUnitBuilder Franklin => ElectricChargeUnit.Franklin.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public ElectricDipoleMomentUnitBuilder ElementaryCharge => ElectricChargeUnit.ElementaryCharge.GetPrefixedUnit(_prefix);
        }

        partial interface IPrefixableElectricDipoleMomentUnits<out TCompositeUnit> :
            ElectricChargeUnit.IPrefixableBaseElectricChargeUnits<ElectricDipoleMomentUnitBuilder>,
            LengthUnit.IPrefixableLengthUnits<ElectricDipoleMomentUnitFromLengthBuilder>
        {
        }

    }
}
