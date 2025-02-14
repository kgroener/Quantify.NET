using Quantify.NET.Quantities.Units.Base;
using System;

namespace Quantify.NET.Contracts
{
    public interface IQuantityUnits<TQuantity, out TUnit>
        where TQuantity : IQuantity<TQuantity, TUnit>, IQuantityMetadata<TQuantity, TUnit>
        where TUnit : IUnit<TUnit, TQuantity>, IUnitMetadata<TUnit>
    {
        public static abstract TUnit[] Units { get; }
    }
}
