using Apocalibs.Units.Metadata.Contracts;
using System;

namespace Apocalibs.Units.Contracts
{
    public interface IQuantity : IComparable, IFormattable
    {
        string Unit { get; }
        double Value { get; }

        IQuantity AsSI();

        IQuantity AsUnit(string unit);

        string ToString(string format);

        string ToString(IFormatProvider formatProvider);
    }

    internal interface IQuantity<TQuantity, TQuantityUnit, TMetadata> : IQuantity, IEquatable<TQuantity>, IComparable<TQuantity>
            where TQuantity : struct, IQuantity<TQuantity, TQuantityUnit, TMetadata>
        where TMetadata : IQuantityMetadata, new()
        where TQuantityUnit : struct
    {
        new TQuantity AsSI();

        TQuantity AsUnit(TQuantityUnit unit);
    }
}