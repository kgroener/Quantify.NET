using Quantify.NET.Contracts;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    public interface IPrefixedUnitBuilder<TSelf, TPrefixableUnits>
        where TSelf : IPrefixedUnitBuilder<TSelf, TPrefixableUnits>, TPrefixableUnits
    {
        public static abstract TPrefixableUnits Create(UnitPrefix prefix);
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

    public abstract class PrefixedCompositeUnitBuilder<TUnitIn, TPrefixableUnit, TCompositeUnit, TPrefixableUnits>
        where TCompositeUnit : ICompositeUnit<TCompositeUnit, TUnitIn, TPrefixableUnit>
        where TPrefixableUnit : IUnitMetadata<TPrefixableUnit>
        where TUnitIn : IUnitMetadata<TUnitIn>
    {
        public TPrefixableUnits Yotta => Create(UnitPrefix.Yotta);
        public TPrefixableUnits Zetta => Create(UnitPrefix.Zetta);
        public TPrefixableUnits Exa => Create(UnitPrefix.Exa);
        public TPrefixableUnits Peta => Create(UnitPrefix.Peta);
        public TPrefixableUnits Tera => Create(UnitPrefix.Tera);
        public TPrefixableUnits Giga => Create(UnitPrefix.Giga);
        public TPrefixableUnits Mega => Create(UnitPrefix.Mega);
        public TPrefixableUnits Kilo => Create(UnitPrefix.Kilo);
        public TPrefixableUnits Hecto => Create(UnitPrefix.Hecto);
        public TPrefixableUnits Deca => Create(UnitPrefix.Deca);
        public TPrefixableUnits Deci => Create(UnitPrefix.Deci);
        public TPrefixableUnits Centi => Create(UnitPrefix.Centi);
        public TPrefixableUnits Milli => Create(UnitPrefix.Milli);
        public TPrefixableUnits Micro => Create(UnitPrefix.Micro);
        public TPrefixableUnits Nano => Create(UnitPrefix.Nano);
        public TPrefixableUnits Pico => Create(UnitPrefix.Pico);
        public TPrefixableUnits Femto => Create(UnitPrefix.Femto);
        public TPrefixableUnits Atto => Create(UnitPrefix.Atto);
        public TPrefixableUnits Zepto => Create(UnitPrefix.Zepto);
        public TPrefixableUnits Yocto => Create(UnitPrefix.Yocto);

        public abstract TPrefixableUnits Create(UnitPrefix prefix);
    }
}
