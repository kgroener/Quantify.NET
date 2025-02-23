using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Quantities.Base.Contracts
{
    public interface IQuantityMetadata<TSelf, TUnit> : IQuantityDimensions, ICreatableQuantity<TSelf, TUnit>, IQuantityUnits<TSelf, TUnit>
       where TSelf : IQuantity<TSelf, TUnit>,
                     IQuantityMetadata<TSelf, TUnit>
       where TUnit : IUnit<TUnit, TSelf>,
                     IUnitMetadata<TUnit>
    {

    }
}
