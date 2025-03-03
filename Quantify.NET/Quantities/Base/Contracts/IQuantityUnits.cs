using Quantify.NET.Quantities.Units.Base.Contracts;
using System.Numerics;

namespace Quantify.NET.Quantities.Base.Contracts
{
    public interface IQuantityUnits<TQuantity, TValue, out TUnit>
        where TQuantity : IQuantity<TQuantity, TValue, TUnit>, IQuantityMetadata<TQuantity, TValue, TUnit>
        where TUnit : IUnit<TUnit>, IUnitMetadata<TUnit>
        where TValue : IFloatingPoint<TValue>
    {
        
    }
}
