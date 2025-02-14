using System;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units.Base;

namespace Quantify.NET.Contracts
{
    public interface IQuantity<TSelf, TUnit> : IQuantity, IFormattable
        where TSelf : IQuantity<TSelf, TUnit>, IContainUnits<TSelf, TUnit>, IQuantityDimensions, IParsable<TSelf>
        where TUnit : Unit<TSelf, TUnit>, IQuantityUnit<TUnit>, IParsable<TUnit>
    {
        new TUnit Unit { get; set; }
    }

    public interface IQuantity
    {
        double Value { get; set; }

        string Unit { get; set; }
    }

    public interface IQuantityDimensions
    {
        public static abstract Dimensions Dimensions { get; }
    }
}