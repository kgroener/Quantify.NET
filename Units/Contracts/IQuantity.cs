using Apocalibs.Units.Metadata.Contracts;
using System;

namespace Apocalibs.Units.Contracts
{
    internal interface IQuantity<TQuantity, TQuantityUnit, TMetadata> : IQuantity, IEquatable<TQuantity>, IComparable<TQuantity>
        where TQuantity : struct, IQuantity<TQuantity, TQuantityUnit, TMetadata>
        where TMetadata : IQuantityMetadata, new()
        where TQuantityUnit : struct
    {
        TQuantity AsSI();

        TQuantity AsUnit(TQuantityUnit unit);
    }

    public interface IQuantity : IComparable, IFormattable
    {
        string Unit { get; }
        double Value { get; }

        string ToString(string format);

        string ToString(IFormatProvider formatProvider);
    }
}