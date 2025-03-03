using Quantify.NET.Quantities.Units.Base.Contracts;
using System.Numerics;

namespace Quantify.NET.Quantities.Base.Contracts
{
    public interface IQuantityMetadata<TSelf, TValue, TUnit> : ICreatableQuantity<TSelf, TValue, TUnit>, IQuantityUnits<TSelf, TValue, TUnit>
       where TSelf : IQuantity<TSelf, TValue, TUnit>,
                     IQuantityMetadata<TSelf, TValue, TUnit>
       where TUnit : IUnit<TUnit>,
                     IUnitMetadata<TUnit>
        where TValue : IFloatingPoint<TValue>
    {

    }

    public interface IQuantityMetadata<TSelf, TUnit> : IQuantityMetadata<TSelf, double, TUnit>
       where TSelf : IQuantity<TSelf, double, TUnit>,
                     IQuantityMetadata<TSelf, double, TUnit>
       where TUnit : IUnit<TUnit>,
                     IUnitMetadata<TUnit>
    {

    }
}
