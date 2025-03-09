using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using static Quantify.NET.Quantities.Units.EnergyUnit;
using static Quantify.NET.Quantities.Units.ForceUnit;
using static Quantify.NET.Quantities.Units.LengthUnit;
using static Quantify.NET.Quantities.Units.MassUnit;
using CompositeAreaUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<Quantify.NET.Quantities.Units.LengthUnit, Quantify.NET.Quantities.Units.AreaUnit>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Area is the quantity that expresses the extent of a two-dimensional surface or shape in the plane.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record AreaUnit : ICompositeUnit<None, LengthUnit>, IStaticLengthUnits<CompositeAreaUnitBuilder>
    {
        public static AreaUnit Acre { get; } = new("ac", "acre", 4046.8564224, false);
        [Prefixable]
        public static AreaUnit Are { get; } = new("a", "are", 100, true);

        [Prefixable]
        public static AreaUnit Barn { get; } = new("b", "barn", 10E-28, true);
        public static AreaUnit Decare { get; } = new("daa", "decare", 1000, false);
        public static AreaUnit Hectare { get; } = new("ha", "hectare", 10000, false);
        public static CompositeAreaUnitBuilder Angstrom => LengthUnit.Angstrom;
        public static CompositeAreaUnitBuilder AstronomicalUnit => LengthUnit.AstronomicalUnit;
        public static CompositeAreaUnitBuilder Chain => LengthUnit.Chain;
        public static CompositeAreaUnitBuilder Fathom => LengthUnit.Fathom;
        public static CompositeAreaUnitBuilder Foot => LengthUnit.Foot;
        public static CompositeAreaUnitBuilder Furlong => LengthUnit.Furlong;
        public static CompositeAreaUnitBuilder Hand => LengthUnit.Hand;
        public static CompositeAreaUnitBuilder Inch => LengthUnit.Inch;
        public static CompositeAreaUnitBuilder League => LengthUnit.League;
        public static CompositeAreaUnitBuilder LightYear => LengthUnit.LightYear;
        public static CompositeAreaUnitBuilder Meter => LengthUnit.Meter;
        public static CompositeAreaUnitBuilder Mile => LengthUnit.Mile;
        public static CompositeAreaUnitBuilder NauticalMile => LengthUnit.NauticalMile;
        public static CompositeAreaUnitBuilder Parsec => LengthUnit.Parsec;
        public static CompositeAreaUnitBuilder Perch => LengthUnit.Perch;
        public static CompositeAreaUnitBuilder Pole => LengthUnit.Pole;
        public static CompositeAreaUnitBuilder Rod => LengthUnit.Rod;
        public static CompositeAreaUnitBuilder Yard => LengthUnit.Yard;

        static ICompositeUnit<None, LengthUnit> ICompositeUnit<None, LengthUnit>.CreateFrom(None unit1, LengthUnit unit2)
        {
            return CreateFrom(unit2);
        }

        bool ICompositeUnit<None, LengthUnit>.TryGetComponents([NotNullWhen(true)] out None? unit1, [NotNullWhen(true)] out LengthUnit? unit2)
        {
            return TryGetComponents(out unit1, out unit2);
        }

        public static AreaUnit SIBaseUnit => Meter.Squared;
        public static Dimensions Dimensions { get; } = new(length: 2);

        public static AreaUnit CreateFrom(LengthUnit length)
        {
            var abbreviation = $"{length.Abbreviation}²";
            return GetOrAdd(abbreviation, abr => new AreaUnit(abr, $"{length.Name} squared", length.FactorToBase * length.FactorToBase, false));
        }

        public sealed partial class CompositeUnitBuilder<TUnitIn, TCompositeUnit> :
            ILengthUnits<CompositeAreaUnitBuilder>
        {
            public CompositeAreaUnitBuilder Angstrom => LengthUnit.Angstrom.GetPrefixedUnit(_prefix);
            public CompositeAreaUnitBuilder Mile => LengthUnit.Mile.GetPrefixedUnit(_prefix);
            public CompositeAreaUnitBuilder Furlong => LengthUnit.Furlong.GetPrefixedUnit(_prefix);
            public CompositeAreaUnitBuilder Chain => LengthUnit.Chain.GetPrefixedUnit(_prefix);
            public CompositeAreaUnitBuilder Rod => LengthUnit.Rod.GetPrefixedUnit(_prefix);
            public CompositeAreaUnitBuilder Pole => LengthUnit.Pole.GetPrefixedUnit(_prefix);
            public CompositeAreaUnitBuilder Perch => LengthUnit.Perch.GetPrefixedUnit(_prefix);
            public CompositeAreaUnitBuilder Fathom => LengthUnit.Fathom.GetPrefixedUnit(_prefix);
            public CompositeAreaUnitBuilder League => LengthUnit.League.GetPrefixedUnit(_prefix);
            public CompositeAreaUnitBuilder Yard => LengthUnit.Yard.GetPrefixedUnit(_prefix);
            public CompositeAreaUnitBuilder Foot => LengthUnit.Foot.GetPrefixedUnit(_prefix);
            public CompositeAreaUnitBuilder Hand => LengthUnit.Hand.GetPrefixedUnit(_prefix);
            public CompositeAreaUnitBuilder Inch => LengthUnit.Inch.GetPrefixedUnit(_prefix);
            public CompositeAreaUnitBuilder NauticalMile => LengthUnit.NauticalMile.GetPrefixedUnit(_prefix);
            public CompositeAreaUnitBuilder LightYear => LengthUnit.LightYear.GetPrefixedUnit(_prefix);
            public CompositeAreaUnitBuilder AstronomicalUnit => LengthUnit.AstronomicalUnit.GetPrefixedUnit(_prefix);
            public CompositeAreaUnitBuilder Meter => LengthUnit.Meter.GetPrefixedUnit(_prefix);
            public CompositeAreaUnitBuilder Parsec => LengthUnit.Parsec.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableAreaUnits<out TCompositeUnit> :
            IPrefixableLengthUnits<CompositeAreaUnitBuilder>
        {

        }
    }
}