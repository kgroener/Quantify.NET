namespace Quantify.NET.Quantities.Units.Base.Composition.Contracts
{
    /// <summary>
    /// Interface for building units with prefixes.
    /// </summary>
    /// <typeparam name="TSelf"></typeparam>
    /// <typeparam name="TPrefixableUnits"></typeparam>
    public interface IPrefixedUnitBuilder<TSelf, TPrefixableUnits>
        where TSelf : IPrefixedUnitBuilder<TSelf, TPrefixableUnits>, TPrefixableUnits
    {
        /// <summary>
        /// Creates a new instance of <typeparamref name="TPrefixableUnits"/> with the specified prefix.
        /// </summary>
        /// <param name="prefix"></param>
        /// <returns></returns>
        internal static abstract TPrefixableUnits Create(MetricUnitPrefix prefix);
    }

    /// <summary>
    /// Interface for building units with prefixes.
    /// </summary>
    /// <typeparam name="TBuilder"></typeparam>
    /// <typeparam name="TPrefixableUnits"></typeparam>
    public interface IPrefixBuilder<TBuilder, TPrefixableUnits>
        where TBuilder : IPrefixedUnitBuilder<TBuilder, TPrefixableUnits>, TPrefixableUnits
    {
        /// <summary>
        /// The Quetta prefix. Equal to 10^30.
        /// </summary>
        public static abstract TPrefixableUnits Quetta { get; }
        /// <summary>
        /// The Ronna prefix. Equal to 10^27.
        /// </summary>
        public static abstract TPrefixableUnits Ronna { get; }
        /// <summary>
        /// The Yotta prefix. Equal to 10^24.
        /// </summary>
        public static abstract TPrefixableUnits Yotta { get; }
        /// <summary>
        /// The Zetta prefix. Equal to 10^21.
        /// </summary>
        public static abstract TPrefixableUnits Zetta { get; }
        /// <summary>
        /// The Exa prefix. Equal to 10^18.
        /// </summary>
        public static abstract TPrefixableUnits Exa { get; }
        /// <summary>
        /// The Peta prefix. Equal to 10^15.
        /// </summary>
        public static abstract TPrefixableUnits Peta { get; }
        /// <summary>
        /// The Tera prefix. Equal to 10^12.
        /// </summary>
        public static abstract TPrefixableUnits Tera { get; }
        /// <summary>
        /// The Giga prefix. Equal to 10^9.
        /// </summary>
        public static abstract TPrefixableUnits Giga { get; }
        /// <summary>
        /// The Mega prefix. Equal to 10^6.
        /// </summary>
        public static abstract TPrefixableUnits Mega { get; }
        /// <summary>
        /// The Kilo prefix. Equal to 10^3.
        /// </summary>
        public static abstract TPrefixableUnits Kilo { get; }
        /// <summary>
        /// The Hecto prefix. Equal to 10^2.
        /// </summary>
        public static abstract TPrefixableUnits Hecto { get; }
        /// <summary>
        /// The Deca prefix. Equal to 10^1.
        /// </summary>
        public static abstract TPrefixableUnits Deca { get; }
        /// <summary>
        /// The Deci prefix. Equal to 10^-1.
        /// </summary>
        public static abstract TPrefixableUnits Deci { get; }
        /// <summary>
        /// The Centi prefix. Equal to 10^-2.
        /// </summary>
        public static abstract TPrefixableUnits Centi { get; }
        /// <summary>
        /// The Milli prefix. Equal to 10^-3.
        /// </summary>
        public static abstract TPrefixableUnits Milli { get; }
        /// <summary>
        /// The Micro prefix. Equal to 10^-6.
        /// </summary>
        public static abstract TPrefixableUnits Micro { get; }
        /// <summary>
        /// The Nano prefix. Equal to 10^-9.
        /// </summary>
        public static abstract TPrefixableUnits Nano { get; }
        /// <summary>
        /// The Pico prefix. Equal to 10^-12.
        /// </summary>
        public static abstract TPrefixableUnits Pico { get; }
        /// <summary>
        /// The Femto prefix. Equal to 10^-15.
        /// </summary>
        public static abstract TPrefixableUnits Femto { get; }
        /// <summary>
        /// The Atto prefix. Equal to 10^-18.
        /// </summary>
        public static abstract TPrefixableUnits Atto { get; }
        /// <summary>
        /// The Zepto prefix. Equal to 10^-21.
        /// </summary>
        public static abstract TPrefixableUnits Zepto { get; }
        /// <summary>
        /// The Yocto prefix. Equal to 10^-24.
        /// </summary>
        public static abstract TPrefixableUnits Yocto { get; }
        /// <summary>
        /// The Ronto prefix. Equal to 10^-27.
        /// </summary>
        public static abstract TPrefixableUnits Ronto { get; }
        /// <summary>
        /// The Quecto prefix. Equal to 10^-30.
        /// </summary>
        public static abstract TPrefixableUnits Quecto { get; }
    }

    
}
