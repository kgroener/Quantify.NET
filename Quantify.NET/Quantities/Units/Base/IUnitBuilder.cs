using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Quantify.NET.Quantities.Units.MassUnit;

namespace Quantify.NET.Quantities.Units.Base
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
}
