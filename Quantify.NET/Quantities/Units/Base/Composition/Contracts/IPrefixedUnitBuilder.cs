using Quantify.NET.Quantities.Units.Base.Contracts;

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

    
}
