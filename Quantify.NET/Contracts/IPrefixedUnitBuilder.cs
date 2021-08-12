using System;
using System.Collections.Generic;
using System.Text;

namespace Quantify.NET.Contracts
{
    public interface IPrefixedUnitBuilder<TQuantityUnit> where TQuantityUnit : struct
    {
        TQuantityUnit Yotta { get; }
        TQuantityUnit Zetta { get; }
        TQuantityUnit Exa { get; }
        TQuantityUnit Peta { get; }
        TQuantityUnit Tera { get; }
        TQuantityUnit Giga { get; }
        TQuantityUnit Mega { get; }
        TQuantityUnit Kilo { get; }
        TQuantityUnit Hecto { get; }
        TQuantityUnit Deca { get; }
        TQuantityUnit Deci { get; }
        TQuantityUnit Centi { get; }
        TQuantityUnit Milli { get; }
        TQuantityUnit Micro { get; }
        TQuantityUnit Nano { get; }
        TQuantityUnit Pico { get; }
        TQuantityUnit Femto { get; }
        TQuantityUnit Atto { get; }
        TQuantityUnit Zepto { get; }
        TQuantityUnit Yocto { get; }
    }
}