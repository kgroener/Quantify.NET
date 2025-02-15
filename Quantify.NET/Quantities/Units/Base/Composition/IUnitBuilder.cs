using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Quantify.NET.Quantities.Units.MassUnit;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    public interface IPrefixedUnitBuilder<TSelf>
        where TSelf : IPrefixedUnitBuilder<TSelf>
    {
        public static abstract TSelf Create(UnitPrefix prefix);
    }

    public interface IPrefixBuilder<TBuilder>
        where TBuilder : IPrefixedUnitBuilder<TBuilder>
    {
        public static abstract TBuilder Yotta { get; }
        public static abstract TBuilder Zetta { get; }
        public static abstract TBuilder Exa { get; }
        public static abstract TBuilder Peta { get; } 
        public static abstract TBuilder Tera { get; } 
        public static abstract TBuilder Giga { get; } 
        public static abstract TBuilder Mega { get; } 
        public static abstract TBuilder Kilo { get; } 
        public static abstract TBuilder Hecto { get; }
        public static abstract TBuilder Deca { get; } 
        public static abstract TBuilder Deci { get; } 
        public static abstract TBuilder Centi { get; }
        public static abstract TBuilder Milli { get; }
        public static abstract TBuilder Micro { get; }
        public static abstract TBuilder Nano { get; } 
        public static abstract TBuilder Pico { get; } 
        public static abstract TBuilder Femto { get; }
        public static abstract TBuilder Atto { get; } 
        public static abstract TBuilder Zepto { get; }
        public static abstract TBuilder Yocto { get; }
    }

    public interface IPrefixCreatable<TSelf>
             where TSelf : IPrefixCreatable<TSelf>
    {
        TSelf Create(UnitPrefix prefix);
    }

    public abstract class PrefixedCompositeUnitBuilder<TUnitIn, TPrefixableUnit, TCompositeUnit, TPrefixableUnits>
        where TCompositeUnit : ICompositeUnit<TCompositeUnit, TUnitIn, TPrefixableUnit>
        where TPrefixableUnits : IPrefixCreatable<TPrefixableUnits>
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
