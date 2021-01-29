using Apocalibs.Units.Contracts;
using Apocalibs.Units.Models;
using System;
using System.Linq.Expressions;

namespace Apocalibs.Units.Types
{
    public readonly struct Length : IValueWithUnit<LengthMetadata>
    {
        public Length(double value, string unit)
        {
            Value = value;
            Unit = unit;
        }

        public string Unit { get; }

        public double Value { get; }

        public static implicit operator double(Length l) => l.Value;

        public static double operator ^(Length l, double p) => Math.Pow(l.Value, p);
    }

    internal class LengthMetadata : IUnitMetadata
    {
        public Expression<Func<IUnitContainer, double>> CompoundExpression => (c) => c.UnitOf<Length>();

        public string SI => "m";

        //TODO make dictionary with symbol as key?
        //TODO make use of expressions instead of Func<> to optimize conversions?
        public UnitDefinition[] Units => new[] {
            new UnitDefinition("m", "meter", UnitMetadataFlags.SI | UnitMetadataFlags.PrefixesAllowed,
                (v) => v, (si) => si),
            new UnitDefinition("Å", "ångström", UnitMetadataFlags.None,
                (v) => v*10E-10, (si) => si/10E-10),
            new UnitDefinition("mi", "mile", UnitMetadataFlags.Imperial,
                (v) => v/0.00062137119, (si) => si*0.00062137119),
            new UnitDefinition(null, "furlong", UnitMetadataFlags.Imperial,
                (v) => v/0.004970960, (si) => si*0.004970960),
            new UnitDefinition(null, "chain",  UnitMetadataFlags.Imperial,
                (v) => 0, (si) => 0),
            new UnitDefinition("rd", "rod",  UnitMetadataFlags.Imperial,
                (v) => 0, (si) => 0),
            new UnitDefinition(null, "pole",  UnitMetadataFlags.Imperial,
                (v) => 0, (si) => 0),
            new UnitDefinition(null, "perch",  UnitMetadataFlags.Imperial,
                (v) => 0, (si) => 0),
            new UnitDefinition(null, "fathom",  UnitMetadataFlags.Imperial,
                (v) => 0, (si) => 0),
            new UnitDefinition("yd", "yard",  UnitMetadataFlags.Imperial,
                (v) => 0, (si) => 0),
            new UnitDefinition("ft", "foot",  UnitMetadataFlags.Imperial,
                (v) => 0, (si) => 0),
            new UnitDefinition("h", "hand",  UnitMetadataFlags.Imperial,
                (v) => 0, (si) => 0),
            new UnitDefinition("in", "inch",  UnitMetadataFlags.Imperial,
                (v) => 0, (si) => 0),
            new UnitDefinition("nmi", "nautical mile",  UnitMetadataFlags.Maritime,
                (v) => 0, (si) => 0),
            new UnitDefinition("pc", "parsec", UnitMetadataFlags.PrefixesAllowed,
                (v) => 0, (si) => 0),
            new UnitDefinition("ly", "light-year", UnitMetadataFlags.PrefixesAllowed,
                (v) => 0, (si) => 0),
            new UnitDefinition("AU", "astronomical unit", UnitMetadataFlags.None,
                (v) => v*1.495978707E11, (si) => si/1.495978707E11),
        };
    }
}