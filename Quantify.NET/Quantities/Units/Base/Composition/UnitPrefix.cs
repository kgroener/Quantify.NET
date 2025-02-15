namespace Quantify.NET.Quantities.Units.Base.Composition
{
    public readonly record struct UnitPrefix(string SymbolPrefix, string NamePrefix, double Factor)
    {
        public static UnitPrefix Yotta => new("Y", "yotta", 1E+24);
        public static UnitPrefix Zetta => new("Z", "zetta", 1E+21);
        public static UnitPrefix Exa => new("E", "exa", 1E+18);
        public static UnitPrefix Peta => new("P", "peta", 1E+15);
        public static UnitPrefix Tera => new("T", "tera", 1E+12);
        public static UnitPrefix Giga => new("G", "giga", 1E+9);
        public static UnitPrefix Mega => new("M", "mega", 1E+6);
        public static UnitPrefix Kilo => new("k", "kilo", 1E+3);
        public static UnitPrefix Hecto => new("h", "hecto", 1E+2);
        public static UnitPrefix Deca => new("da", "deca", 1E+1);
        public static UnitPrefix Deci => new("d", "deci", 1E-1);
        public static UnitPrefix Centi => new("c", "centi", 1E-2);
        public static UnitPrefix Milli => new("m", "milli", 1E-3);
        public static UnitPrefix Micro => new("µ", "micro", 1E-6);
        public static UnitPrefix Nano => new("n", "nano", 1E-9);
        public static UnitPrefix Pico => new("p", "pico", 1E-12);
        public static UnitPrefix Femto => new("f", "femto", 1E-15);
        public static UnitPrefix Atto => new("a", "atto", 1E-18);
        public static UnitPrefix Zepto => new("z", "zepto", 1E-21);
        public static UnitPrefix Yocto => new("y", "yocto", 1E-24);
        public static UnitPrefix None => default;

        public static UnitPrefix[] Prefixes { get; } =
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
