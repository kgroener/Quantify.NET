using Quantify.NET.Contracts;

namespace Quantify.NET.Quantities.Units.Base.Composition.Contracts
{
    public interface IPrefixedUnitBuilder<TSelf, TPrefixableUnits>
        where TSelf : IPrefixedUnitBuilder<TSelf, TPrefixableUnits>, TPrefixableUnits
    {
        public static abstract TPrefixableUnits Create(MetricUnitPrefix prefix);
    }

    public interface IPrefixBuilder<TBuilder, TPrefixableUnits>
        where TBuilder : IPrefixedUnitBuilder<TBuilder, TPrefixableUnits>, TPrefixableUnits
    {
        public static abstract TPrefixableUnits Yotta { get; }
        public static abstract TPrefixableUnits Zetta { get; }
        public static abstract TPrefixableUnits Exa { get; }
        public static abstract TPrefixableUnits Peta { get; } 
        public static abstract TPrefixableUnits Tera { get; } 
        public static abstract TPrefixableUnits Giga { get; } 
        public static abstract TPrefixableUnits Mega { get; } 
        public static abstract TPrefixableUnits Kilo { get; } 
        public static abstract TPrefixableUnits Hecto { get; }
        public static abstract TPrefixableUnits Deca { get; } 
        public static abstract TPrefixableUnits Deci { get; } 
        public static abstract TPrefixableUnits Centi { get; }
        public static abstract TPrefixableUnits Milli { get; }
        public static abstract TPrefixableUnits Micro { get; }
        public static abstract TPrefixableUnits Nano { get; } 
        public static abstract TPrefixableUnits Pico { get; } 
        public static abstract TPrefixableUnits Femto { get; }
        public static abstract TPrefixableUnits Atto { get; } 
        public static abstract TPrefixableUnits Zepto { get; }
        public static abstract TPrefixableUnits Yocto { get; }
    }

    public abstract class PrefixedCompositeUnitBuilder<TPrefixableUnit, TPrefixableUnits>
        where TPrefixableUnit : IUnitMetadata<TPrefixableUnit>
    {
        public TPrefixableUnits Yotta => Create(MetricUnitPrefix.Yotta);
        public TPrefixableUnits Zetta => Create(MetricUnitPrefix.Zetta);
        public TPrefixableUnits Exa => Create(MetricUnitPrefix.Exa);
        public TPrefixableUnits Peta => Create(MetricUnitPrefix.Peta);
        public TPrefixableUnits Tera => Create(MetricUnitPrefix.Tera);
        public TPrefixableUnits Giga => Create(MetricUnitPrefix.Giga);
        public TPrefixableUnits Mega => Create(MetricUnitPrefix.Mega);
        public TPrefixableUnits Kilo => Create(MetricUnitPrefix.Kilo);
        public TPrefixableUnits Hecto => Create(MetricUnitPrefix.Hecto);
        public TPrefixableUnits Deca => Create(MetricUnitPrefix.Deca);
        public TPrefixableUnits Deci => Create(MetricUnitPrefix.Deci);
        public TPrefixableUnits Centi => Create(MetricUnitPrefix.Centi);
        public TPrefixableUnits Milli => Create(MetricUnitPrefix.Milli);
        public TPrefixableUnits Micro => Create(MetricUnitPrefix.Micro);
        public TPrefixableUnits Nano => Create(MetricUnitPrefix.Nano);
        public TPrefixableUnits Pico => Create(MetricUnitPrefix.Pico);
        public TPrefixableUnits Femto => Create(MetricUnitPrefix.Femto);
        public TPrefixableUnits Atto => Create(MetricUnitPrefix.Atto);
        public TPrefixableUnits Zepto => Create(MetricUnitPrefix.Zepto);
        public TPrefixableUnits Yocto => Create(MetricUnitPrefix.Yocto);

        public abstract TPrefixableUnits Create(MetricUnitPrefix prefix);
    }
}
