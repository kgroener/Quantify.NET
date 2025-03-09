using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    /// <summary>
    /// A builder for creating prefixed composite units.
    /// </summary>
    /// <typeparam name="TPrefixableUnit"></typeparam>
    /// <typeparam name="TPrefixableUnits"></typeparam>
    public abstract class PrefixedCompositeUnitBuilder<TPrefixableUnit, TPrefixableUnits>
        where TPrefixableUnit : IUnitMetadata<TPrefixableUnit>
    {
        /// <summary>
        /// The Yotta prefix. Equal to 10^24.
        /// </summary>
        public TPrefixableUnits Yotta => Create(MetricUnitPrefix.Yotta);
        /// <summary>
        /// The Zetta prefix. Equal to 10^21.
        /// </summary>
        public TPrefixableUnits Zetta => Create(MetricUnitPrefix.Zetta);
        /// <summary>
        /// The Exa prefix. Equal to 10^18.
        /// </summary>
        public TPrefixableUnits Exa => Create(MetricUnitPrefix.Exa);
        /// <summary>
        /// The Peta prefix. Equal to 10^15.
        /// </summary>
        public TPrefixableUnits Peta => Create(MetricUnitPrefix.Peta);
        /// <summary>
        /// The Tera prefix. Equal to 10^12.
        /// </summary>
        public TPrefixableUnits Tera => Create(MetricUnitPrefix.Tera);
        /// <summary>
        /// The Giga prefix. Equal to 10^9.
        /// </summary>
        public TPrefixableUnits Giga => Create(MetricUnitPrefix.Giga);
        /// <summary>
        /// The Mega prefix. Equal to 10^6.
        /// </summary>
        public TPrefixableUnits Mega => Create(MetricUnitPrefix.Mega);
        /// <summary>
        /// The Kilo prefix. Equal to 10^3.
        /// </summary>
        public TPrefixableUnits Kilo => Create(MetricUnitPrefix.Kilo);
        /// <summary>
        /// The Hecto prefix. Equal to 10^2.
        /// </summary>
        public TPrefixableUnits Hecto => Create(MetricUnitPrefix.Hecto);
        /// <summary>
        /// The Deca prefix. Equal to 10^1.
        /// </summary>
        public TPrefixableUnits Deca => Create(MetricUnitPrefix.Deca);
        /// <summary>
        /// The Deci prefix. Equal to 10^-1.
        /// </summary>
        public TPrefixableUnits Deci => Create(MetricUnitPrefix.Deci);
        /// <summary>
        /// The Centi prefix. Equal to 10^-2.
        /// </summary>
        public TPrefixableUnits Centi => Create(MetricUnitPrefix.Centi);
        /// <summary>
        /// The Milli prefix. Equal to 10^-3.
        /// </summary>
        public TPrefixableUnits Milli => Create(MetricUnitPrefix.Milli);
        /// <summary>
        /// The Micro prefix. Equal to 10^-6.
        /// </summary>
        public TPrefixableUnits Micro => Create(MetricUnitPrefix.Micro);
        /// <summary>
        /// The Nano prefix. Equal to 10^-9.
        /// </summary>
        public TPrefixableUnits Nano => Create(MetricUnitPrefix.Nano);
        /// <summary>
        /// The Pico prefix. Equal to 10^-12.
        /// </summary>
        public TPrefixableUnits Pico => Create(MetricUnitPrefix.Pico);
        /// <summary>
        /// The Femto prefix. Equal to 10^-15.
        /// </summary>
        public TPrefixableUnits Femto => Create(MetricUnitPrefix.Femto);
        /// <summary>
        /// The Atto prefix. Equal to 10^-18.
        /// </summary>
        public TPrefixableUnits Atto => Create(MetricUnitPrefix.Atto);
        /// <summary>
        /// The Zepto prefix. Equal to 10^-21.
        /// </summary>
        public TPrefixableUnits Zepto => Create(MetricUnitPrefix.Zepto);
        /// <summary>
        /// The Yocto prefix. Equal to 10^-24.
        /// </summary>
        public TPrefixableUnits Yocto => Create(MetricUnitPrefix.Yocto);

        /// <summary>
        /// Creates a prefixed composite unit.
        /// </summary>
        /// <param name="prefix"></param>
        /// <returns></returns>
        public abstract TPrefixableUnits Create(MetricUnitPrefix prefix);
    }
}
