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

    //public interface IPrefixUnitBuilder<TBuilder>
    //    where TBuilder : IPrefixedUnitBuilder<TBuilder>
    //{
    //    public TBuilder Yotta => TBuilder.Create(UnitPrefix.Yotta);
    //    public TBuilder Zetta => TBuilder.Create(UnitPrefix.Zetta);
    //    public TBuilder Exa => TBuilder.Create(UnitPrefix.Exa);
    //    public TBuilder Peta => TBuilder.Create(UnitPrefix.Peta);
    //    public TBuilder Tera => TBuilder.Create(UnitPrefix.Tera);
    //    public TBuilder Giga => TBuilder.Create(UnitPrefix.Giga);
    //    public TBuilder Mega => TBuilder.Create(UnitPrefix.Mega);
    //    public TBuilder Kilo => TBuilder.Create(UnitPrefix.Kilo);
    //    public TBuilder Hecto => TBuilder.Create(UnitPrefix.Hecto);
    //    public TBuilder Deca => TBuilder.Create(UnitPrefix.Deca);
    //    public TBuilder Deci => TBuilder.Create(UnitPrefix.Deci);
    //    public TBuilder Centi => TBuilder.Create(UnitPrefix.Centi);
    //    public TBuilder Milli => TBuilder.Create(UnitPrefix.Milli);
    //    public TBuilder Micro => TBuilder.Create(UnitPrefix.Micro);
    //    public TBuilder Nano => TBuilder.Create(UnitPrefix.Nano);
    //    public TBuilder Pico => TBuilder.Create(UnitPrefix.Pico);
    //    public TBuilder Femto => TBuilder.Create(UnitPrefix.Femto);
    //    public TBuilder Atto => TBuilder.Create(UnitPrefix.Atto);
    //    public TBuilder Zepto => TBuilder.Create(UnitPrefix.Zepto);
    //    public TBuilder Yocto => TBuilder.Create(UnitPrefix.Yocto);
    //}
}
