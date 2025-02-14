using Quantify.NET.Quantities.Units.Base;

namespace Quantify.NET.Contracts
{
    public interface IContainUnits<TQuantity, out TUnit>
        where TQuantity : IQuantity<TQuantity, TUnit>, IContainUnits<TQuantity, TUnit>, IQuantityDimensions
        where TUnit : Unit<TQuantity, TUnit>, IQuantityUnit<TUnit>
    {
        public static abstract TUnit[] Units { get; }
    }
}
