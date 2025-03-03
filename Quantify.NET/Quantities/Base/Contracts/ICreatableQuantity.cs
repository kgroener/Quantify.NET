using Quantify.NET.Quantities.Units.Base.Contracts;
using System.Numerics;

namespace Quantify.NET.Quantities.Base.Contracts
{

    public interface ICreatableQuantity<out TSelf, TValue, in TUnit>
        where TSelf : IQuantity<TSelf, TValue, TUnit>,
        IQuantityMetadata<TSelf, TValue, TUnit>
        where TUnit : IUnit<TUnit>,
        IUnitMetadata<TUnit>
        where TValue : IFloatingPoint<TValue>
    {
        /// <summary>
        /// Create a new quantity with the specified value and unit
        /// </summary>
        /// <param name="value"></param>
        /// <param name="unit"></param>
        /// <returns></returns>
        public static abstract TSelf Create(TValue value, TUnit unit);
    }
}
