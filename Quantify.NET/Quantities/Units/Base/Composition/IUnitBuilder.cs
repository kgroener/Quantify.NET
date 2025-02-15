using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Quantify.NET.Quantities.Units.MassUnit;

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

    public interface IPrefixCreatable<TSelf>
             where TSelf : IPrefixCreatable<TSelf>
    {
        TSelf Create(UnitPrefix prefix);
    }

    public abstract class PrefixedCompositeUnitBuilder<TUnitIn, TPrefixableUnit, TCompositeUnit, TPrefixableUnits>  
        where TCompositeUnit : ICompositeUnit<TCompositeUnit, TUnitIn, TPrefixableUnit>
        where TPrefixableUnits : IPrefixCreatable<TPrefixableUnits>
    {
        public TPrefixableUnits Yotta => this.Create(UnitPrefix.Yotta);
        public TPrefixableUnits Zetta => this.Create(UnitPrefix.Zetta);
        public TPrefixableUnits Exa => this.Create(UnitPrefix.Exa);
        public TPrefixableUnits Peta => this.Create(UnitPrefix.Peta);
        public TPrefixableUnits Tera => this.Create(UnitPrefix.Tera);
        public TPrefixableUnits Giga => this.Create(UnitPrefix.Giga);
        public TPrefixableUnits Mega => this.Create(UnitPrefix.Mega);
        public TPrefixableUnits Kilo => this.Create(UnitPrefix.Kilo);
        public TPrefixableUnits Hecto => this.Create(UnitPrefix.Hecto);
        public TPrefixableUnits Deca => this.Create(UnitPrefix.Deca);
        public TPrefixableUnits Deci => this.Create(UnitPrefix.Deci);
        public TPrefixableUnits Centi => this.Create(UnitPrefix.Centi);
        public TPrefixableUnits Milli => this.Create(UnitPrefix.Milli);
        public TPrefixableUnits Micro => this.Create(UnitPrefix.Micro);
        public TPrefixableUnits Nano => this.Create(UnitPrefix.Nano);
        public TPrefixableUnits Pico => this.Create(UnitPrefix.Pico);
        public TPrefixableUnits Femto => this.Create(UnitPrefix.Femto);
        public TPrefixableUnits Atto => this.Create(UnitPrefix.Atto);
        public TPrefixableUnits Zepto => this.Create(UnitPrefix.Zepto);
        public TPrefixableUnits Yocto => this.Create(UnitPrefix.Yocto);

        public abstract TPrefixableUnits Create(UnitPrefix prefix);
    }
}
