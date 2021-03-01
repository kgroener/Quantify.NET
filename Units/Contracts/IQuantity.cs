using System;
using Apocalibs.Units.Metadata.Contracts;

namespace Apocalibs.Units.Contracts
{
    internal interface IQuantity<TQuantity, TMetadata> : IQuantity, IEquatable<TQuantity>, IComparable<TQuantity>
        where TQuantity : struct, IQuantity<TQuantity, TMetadata>
        where TMetadata : IQuantityMetadata, new()
    {
        TQuantity AsSI();

        TQuantity AsUnit(string unit);
    }

    public interface IQuantity : IComparable, IFormattable
    {
        string Unit { get; }
        double Value { get; }

        string ToString(string format);
        string ToString(IFormatProvider formatProvider);
    }
}