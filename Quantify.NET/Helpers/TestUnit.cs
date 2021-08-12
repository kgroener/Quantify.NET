using System;
using System.Collections.Generic;
using System.Text;

namespace Quantify.NET.Helpers
{
    public readonly struct TestUnit<TTest> where TTest : struct
    {
        internal TestUnit(string abbreviation)
        {
            Abbreviation = abbreviation;
        }

        public static TestUnit<TTest> Bla2 { get; }
        public static TestUnit<TTest> Bla3 { get; }
        public static PrefixTestUnits<TTest> Yotta => new PrefixTestUnits<TTest>("Y");
        public static PrefixTestUnits<TTest> Zetta => new PrefixTestUnits<TTest>("Z");
        public static PrefixTestUnits<TTest> Exa => new PrefixTestUnits<TTest>("E");
        public static PrefixTestUnits<TTest> Peta => new PrefixTestUnits<TTest>("P");
        public static PrefixTestUnits<TTest> Tera => new PrefixTestUnits<TTest>("T");
        public static PrefixTestUnits<TTest> Giga => new PrefixTestUnits<TTest>("G");
        public static PrefixTestUnits<TTest> Mega => new PrefixTestUnits<TTest>("M");
        public static PrefixTestUnits<TTest> Kilo => new PrefixTestUnits<TTest>("k");
        public static PrefixTestUnits<TTest> Hecto => new PrefixTestUnits<TTest>("h");
        public static PrefixTestUnits<TTest> Deca => new PrefixTestUnits<TTest>("da");
        public static PrefixTestUnits<TTest> Deci => new PrefixTestUnits<TTest>("d");
        public static PrefixTestUnits<TTest> Centi => new PrefixTestUnits<TTest>("c");
        public static PrefixTestUnits<TTest> Milli => new PrefixTestUnits<TTest>("m");
        public static PrefixTestUnits<TTest> Micro => new PrefixTestUnits<TTest>("µ");
        public static PrefixTestUnits<TTest> Nano => new PrefixTestUnits<TTest>("n");
        public static PrefixTestUnits<TTest> Pico => new PrefixTestUnits<TTest>("p");
        public static PrefixTestUnits<TTest> Femto => new PrefixTestUnits<TTest>("f");
        public static PrefixTestUnits<TTest> Atto => new PrefixTestUnits<TTest>("a");
        public static PrefixTestUnits<TTest> Zepto => new PrefixTestUnits<TTest>("z");
        public static PrefixTestUnits<TTest> Yocto => new PrefixTestUnits<TTest>("y");
        public string Abbreviation { get; }

        public static bool TryParse(string abbreviation, out TestUnit<TTest> unitDefinition)
        {
            //if (QuantityConversionHelper.TryGetUnitDefinition(abbreviation, Test<TTest>.Metadata, out _))
            {
                unitDefinition = FromUnit(abbreviation);
                return true;
            }

            unitDefinition = default;
            return false;
        }

        public static TestUnit<TTest> Parse(string abbreviation)
        {
            if (!TryParse(abbreviation, out var unitDefinition))
            {
                throw new ArgumentException($"{abbreviation} is not recognized as a valid unit for ##QUANTITY_NAME##<TTest>");
            }

            return unitDefinition;
        }

        public static explicit operator TestUnit<TTest>(string abbreviation)
        {
            return Parse(abbreviation);
        }

        public static implicit operator string(TestUnit<TTest> unit)
        {
            return unit.Abbreviation;
        }

        public override string ToString()
        {
            return Abbreviation;
        }

        private static TestUnit<TTest> FromUnit(string abbreviation)
        {
            return new TestUnit<TTest>(abbreviation);
        }
    }

    public readonly struct PrefixTestUnits<TTest> where TTest : struct
    {
        private readonly string _prefix;

        public PrefixTestUnits(string prefix)
        {
            _prefix = prefix;
        }

        TestUnit<TTest> Bla2 => TestUnit<TTest>.Parse($"{_prefix}{TestUnit<TTest>.Bla2}");
        TestUnit<TTest> Bla3 => TestUnit<TTest>.Bla3;
    }
}