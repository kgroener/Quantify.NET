namespace Quantify.NET.Contracts
{
    public interface IQuantityMetadata<TSelf, TUnit> : IQuantityDimensions, ICreatableQuantity<TSelf, TUnit>, IQuantityUnits<TSelf, TUnit>
       where TSelf : IQuantity<TSelf, TUnit>,
                     IQuantityMetadata<TSelf, TUnit>
       where TUnit : IUnit<TUnit, TSelf>,
                     IUnitMetadata<TUnit>
    {

    }
}
