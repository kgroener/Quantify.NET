using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Quantities.Base.Contracts
{
    public interface ICreatableQuantity<out TSelf, in TUnit>
        where TSelf : IQuantity<TSelf, TUnit>,
        IQuantityMetadata<TSelf, TUnit>
        where TUnit : IUnit<TUnit, TSelf>,
        IUnitMetadata<TUnit>
    {
        /// <summary>
        /// Create a new quantity with the specified value and unit
        /// </summary>
        /// <param name="value"></param>
        /// <param name="unit"></param>
        /// <returns></returns>
        public static abstract TSelf Create(double value, TUnit unit);
    }
}
