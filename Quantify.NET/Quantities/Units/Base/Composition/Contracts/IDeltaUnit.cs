using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Quantities.Units.Base.Composition.Contracts
{
    /// <summary>
    /// Represents a unit of measure that is used for addition and substraction.
    /// </summary>
    /// <typeparam name="TSelf"></typeparam>
    /// <typeparam name="TUnit"></typeparam>
    public interface IDeltaUnit<out TSelf, in TUnit>
        where TSelf : IUnit<TSelf>, IUnitMetadata<TSelf>
        where TUnit : IUnit<TUnit>, IUnitMetadata<TUnit>
    {
        /// <summary>
        /// Creates a new delta unit from the specified unit.
        /// </summary>
        /// <param name="unit"></param>
        /// <returns></returns>
        public static abstract TSelf CreateFrom(TUnit unit);
    }
}
