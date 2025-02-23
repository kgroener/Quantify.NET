using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Quantities.Base.Contracts
{
    public interface IQuantityUnits<TQuantity, out TUnit>
        where TQuantity : IQuantity<TQuantity, TUnit>, IQuantityMetadata<TQuantity, TUnit>
        where TUnit : IUnit<TUnit, TQuantity>, IUnitMetadata<TUnit>
    {
        
    }
}
