namespace Quantify.NET.Quantities.Units.Base.Composition
{
    /// <summary>
    /// Metric unit prefix
    /// </summary>
    /// <param name="SymbolPrefix"></param>
    /// <param name="NamePrefix"></param>
    /// <param name="Factor"></param>
    public readonly record struct MetricUnitPrefix(string SymbolPrefix, string NamePrefix, double Factor)
    {
        /// <summary>
        /// Yotta (Y) 1E+24
        /// </summary>
        public static MetricUnitPrefix Yotta => new("Y", "yotta", 1E+24);
        /// <summary>
        /// Zetta (Z) 1E+21
        /// </summary>
        public static MetricUnitPrefix Zetta => new("Z", "zetta", 1E+21);
        /// <summary>
        /// Exa (E) 1E+18
        /// </summary>
        public static MetricUnitPrefix Exa => new("E", "exa", 1E+18);
        /// <summary>
        /// Peta (P) 1E+15
        /// </summary>
        public static MetricUnitPrefix Peta => new("P", "peta", 1E+15);
        /// <summary>
        /// Tera (T) 1E+12
        /// </summary>
        public static MetricUnitPrefix Tera => new("T", "tera", 1E+12);
        /// <summary>
        /// Giga (G) 1E+9
        /// </summary>
        public static MetricUnitPrefix Giga => new("G", "giga", 1E+9);
        /// <summary>
        /// Mega (M) 1E+6
        /// </summary>
        public static MetricUnitPrefix Mega => new("M", "mega", 1E+6);
        /// <summary>
        /// Kilo (k) 1E+3
        /// </summary>
        public static MetricUnitPrefix Kilo => new("k", "kilo", 1E+3);
        /// <summary>
        /// Hecto (h) 1E+2
        /// </summary>
        public static MetricUnitPrefix Hecto => new("h", "hecto", 1E+2);
        /// <summary>
        /// Deca (da) 1E+1
        /// </summary>
        public static MetricUnitPrefix Deca => new("da", "deca", 1E+1);
        /// <summary>
        /// Deci (d) 1E-1
        /// </summary>
        public static MetricUnitPrefix Deci => new("d", "deci", 1E-1);
        /// <summary>
        /// Centi (c) 1E-2
        /// </summary>
        public static MetricUnitPrefix Centi => new("c", "centi", 1E-2);
        /// <summary>
        /// Milli (m) 1E-3
        /// </summary>
        public static MetricUnitPrefix Milli => new("m", "milli", 1E-3);
        /// <summary>
        /// Micro (µ) 1E-6
        /// </summary>
        public static MetricUnitPrefix Micro => new("µ", "micro", 1E-6);
        /// <summary>
        /// Nano (n) 1E-9
        /// </summary>
        public static MetricUnitPrefix Nano => new("n", "nano", 1E-9);
        /// <summary>
        /// Pico (p) 1E-12
        /// </summary>
        public static MetricUnitPrefix Pico => new("p", "pico", 1E-12);
        /// <summary>
        /// Femto (f) 1E-15
        /// </summary>
        public static MetricUnitPrefix Femto => new("f", "femto", 1E-15);
        /// <summary>
        /// Atto (a) 1E-18
        /// </summary>
        public static MetricUnitPrefix Atto => new("a", "atto", 1E-18);
        /// <summary>
        /// Zepto (z) 1E-21
        /// </summary>
        public static MetricUnitPrefix Zepto => new("z", "zepto", 1E-21);
        /// <summary>
        /// Yocto (y) 1E-24
        /// </summary>
        public static MetricUnitPrefix Yocto => new("y", "yocto", 1E-24);
        /// <summary>
        /// None
        /// </summary>
        public static MetricUnitPrefix None => default;

        /// <summary>
        /// All supported prefixes
        /// </summary>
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
