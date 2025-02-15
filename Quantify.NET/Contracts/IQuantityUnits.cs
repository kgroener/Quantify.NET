namespace Quantify.NET.Contracts
{
    public interface IQuantityUnits<TQuantity, out TUnit>
        where TQuantity : IQuantity<TQuantity, TUnit>, IQuantityMetadata<TQuantity, TUnit>
        where TUnit : IUnit<TUnit, TQuantity>, IUnitMetadata<TUnit>
    {
        /// <summary>
        /// Contains all known units of the quantity.
        /// </summary>
        public static abstract TUnit[] Units { get; }
    }
}
