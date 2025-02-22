namespace Quantify.NET.Quantities.Units.Base.Composition
{
    public readonly record struct MetricUnitPrefix(string SymbolPrefix, string NamePrefix, double Factor)
    {
        public static MetricUnitPrefix Yotta => new("Y", "yotta", 1E+24);
        public static MetricUnitPrefix Zetta => new("Z", "zetta", 1E+21);
        public static MetricUnitPrefix Exa => new("E", "exa", 1E+18);
        public static MetricUnitPrefix Peta => new("P", "peta", 1E+15);
        public static MetricUnitPrefix Tera => new("T", "tera", 1E+12);
        public static MetricUnitPrefix Giga => new("G", "giga", 1E+9);
        public static MetricUnitPrefix Mega => new("M", "mega", 1E+6);
        public static MetricUnitPrefix Kilo => new("k", "kilo", 1E+3);
        public static MetricUnitPrefix Hecto => new("h", "hecto", 1E+2);
        public static MetricUnitPrefix Deca => new("da", "deca", 1E+1);
        public static MetricUnitPrefix Deci => new("d", "deci", 1E-1);
        public static MetricUnitPrefix Centi => new("c", "centi", 1E-2);
        public static MetricUnitPrefix Milli => new("m", "milli", 1E-3);
        public static MetricUnitPrefix Micro => new("µ", "micro", 1E-6);
        public static MetricUnitPrefix Nano => new("n", "nano", 1E-9);
        public static MetricUnitPrefix Pico => new("p", "pico", 1E-12);
        public static MetricUnitPrefix Femto => new("f", "femto", 1E-15);
        public static MetricUnitPrefix Atto => new("a", "atto", 1E-18);
        public static MetricUnitPrefix Zepto => new("z", "zepto", 1E-21);
        public static MetricUnitPrefix Yocto => new("y", "yocto", 1E-24);
        public static MetricUnitPrefix None => default;

        public static MetricUnitPrefix[] Prefixes { get; } =
        [
            Yotta,
            Zetta,
            Exa,
            Peta,
            Tera,
            Giga,
            Mega,
            Kilo,
            Hecto,
            Deca,
            Deci,
            Centi,
            Milli,
            Micro,
            Nano,
            Pico,
            Femto,
            Atto,
            Zepto,
            Yocto,
        ];
    }
}
