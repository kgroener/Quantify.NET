using Apocalibs.Units.Metadata.Contracts;

namespace Apocalibs.Units.Contracts
{
    internal interface IQuantity<out TQuantity, TMetadata> : IQuantity
        where TQuantity : struct, IQuantity<TQuantity, TMetadata>
        where TMetadata : IQuantityMetadata, new()
    {
        TQuantity AsSI();

        TQuantity AsUnit(string unit);
    }

    public interface IQuantity
    {
        string Unit { get; }
        double Value { get; }
    }
}