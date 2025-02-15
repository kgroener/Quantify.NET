using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Quantify.NET.Quantities.Units.LengthUnit;

namespace Quantify.NET.Quantities.Units
{
    public sealed record LengthUnit : PrefixableUnit<LengthUnit, Length, PrefixedLengthUnitBuilder>, IUnitMetadata<LengthUnit>
    {
        public LengthUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        public static LengthUnit Meter { get; } = new LengthUnit("m", "meter", 1.0, true);
        public static LengthUnit Angstrom { get; } = new LengthUnit("Å", "ångström", 1E-10, false);
        public static LengthUnit Mile { get; } = new LengthUnit("mi", "mile", 1 / 0.00062137119, false);
        public static LengthUnit Furlong { get; } = new LengthUnit("fur", "furlong", 1 / 0.004970960, false);
        public static LengthUnit Chain { get; } = new LengthUnit("ch", "chain", 1 / 0.049710, false);
        public static LengthUnit Rod { get; } = new LengthUnit("rd", "rod", 1 / 198D, false);
        public static LengthUnit Pole { get; } = new LengthUnit("pole", "pole", 1 / 0.19883878151594686, false);
        public static LengthUnit Perch { get; } = new LengthUnit("perch", "perch", 1 / 0.19883878151594686, false);
        public static LengthUnit Fathom { get; } = new LengthUnit("fathom", "fathom", 1 / 0.5464480874, false);
        public static LengthUnit Yard { get; } = new LengthUnit("yd", "yard", 0.9144, false);
        public static LengthUnit Foot { get; } = new LengthUnit("ft", "foot", 0.3048, false);
        public static LengthUnit Hand { get; } = new LengthUnit("h", "hand", 1 / 9.842519685, false);
        public static LengthUnit Inch { get; } = new LengthUnit("in", "inch", 0.0254, false);
        public static LengthUnit NauticalMile { get; } = new LengthUnit("nmi", "nautical mile", 1 / 0.0005399568035, false);
        public static LengthUnit Parsec { get; } = new LengthUnit("pc", "parsec", 3.085678e+16, false);
        public static LengthUnit LightYear { get; } = new LengthUnit("ly", "light-year", 9460730472580800, false);
        public static LengthUnit AstronomicalUnit { get; } = new LengthUnit("AU", "astronomical unit", 149598072995, false);

        public static LengthUnit BaseUnit => Meter;

        public static LengthUnit[] Units => GenerateUnits();

        protected override LengthUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new LengthUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        public class PrefixedLengthUnitBuilder : IPrefixedUnitBuilder<PrefixedLengthUnitBuilder>
        {
            private readonly UnitPrefix _prefix;

            private PrefixedLengthUnitBuilder(UnitPrefix prefix)
            {
                _prefix = prefix;
            }

            public LengthUnit Meter => LengthUnit.Meter.GetPrefixedUnit(_prefix);

            public static PrefixedLengthUnitBuilder Create(UnitPrefix prefix)
            {
                return new PrefixedLengthUnitBuilder(prefix);
            }
        }
    }
}
