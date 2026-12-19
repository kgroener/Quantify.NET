using System;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    /// <summary>
    /// Metric unit prefix
    /// </summary>
    /// <param name="SymbolPrefix"></param>
    /// <param name="NamePrefix"></param>
    /// <param name="Power"></param>
    public readonly record struct MetricUnitPrefix(string SymbolPrefix, string NamePrefix, int Power)
    {
        /// <summary>
        /// Quetta (Q) 1E+30
        /// </summary>
        public static MetricUnitPrefix Quetta { get; } = new("Q", "quetta", 30);
        /// <summary>
        /// Ronna (R) 1E+27
        /// </summary>
        public static MetricUnitPrefix Ronna { get; } = new("R", "ronna", 27);
        /// <summary>
        /// Yotta (Y) 1E+24
        /// </summary>
        public static MetricUnitPrefix Yotta { get; } = new("Y", "yotta", 24);
        /// <summary>
        /// Zetta (Z) 1E+21
        /// </summary>
        public static MetricUnitPrefix Zetta { get; } = new("Z", "zetta", 21);
        /// <summary>
        /// Exa (E) 1E+18
        /// </summary>
        public static MetricUnitPrefix Exa { get; } = new("E", "exa", 18);
        /// <summary>
        /// Peta (P) 1E+15
        /// </summary>
        public static MetricUnitPrefix Peta { get; } = new("P", "peta", 15);
        /// <summary>
        /// Tera (T) 1E+12
        /// </summary>
        public static MetricUnitPrefix Tera { get; } = new("T", "tera", 12);
        /// <summary>
        /// Giga (G) 1E+9
        /// </summary>
        public static MetricUnitPrefix Giga { get; } = new("G", "giga", 9);
        /// <summary>
        /// Mega (M) 1E+6
        /// </summary>
        public static MetricUnitPrefix Mega { get; } = new("M", "mega", 6);
        /// <summary>
        /// Kilo (k) 1E+3
        /// </summary>
        public static MetricUnitPrefix Kilo { get; } = new("k", "kilo", 3);
        /// <summary>
        /// Hecto (h) 1E+2
        /// </summary>
        public static MetricUnitPrefix Hecto { get; } = new("h", "hecto", 2);
        /// <summary>
        /// Deca (da) 1E+1
        /// </summary>
        public static MetricUnitPrefix Deca { get; } = new("da", "deca", 1);
        /// <summary>
        /// Deci (d) 1E-1
        /// </summary>
        public static MetricUnitPrefix Deci { get; } = new("d", "deci", -1);
        /// <summary>
        /// Centi (c) 1E-2
        /// </summary>
        public static MetricUnitPrefix Centi { get; } = new("c", "centi", -2);
        /// <summary>
        /// Milli (m) 1E-3
        /// </summary>
        public static MetricUnitPrefix Milli { get; } = new("m", "milli", -3);
        /// <summary>
        /// Micro (µ) 1E-6
        /// </summary>
        public static MetricUnitPrefix Micro { get; } = new("µ", "micro", -6);
        /// <summary>
        /// Nano (n) 1E-9
        /// </summary>
        public static MetricUnitPrefix Nano { get; } = new("n", "nano", -9);
        /// <summary>
        /// Pico (p) 1E-12
        /// </summary>
        public static MetricUnitPrefix Pico { get; } = new("p", "pico", -12);
        /// <summary>
        /// Femto (f) 1E-15
        /// </summary>
        public static MetricUnitPrefix Femto { get; } = new("f", "femto", -15);
        /// <summary>
        /// Atto (a) 1E-18
        /// </summary>
        public static MetricUnitPrefix Atto { get; } = new("a", "atto", -18);
        /// <summary>
        /// Zepto (z) 1E-21
        /// </summary>
        public static MetricUnitPrefix Zepto { get; } = new("z", "zepto", -21);
        /// <summary>
        /// Yocto (y) 1E-24
        /// </summary>
        public static MetricUnitPrefix Yocto { get; } = new("y", "yocto", -24);
        /// <summary>
        /// Ronto (r) 1E-27
        /// </summary>
        public static MetricUnitPrefix Ronto { get; } = new("r", "ronto", -27);
        /// <summary>
        /// Quecto (q) 1E-30
        /// </summary>
        public static MetricUnitPrefix Quecto { get; } = new("q", "quecto", -30);

        /// <summary>
        /// None
        /// </summary>
        public static MetricUnitPrefix None { get; } = default;

        /// <summary>
        /// All supported prefixes
        /// </summary>
        public static MetricUnitPrefix[] Prefixes { get; } =
        [
            Quetta,
            Ronna,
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
            Ronto,
            Quecto
        ];

        internal static MetricUnitPrefix Get(int prefixPower)
        {
            return prefixPower switch
            {
                30 => Quetta,
                27 => Ronna,
                24 => Yotta,
                21 => Zetta,
                18 => Exa,
                15 => Peta,
                12 => Tera,
                9 => Giga,
                6 => Mega,
                3 => Kilo,
                2 => Hecto,
                1 => Deca,
                0 => None,
                -1 => Deci,
                -2 => Centi,
                -3 => Milli,
                -6 => Micro,
                -9 => Nano,
                -12 => Pico,
                -15 => Femto,
                -18 => Atto,
                -21 => Zepto,
                -24 => Yocto,
                -27 => Ronto,
                -30 => Quecto,
                _ => throw new ArgumentOutOfRangeException(nameof(prefixPower), $"Unsupported metric prefix power: {prefixPower}.")
            };
        }
    }
}
